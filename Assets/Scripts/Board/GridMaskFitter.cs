using UnityEngine;

public class GridMaskFitter : MonoBehaviour
{
    [SerializeField] private GameSettings settings;
    [SerializeField] private float padding = 0.1f;

    private void OnEnable()
    {
        GameEvents.OnLevelLoaded += OnLevelLoaded;
    }

    private void OnDisable()
    {
        GameEvents.OnLevelLoaded -= OnLevelLoaded;
    }

    private void OnLevelLoaded(LevelData level)
    {
        Fit(level);
    }

    private void Fit(LevelData level)
    {
        float step = settings.cellSize + settings.tileSpacing;

        float width = (level.cols - 1) * step + settings.cellSize;
        float height = (level.rows - 1) * step + settings.cellSize;

        // ⭐ padding ekliyoruz
        width += padding;
        height += padding;

        transform.localScale = new Vector3(width, height, 1f);
        transform.position = Vector3.zero;
    }
}