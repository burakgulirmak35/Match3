using System;
using UnityEngine;

public static class GameEvents
{
    //  LEVEL 

    public static event Action<LevelData> OnLevelLoaded;

    public static void LevelLoaded(LevelData level)
    {
        OnLevelLoaded?.Invoke(level);
    }

    //  GAME STATE 

    public static event Action<GameState> OnGameStateChanged;

    public static void GameStateChanged(GameState state)
    {
        OnGameStateChanged?.Invoke(state);
    }

    //  INPUT 

    public static event Action<Vector2Int, Vector2Int> OnSwapRequested;

    public static void SwapRequested(Vector2Int a, Vector2Int b)
    {
        OnSwapRequested?.Invoke(a, b);
    }

    //  HINT 

    public static event Action OnHintRequested;
    public static event Action<Candy, Candy> OnHintReady;

    public static void HintRequested()
    {
        OnHintRequested?.Invoke();
    }

    public static void HintReady(Candy a, Candy b)
    {
        OnHintReady?.Invoke(a, b);
    }

    //  GAMEPLAY 

    public static event Action OnCandiesCleared;
    public static event Action OnSwapped;
    public static event Action OnSwapFailed;
    public static event Action OnSpecialActivated;

    public static void CandiesCleared() => OnCandiesCleared?.Invoke();
    public static void Swapped() => OnSwapped?.Invoke();
    public static void SwapFailed() => OnSwapFailed?.Invoke();
    public static void SpecialActivated() => OnSpecialActivated?.Invoke();

    //  FLOW 

    public static event Action OnShuffle;
    public static event Action OnCascadeStep;
    public static event Action OnMoveCompleted;

    public static void Shuffle() => OnShuffle?.Invoke();
    public static void CascadeStep() => OnCascadeStep?.Invoke();
    public static void MoveCompleted() => OnMoveCompleted?.Invoke();

    //  FX 

    public static event Action<CandyType, Vector3> OnCandyClearedFx;

    public static void CandyClearedFx(CandyType type, Vector3 pos)
    {
        OnCandyClearedFx?.Invoke(type, pos);
    }
}