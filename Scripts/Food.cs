using UnityEngine;

public class Food : MonoBehaviour 
{
    public int healthBonus;
    public Effects[] effects;
}

[System.Serializable]

public class Effects
{
    public float duration;
    public Color effectColour = Color.blue;
    public int powerIncrease; 
}
