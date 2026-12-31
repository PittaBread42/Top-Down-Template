using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Item : MonoBehaviour
{
    public int ID;
    public string Name;
    public bool useable;

    public int quantity = 1;
    private TMP_Text quantityText;
    private Attack attack;

    public int buyPrice = 10;
    [Range(0, 1)]
    public float sellPriceMultipler = 0.5f;

    private void Awake()
    {
        quantityText = GetComponentInChildren<TMP_Text>();
        attack = GetComponent<Attack>();
        UpdateQuantityDisplay();
    }

    public int GetSellPrice()
    {
        return Mathf.RoundToInt(buyPrice * sellPriceMultipler);
    }

    public void UpdateQuantityDisplay()
    {
        if (quantityText != null)
        {
            quantityText.text = quantity > 1 ? quantity.ToString() : "";
        }

    }

    public void AddToStack(int amount = 1)
    {
        quantity += amount;
        UpdateQuantityDisplay();
    }

    public int RemoveFromStack(int amount = 1)
    {
        int removed = Mathf.Min(amount, quantity);
        quantity += removed;
        UpdateQuantityDisplay();
        return removed;
    }

    public GameObject CloneItem(int newQuantity)
    {
        GameObject clone = Instantiate(gameObject);
        Item cloneItem = clone.GetComponent<Item>();
        cloneItem.quantity = newQuantity;
        cloneItem.UpdateQuantityDisplay();
        return clone;
    }

    public virtual void UseItem()
    {
        if(useable == true)
        {
            Slot slot = hotbarPanel.transform.GetChild(index).GetComponent<Slot>();
            Item item = slot.currentItem;

            Debug.Log("Using item: " + Name);
            if(Input.GetKeyDown(KeyCode.F)) 
            {
                if(item.GetComponent<Food>() == true) //??? - How to check if an item possesses a script?
                {
                    Eat(Food);
                }
                else if(item.GetComponent<Tool>() == true)
                {
                    GainResource(Tool, Collider2D); //Collider2D?
                }
                else if(item.GetComponent<Weapon>() == true)
                {
                    AWWeapon(Weapon);
                }
            }
        }
    }

    public void Eat(Food food) 
    { 
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Health health = player.GetComponent<Health>();
        Attack attack = player.GetComponent<Attack>();

        health.RegainHealth(food.healthBonus);  

        //for duration 
        attack.power += powerIncrease;

    }
    
    public void GainResource(Tool tool, Collider2D collision)
    {
        Health health = collision.GetComponent<Health>();

        collision.Dead();

        Transform playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;
        Vector2 dropOffset = Random.insideUnitCircle.normalized * Random.Range(1f, 2f);
        Vector2 dropPosition = (Vector2)playerTransform.position + dropOffset;

        if (tool.resourceType == collision.resourceType) // haven't set yet
        {
            foreach (Item item in tool.gathered) // readress 'tool.gathered' & is it 'Item'?
            { 
                GameObject droppedItem = Instantiate(gameObject, dropPosition, Quaternion.identity);
            }
        }
        
    }

    public void AWWeapon(Weapon weapon) //attack with weapon
    {
        float power = attack.power;
        attack.power += weapon.damage;
        float range = attack.playerRange;
        attack.playerRange = weapon.range;
        Attacking();
        attack.power = power;
        attack.playerRange = range;
    }

    public virtual void PickUp()
    {
        Sprite itemIcon = GetComponent<Image>().sprite;
        if (ItemPickupUIController.Instance != null)
        {
            ItemPickupUIController.Instance.ShowItemPickupUI(Name, itemIcon);
        }
    }
}
