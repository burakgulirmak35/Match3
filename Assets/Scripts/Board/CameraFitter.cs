using UnityEngine;

public class CameraFitter : MonoBehaviour
{
    [SerializeField] private GameSettings gameSettings;
    private LevelData levelData;
    [SerializeField] private float padding = 0.5f;

    private Camera _camera;

    private void Awake()
    {
        _camera = GetComponent<Camera>();
    }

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

    private float _step, _candySize, _halfWidth, _halfHeight, _verticalSize, _horizontalSize;
    private void Fit(LevelData levelData)
    {
        _step = gameSettings.cellSize + gameSettings.tileSpacing;
        _candySize = gameSettings.cellSize * gameSettings.candyScale;

        _halfWidth = (levelData.cols - 1) * _step * 0.5f + _candySize * 0.5f + padding;
        _halfHeight = (levelData.rows - 1) * _step * 0.5f + _candySize * 0.5f + padding;

        _verticalSize = _halfHeight;
        _horizontalSize = _halfWidth / _camera.aspect;

        _camera.orthographicSize = Mathf.Max(_verticalSize, _horizontalSize);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (levelData != null)
            Fit(levelData);
    }
#endif
}
