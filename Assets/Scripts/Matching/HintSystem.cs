using System.Collections;
using UnityEngine;

public class HintSystem : MonoBehaviour
{
    [SerializeField] private float delay = 5f;

    private MatchFinder _finder;
    private Coroutine _routine;

    private Candy _a;
    private Candy _b;

    public void Init(MatchFinder finder)
    {
        _finder = finder;
    }

    private void OnEnable()
    {
        GameEvents.OnLevelLoaded += OnLevelLoaded;
        GameEvents.OnGameStateChanged += OnStateChanged;
        GameEvents.OnSwapRequested += OnInput;
        GameEvents.OnHintReady += OnHintReady;
    }

    private void OnDisable()
    {
        GameEvents.OnLevelLoaded -= OnLevelLoaded;
        GameEvents.OnGameStateChanged -= OnStateChanged;
        GameEvents.OnSwapRequested -= OnInput;
        GameEvents.OnHintReady -= OnHintReady;
    }

    private void OnLevelLoaded(LevelData level)
    {
        StartCoroutine(SetFinderNextFrame());
    }

    private IEnumerator SetFinderNextFrame()
    {
        yield return null;
        _finder = BoardController.Instance.GetMatchFinder();
    }

    //  STATE 

    private void OnStateChanged(GameState state)
    {
        if (state == GameState.Idle)
            StartTimer();
        else
            StopAll();
    }

    private void OnInput(Vector2Int a, Vector2Int b)
    {
        RestartTimer();
        StopHint();
    }

    //  TIMER 

    private void StartTimer()
    {
        StopTimer();
        _routine = StartCoroutine(HintRoutine());
    }

    private void RestartTimer()
    {
        StartTimer();
    }

    private void StopTimer()
    {
        if (_routine != null)
        {
            StopCoroutine(_routine);
            _routine = null;
        }
    }

    private IEnumerator HintRoutine()
    {
        yield return new WaitForSeconds(delay);

        if (_finder == null || _finder.FirstValidMove.Count < 2)
            yield break;

        Vector2Int aPos = _finder.FirstValidMove[0];
        Vector2Int bPos = _finder.FirstValidMove[1];

        Candy a = BoardController.Instance.GetCandy(aPos);
        Candy b = BoardController.Instance.GetCandy(bPos);

        if (a == null || b == null)
            yield break;

        GameEvents.HintReady(a, b);
    }

    //  VISUAL 

    private void OnHintReady(Candy a, Candy b)
    {
        Debug.Log("SHOW HINT");
        StopHint();

        _a = a;
        _b = b;

        _a.PlayHint();
        _b.PlayHint();
    }

    private void StopHint()
    {
        if (_a != null)
        {
            _a.StopHint();
            _a = null;
        }

        if (_b != null)
        {
            _b.StopHint();
            _b = null;
        }
    }

    private void StopAll()
    {
        StopTimer();
        StopHint();
    }
}