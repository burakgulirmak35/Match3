using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class BoardController : MonoBehaviour
{
    public static BoardController Instance { get; private set; }

    [SerializeField] private GridManager gridManager;
    [SerializeField] private GameSettings gameSettings;
    [SerializeField] private Tile tilePrefab;
    [SerializeField] private Transform gridContainer;
    [SerializeField] private Transform candyContainer;

    private LevelData _levelData;
    private GridManager _grid;
    private MatchFinder _matchFinder;
    private BoardResolver _resolver;

    private List<Tween> _tweens = new List<Tween>(128);
    private List<Candy> _clearBuffer = new List<Candy>(128);

    private GameState _state;

    private Candy _candyA;
    private Candy _candyB;

    private Vector2Int _posA;
    private Vector2Int _posB;

    private Vector2Int _tempPos;

    private int _r;
    private int _c;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnEnable()
    {
        GameEvents.OnLevelLoaded += OnLevelLoaded;
        GameEvents.OnSwapRequested += RequestSwap;
    }

    private void OnDisable()
    {
        GameEvents.OnLevelLoaded -= OnLevelLoaded;
        GameEvents.OnSwapRequested -= RequestSwap;
    }

    private void OnLevelLoaded(LevelData levelData)
    {
        _levelData = levelData;
        InitializeBoard();
    }

    private void InitializeBoard()
    {
        gridManager.SetLevel(_levelData);
        gridManager.Initialize();

        CandyPool.Instance.Initialize();

        _grid = gridManager;
        _matchFinder = new MatchFinder(_grid);
        _resolver = new BoardResolver(_grid, gameSettings, _tweens, _levelData);
        _shuffleBuffer = new Candy[_grid.Rows * _grid.Cols];

        SpawnTiles();
        FillBoardInstant();

        while (_matchFinder.HasAnyMatch() || !_matchFinder.HasPossibleMove())
        {
            ShuffleBoardInstant();
        }

        SetState(GameState.Idle);
    }

    private void SetState(GameState state)
    {
        _state = state;
        GameEvents.GameStateChanged(state);
    }

    //  TILE 

    private Tile _tempSpawnTile;
    private void SpawnTiles()
    {
        for (_r = 0; _r < _grid.Rows; _r++)
        {
            for (_c = 0; _c < _grid.Cols; _c++)
            {
                _tempSpawnTile = Instantiate(tilePrefab, gridContainer);

                _tempPos.x = _r;
                _tempPos.y = _c;

                _tempSpawnTile.Initialize(_grid.GridToWorld(_tempPos));
                _tempSpawnTile.transform.localScale = Vector3.one * gameSettings.cellSize;
            }
        }
    }

    //  INPUT 

    public void RequestSwap(Vector2Int a, Vector2Int b)
    {
        if (_state != GameState.Idle) return;
        if (!_grid.AreAdjacent(a, b)) return;

        _posA = a;
        _posB = b;

        StartCoroutine(SwapRoutine());
    }

    //  SWAP 

    private IEnumerator SwapRoutine()
    {
        SetState(GameState.Swapping);

        yield return AnimateSwap(_posA, _posB);
        ApplySwap(_posA, _posB);

        if (!_matchFinder.HasAnyMatch())
        {
            GameEvents.SwapFailed();

            yield return AnimateSwap(_posB, _posA);
            ApplySwap(_posB, _posA);

            SetState(GameState.Idle);
            yield break;
        }

        GameEvents.Swapped();

        yield return Resolve();

        SetState(GameState.Idle);
        GameEvents.MoveCompleted();
    }

    //  RESOLVE 

    private IEnumerator Resolve()
    {
        SetState(GameState.Resolving);
        List<MatchResult> matches = _matchFinder.FindAllMatches();

        while (matches.Count > 0)
        {
            Collect(matches);

            yield return _resolver.Clear(_clearBuffer, matches, _posB);

            yield return Drop();
            yield return Fill();

            matches = _matchFinder.FindAllMatches();
        }

        while (!_matchFinder.HasPossibleMove())
        {
            yield return ShuffleBoard();
            GameEvents.Shuffle();
        }
    }

    private void Collect(List<MatchResult> matches)
    {
        _clearBuffer.Clear();

        for (int i = 0; i < matches.Count; i++)
        {
            MatchResult m = matches[i];

            for (int j = 0; j < m.Positions.Count; j++)
            {
                Vector2Int p = m.Positions[j];
                Candy c = _grid.GetCandy(p);

                if (c != null && !_clearBuffer.Contains(c))
                    _clearBuffer.Add(c);
            }
        }
    }

    //  DROP 

    private Candy _tempDropCandy;
    private IEnumerator Drop()
    {
        _tweens.Clear();

        int targetRow;
        int distance;
        int dropIndex;

        for (_c = 0; _c < _grid.Cols; _c++)
        {
            targetRow = 0;
            dropIndex = 0;

            for (_r = 0; _r < _grid.Rows; _r++)
            {
                _tempDropCandy = _grid.GetCandy(_r, _c);
                if (_tempDropCandy == null) continue;

                if (_r != targetRow)
                {
                    distance = _r - targetRow;

                    _tempPos.x = _r;
                    _tempPos.y = _c;
                    _grid.ClearCell(_tempPos);

                    _tempPos.x = targetRow;
                    _tempPos.y = _c;
                    _grid.SetCandy(_tempPos, _tempDropCandy);

                    _tweens.Add(
                        _tempDropCandy
                        .AnimateDrop(_grid.GridToWorld(_tempPos), gameSettings.dropDuration * distance)
                        .SetDelay(gameSettings.dropDuration * dropIndex * 0.5f)
                    );

                    dropIndex++;
                }

                targetRow++;
            }
        }

        yield return WaitTweens();
    }

    //  FILL 

    private Candy _tempFillCandy;
    private IEnumerator Fill()
    {
        _tweens.Clear();

        int empty;
        int distance;
        int fillIndex;

        for (_c = 0; _c < _grid.Cols; _c++)
        {
            empty = 0;

            for (_r = 0; _r < _grid.Rows; _r++)
            {
                if (_grid.GetCandy(_r, _c) == null)
                    empty++;
            }

            fillIndex = 0;

            for (int i = 0; i < empty; i++)
            {
                _tempPos.x = _grid.Rows - empty + i;
                _tempPos.y = _c;

                _tempFillCandy = CandyPool.Instance.Get();
                _tempFillCandy.transform.SetParent(candyContainer);

                distance = empty - i;

                _tempFillCandy.Initialize(
                    GetRandomTile(),
                    CandyPower.None,
                    _tempPos,
                    _grid.SpawnWorldPos(_c, distance),
                    gameSettings.candyScale
                );

                _grid.SetCandy(_tempPos, _tempFillCandy);

                _tweens.Add(
                    _tempFillCandy
                    .AnimateDrop(_grid.GridToWorld(_tempPos), gameSettings.fillDuration * distance)
                    .SetDelay(gameSettings.fillDuration * fillIndex)
                );

                fillIndex++;
            }
        }

        yield return WaitTweens();
    }

    //  HELPERS 

    private IEnumerator WaitTweens()
    {
        float maxDuration = 0f;

        for (int i = 0; i < _tweens.Count; i++)
        {
            Tween t = _tweens[i];
            if (t == null) continue;

            float total = t.Delay() + t.Duration(false);
            if (total > maxDuration)
                maxDuration = total;
        }

        yield return new WaitForSeconds(maxDuration);
    }

    private IEnumerator AnimateSwap(Vector2Int a, Vector2Int b)
    {
        _candyA = _grid.GetCandy(a);
        _candyB = _grid.GetCandy(b);

        Tween t1 = _candyA.AnimateMove(_grid.GridToWorld(b), gameSettings.swapDuration);
        Tween t2 = _candyB.AnimateMove(_grid.GridToWorld(a), gameSettings.swapDuration);

        t1.Play();
        yield return t2.WaitForCompletion();
    }

    private void ApplySwap(Vector2Int a, Vector2Int b)
    {
        _candyA = _grid.GetCandy(a);
        _candyB = _grid.GetCandy(b);

        _grid.SetCandy(a, _candyB);
        _grid.SetCandy(b, _candyA);
    }

    private TileData GetRandomTile()
    {
        return _levelData.normalTiles[
            Random.Range(0, _levelData.normalTiles.Length)
        ];
    }

    private Candy _tempFillInstantCandy;
    private void FillBoardInstant()
    {
        for (_r = 0; _r < _grid.Rows; _r++)
        {
            for (_c = 0; _c < _grid.Cols; _c++)
            {
                _tempFillInstantCandy = CandyPool.Instance.Get();
                _tempFillInstantCandy.transform.SetParent(candyContainer);

                _tempPos.x = _r;
                _tempPos.y = _c;

                _tempFillInstantCandy.Initialize(
                    GetRandomTile(),
                    CandyPower.None,
                    _tempPos,
                    _grid.GridToWorld(_tempPos),
                    gameSettings.candyScale
                );

                _grid.SetCandy(_tempPos, _tempFillInstantCandy);
            }
        }
    }

    private IEnumerator ShuffleBoard()
    {
        yield return null;
        ShuffleBoardInstant();
    }

    private Candy[] _shuffleBuffer;
    private Candy _shuffleCandy;
    private Candy _tmpCandy;
    private int _tempIndex = 0;
    private int _randomIndex;

    private void ShuffleBoardInstant()
    {
        _tempIndex = 0;

        for (_r = 0; _r < _grid.Rows; _r++)
        {
            for (_c = 0; _c < _grid.Cols; _c++)
            {
                _shuffleCandy = _grid.GetCandy(_r, _c);
                if (_shuffleCandy != null)
                {
                    _shuffleBuffer[_tempIndex++] = _shuffleCandy;
                }
            }
        }

        for (int i = 0; i < _tempIndex; i++)
        {
            _randomIndex = Random.Range(i, _tempIndex);

            _tmpCandy = _shuffleBuffer[i];
            _shuffleBuffer[i] = _shuffleBuffer[_randomIndex];
            _shuffleBuffer[_randomIndex] = _tmpCandy;
        }

        _tempIndex = 0;

        for (_r = 0; _r < _grid.Rows; _r++)
        {
            for (_c = 0; _c < _grid.Cols; _c++)
            {
                _tempPos.x = _r;
                _tempPos.y = _c;

                _shuffleCandy = _shuffleBuffer[_tempIndex++];
                _grid.SetCandy(_tempPos, _shuffleCandy);
                _shuffleCandy.transform.position = _grid.GridToWorld(_tempPos);
            }
        }
    }

    //  EXPOSE 

    public Candy GetCandy(Vector2Int pos)
    {
        return _grid.GetCandy(pos);
    }

    public MatchFinder GetMatchFinder()
    {
        return _matchFinder;
    }
}