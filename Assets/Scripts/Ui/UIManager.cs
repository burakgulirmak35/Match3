using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UIManager : MonoBehaviour
{
    [SerializeField] private Image fadeImage;
    [SerializeField] private float fadeDuration = 0.5f;

    private Tween _fadeTween;

    void Awake()
    {
        fadeImage.gameObject.SetActive(true);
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
        PlayFadeIn();
    }

    private void PlayFadeIn()
    {
        if (_fadeTween != null && _fadeTween.IsActive())
            _fadeTween.Kill();

        // başta siyah olsun
        Color c = fadeImage.color;
        c.a = 1f;
        fadeImage.color = c;

        // fade out (açılma efekti)
        _fadeTween = fadeImage.DOFade(0f, fadeDuration)
            .SetEase(Ease.Linear);
    }
}