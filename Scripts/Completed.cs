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

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        CompID ??= GlobalHelper.GenerateUniqueID(gameObject);

        if (IsCompleted)
        {
            SetCompleted(true);
        }
    }

    public void SetCompleted(bool completed)
    {
        IsCompleted = completed;

        if (IsCompleted && spriteRenderer != null)
        {
            spriteRenderer.sprite = completedSprite;
        }

        if (spriteRenderer == null)
        {
            Destroy(itemPrefab);
        }
    }
}
