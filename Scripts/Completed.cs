using UnityEngine;

public class Completed : MonoBehaviour
{

    public bool IsCompleted { get; private set; }
    public string CompID { get; private set; }
    public GameObject itemPrefab;
    public Sprite completedSprite;

    void Start()
    {
        CompID ??= GlobalHelper.GenerateUniqueID(gameObject);
    }

    private void Update()
    {
        if (IsCompleted == true)
        {
            SetCompleted(true);
        }

    }
    public void SetCompleted(bool completed)
    {
        if (IsCompleted = completed)
        {
            GetComponent<SpriteRenderer>().sprite = completedSprite;
        }
    }
}
