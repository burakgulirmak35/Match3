using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class BoardResolver
{
    private GridManager _grid;
    private GameSettings _settings;
    private List<Tween> _tweens;
    private LevelData _level;

    private List<MatchResult> _matches;

    private List<Candy> _finalClear = new List<Candy>(128);

    private Vector2Int _spawnPos;
    private CandyType _spawnType;

    private int _i;

    public BoardResolver(
        GridManager grid,
        GameSettings settings,
        List<Tween> tweens,
        LevelData level)
    {
        _grid = grid;
        _settings = settings;
        _tweens = tweens;
        _level = level;
    }

    public IEnumerator Clear(List<Candy> candies, List<MatchResult> matches, Vector2Int swapB)
    {
        _matches = matches;

        BuildClearList(candies, _finalClear);

        HandleSpecialSpawn();

        _tweens.Clear();

        for (_i = 0; _i < _finalClear.Count; _i++)
        {
            Candy c = _finalClear[_i];

            GameEvents.CandyClearedFx(c.CandyType, c.transform.position);
            _tweens.Add(c.AnimateClear(_settings.clearDuration));
        }

        GameEvents.CandiesCleared();

        for (_i = 0; _i < _tweens.Count; _i++)
        {
            Tween t = _tweens[_i];
            if (t != null)
                yield return t.WaitForCompletion();
        }

        for (_i = 0; _i < _finalClear.Count; _i++)
        {
            Candy c = _finalClear[_i];

            if (_spawnPos.x != -1 && c.GridPos.x == _spawnPos.x && c.GridPos.y == _spawnPos.y)
                continue;

            CandyPool.Instance.Return(c);
            _grid.ClearCell(c.GridPos);
        }
    }

    //  BUILD LIST 

    private void BuildClearList(List<Candy> input, List<Candy> result)
    {
        result.Clear();

        int i;

        for (i = 0; i < input.Count; i++)
        {
            Candy c = input[i];
            if (!Contains(result, c))
                result.Add(c);
        }

        int index = 0;

        while (index < result.Count)
        {
            Candy c = result[index];

            if (c.IsSpecial)
            {
                ExpandSpecial(c, result);
            }

            index++;
        }
    }

    private void ExpandSpecial(Candy c, List<Candy> list)
    {
        int r = c.GridPos.x;
        int col = c.GridPos.y;

        int i;
        Candy t;

        // row
        for (i = 0; i < _grid.Cols; i++)
        {
            t = _grid.GetCandy(r, i);
            if (t != null && !Contains(list, t))
                list.Add(t);
        }

        // col
        for (i = 0; i < _grid.Rows; i++)
        {
            t = _grid.GetCandy(i, col);
            if (t != null && !Contains(list, t))
                list.Add(t);
        }
    }

    private bool Contains(List<Candy> list, Candy c)
    {
        int i;

        for (i = 0; i < list.Count; i++)
        {
            if (list[i] == c)
                return true;
        }

        return false;
    }

    //  SPECIAL 

    private void HandleSpecialSpawn()
    {
        int spawnIndex = -1;

        for (_i = 0; _i < _matches.Count; _i++)
        {
            if (_matches[_i].Count >= 4)
            {
                spawnIndex = _i;
                break;
            }
        }

        if (spawnIndex == -1)
        {
            _spawnPos.x = -1;
            return;
        }

        MatchResult m = _matches[spawnIndex];

        int mid = m.Positions.Count / 2;
        _spawnPos = m.Positions[mid];

        Candy baseCandy = _grid.GetCandy(_spawnPos);
        if (baseCandy != null)
            _spawnType = baseCandy.CandyType;
        else
            _spawnType = m.MatchedType;

        Candy old = _grid.GetCandy(_spawnPos);
        if (old != null)
        {
            CandyPool.Instance.Return(old);
            _grid.ClearCell(_spawnPos);
        }

        SpawnSpecial();
    }
    private void SpawnSpecial()
    {
        Candy candy = CandyPool.Instance.Get();

        candy.Initialize(
            GetTile(_spawnType),
            CandyPower.LineBlast,
            _spawnPos,
            _grid.GridToWorld(_spawnPos),
            _settings.candyScale
        );

        _grid.SetCandy(_spawnPos, candy);

        GameEvents.SpecialActivated();
    }

    private TileData GetTile(CandyType type)
    {
        for (_i = 0; _i < _level.normalTiles.Length; _i++)
        {
            if (_level.normalTiles[_i].tileType == type)
                return _level.normalTiles[_i];
        }

        return _level.normalTiles[0];
    }
}