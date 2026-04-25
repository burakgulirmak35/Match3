using System.Collections;
using UnityEngine;

public class BackgroundFitter : MonoBehaviour
{
    private SpriteRenderer _sr;
    private Camera _cam;

    private void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        _cam = Camera.main;

        Fit();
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
        StartCoroutine(FitNextFrame());
    }

    private IEnumerator FitNextFrame()
    {
        yield return null;
        _cam = Camera.main;
        Fit();
    }

    private void Fit()
    {
        if (_sr == null || _sr.sprite == null) return;

        if (_cam == null)
            _cam = Camera.main;

        float camHeight = _cam.orthographicSize * 2f;
        float camWidth = camHeight * _cam.aspect;

        Vector2 spriteSize = _sr.sprite.bounds.size;

        float scaleX = camWidth / spriteSize.x;
        float scaleY = camHeight / spriteSize.y;

        float scale = Mathf.Max(scaleX, scaleY);

        transform.localScale = new Vector3(scale, scale, 1f);
    }
}