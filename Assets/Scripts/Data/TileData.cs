using UnityEngine;

[CreateAssetMenu(menuName = "Match3/Tile Data")]
public class TileData : ScriptableObject
{
    public CandyType tileType;

    [Header("Sprites")]
    public Sprite normalSprite;
    public Sprite lineBlastSprite;

    public Sprite GetSpriteByPower(CandyPower power)
    {
        switch (power)
        {
            case CandyPower.LineBlast:
                return lineBlastSprite;
            default:
                return normalSprite;
        }
    }
}