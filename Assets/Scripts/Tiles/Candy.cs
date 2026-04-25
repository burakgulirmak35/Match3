using UnityEngine;
using DG.Tweening;

public class Candy : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;

    public CandyType CandyType { get; private set; }
    public CandyPower Power { get; private set; }
    public bool IsSpecial => Power == CandyPower.LineBlast;
    public Vector2Int GridPos { get; private set; }

    public float NormalScale { get; private set; }

    private Tween _moveTween;
    private Tween _scaleTween;

    public void Initialize(TileData data, CandyPower power, Vector2Int gridPos, Vector3 worldPos, float scale)
    {
        CandyType = data.tileType;
        Power = power;
        GridPos = gridPos;
        NormalScale = scale;

        transform.position = worldPos;
        transform.localScale = Vector3.one * scale;

        spriteRenderer.sprite = data.GetSpriteByPower(power);
        KillTweens();
    }


    public void SetGridPos(Vector2Int pos)
    {
        GridPos = pos;
    }

    // Move
    public Tween AnimateMove(Vector3 target, float duration)
    {
        KillMove();

        _moveTween = transform.DOMove(target, duration).SetEase(Ease.Linear);
        return _moveTween;
    }

    // Drop
    public Tween AnimateDrop(Vector3 target, float duration)
    {
        KillMove();

        _moveTween = transform.DOMove(target, duration).SetEase(Ease.Linear);
        return _moveTween;
    }

    // Clear
    public Tween AnimateClear(float duration)
    {
        KillScale();

        _scaleTween = transform.DOScale(Vector3.zero, duration);
        return _scaleTween;
    }

    // Spawn
    public Tween AnimateSpawn(float duration = 0.2f)
    {
        KillScale();

        transform.localScale = Vector3.zero;

        _scaleTween = transform.DOScale(NormalScale, duration).SetEase(Ease.OutBack);
        return _scaleTween;
    }

    // Hint
    public void PlayHint()
    {
        KillScale();

        _scaleTween = transform.DOScale(NormalScale * 1.25f, 0.4f)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine);
    }

    public void StopHint()
    {
        KillScale();
        transform.localScale = Vector3.one * NormalScale;
    }

    // Kill Helpers
    private void KillMove()
    {
        if (_moveTween != null && _moveTween.IsActive())
            _moveTween.Kill();
    }

    private void KillScale()
    {
        if (_scaleTween != null && _scaleTween.IsActive())
            _scaleTween.Kill();
    }

    private void KillTweens()
    {
        KillMove();
        KillScale();
    }

    private void OnDisable()
    {
        KillTweens();
    }
}