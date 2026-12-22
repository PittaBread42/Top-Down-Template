using UnityEngine;

public class Completed : MonoBehaviour
{
    public bool IsCompleted;
    public string CompID { get; private set; }
    public GameObject itemPrefab;
    public Sprite completedSprite;
    public int magicLevel;
    public MagicType magicType;

    public enum MagicType { Fire, Ice, Arbor, Terra, Torment }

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
