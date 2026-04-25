using UnityEngine;

[CreateAssetMenu(menuName = "Match3/LevelData")]
public class LevelData : ScriptableObject
{
    [Header("Grid")]
    public int rows = 6;
    public int cols = 6;

    [Header("Tiles")]
    public TileData[] normalTiles;
}