using UnityEngine;

[CreateAssetMenu(menuName = "Match3/GameSettings")]
public class GameSettings : ScriptableObject
{
    [Header("Timing")]
    public float swapDuration = 0.2f;
    public float dropDuration = 0.4f;
    public float fillDuration = 0.4f;
    public float clearDuration = 0.2f;

    [Header("Layout")]
    public float cellSize = 0.6f;
    public float tileSpacing = 0.1f;
    public float candyScale = 0.45f;
}