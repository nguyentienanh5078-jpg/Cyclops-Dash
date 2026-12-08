using UnityEngine;

public enum CollectibleType
{
    Dot,
    Coin,
    Star
}
[CreateAssetMenu(
    fileName = "CollectibleData",
    menuName = "Game/Collectible Data"
)]
public class CollectibleData : ScriptableObject
{
    public CollectibleType collectibleType;
    public Sprite icon;
    public int value;
}