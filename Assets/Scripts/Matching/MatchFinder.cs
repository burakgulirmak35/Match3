using System.Collections.Generic;
using UnityEngine;

public class MatchFinder
{
    private GridManager _grid;

    private List<MatchResult> _matches = new List<MatchResult>(64);
    public List<Vector2Int> FirstValidMove = new List<Vector2Int>(2);

    private Stack<MatchResult> _pool = new Stack<MatchResult>(64);

    private int _row;
    private int _col;

    private CandyType _currentType;

    private Vector2Int _tempPos;

    public MatchFinder(GridManager grid)
    {
        _grid = grid;
    }

    //  MATCH 

    public List<MatchResult> FindAllMatches()
    {
        ReleaseAllMatches();

        FindHorizontal();
        FindVertical();

        return _matches;
    }


    private Candy _firstCandy, _secondCandy;
    private void FindHorizontal()
    {
        int start;
        int length;


        for (_row = 0; _row < _grid.Rows; _row++)
        {
            _col = 0;

            while (_col < _grid.Cols)
            {
                _firstCandy = _grid.GetCandy(_row, _col);

                if (_firstCandy == null)
                {
                    _col++;
                    continue;
                }

                CandyType type = _firstCandy.CandyType;
                start = _col;

                while (_col < _grid.Cols)
                {
                    _secondCandy = _grid.GetCandy(_row, _col);
                    if (_secondCandy == null || _secondCandy.CandyType != type) break;
                    _col++;
                }

                length = _col - start;

                if (length >= 3)
                {
                    MatchResult m = GetMatch();
                    m.MatchedType = type;

                    for (int i = start; i < _col; i++)
                    {
                        _tempPos.x = _row;
                        _tempPos.y = i;
                        m.Positions.Add(_tempPos);
                    }

                    _matches.Add(m);
                }
            }
        }
    }


    private void FindVertical()
    {
        int start;
        int length;

        for (_col = 0; _col < _grid.Cols; _col++)
        {
            _row = 0;

            while (_row < _grid.Rows)
            {
                _firstCandy = _grid.GetCandy(_row, _col);

                if (_firstCandy == null)
                {
                    _row++;
                    continue;
                }

                CandyType type = _firstCandy.CandyType;
                start = _row;

                while (_row < _grid.Rows)
                {
                    _secondCandy = _grid.GetCandy(_row, _col);
                    if (_secondCandy == null || _secondCandy.CandyType != type) break;
                    _row++;
                }

                length = _row - start;

                if (length >= 3)
                {
                    MatchResult m = GetMatch();
                    m.MatchedType = type;

                    for (int i = start; i < _row; i++)
                    {
                        _tempPos.x = i;
                        _tempPos.y = _col;
                        m.Positions.Add(_tempPos);
                    }

                    _matches.Add(m);
                }
            }
        }
    }

    //  VALID MOVE 

    private Candy _firstMatchCandy, _secondMatchCandy, _thirdMatchCandy;
    public bool HasAnyMatch()
    {
        for (_row = 0; _row < _grid.Rows; _row++)
        {
            for (_col = 0; _col < _grid.Cols - 2; _col++)
            {
                _firstMatchCandy = _grid.GetCandy(_row, _col);
                if (_firstMatchCandy == null) continue;

                _currentType = _firstMatchCandy.CandyType;

                _secondMatchCandy = _grid.GetCandy(_row, _col + 1);
                if (_secondMatchCandy == null || _secondMatchCandy.CandyType != _currentType) continue;

                _thirdMatchCandy = _grid.GetCandy(_row, _col + 2);
                if (_thirdMatchCandy == null || _thirdMatchCandy.CandyType != _currentType) continue;

                return true;
            }
        }

        for (_col = 0; _col < _grid.Cols; _col++)
        {
            for (_row = 0; _row < _grid.Rows - 2; _row++)
            {
                _firstMatchCandy = _grid.GetCandy(_row, _col);
                if (_firstMatchCandy == null) continue;

                _currentType = _firstMatchCandy.CandyType;

                _secondMatchCandy = _grid.GetCandy(_row + 1, _col);
                if (_secondMatchCandy == null || _secondMatchCandy.CandyType != _currentType) continue;

                _thirdMatchCandy = _grid.GetCandy(_row + 2, _col);
                if (_thirdMatchCandy == null || _thirdMatchCandy.CandyType != _currentType) continue;

                return true;
            }
        }

        return false;
    }

    public bool HasPossibleMove()
    {
        FirstValidMove.Clear();

        for (_row = 0; _row < _grid.Rows; _row++)
        {
            for (_col = 0; _col < _grid.Cols; _col++)
            {
                if (_col < _grid.Cols - 1)
                {
                    if (WouldMatchAfterSwap(_row, _col, _row, _col + 1))
                    {
                        _tempPos.x = _row;
                        _tempPos.y = _col;
                        FirstValidMove.Add(_tempPos);

                        _tempPos.x = _row;
                        _tempPos.y = _col + 1;
                        FirstValidMove.Add(_tempPos);

                        return true;
                    }
                }

                if (_row < _grid.Rows - 1)
                {
                    if (WouldMatchAfterSwap(_row, _col, _row + 1, _col))
                    {
                        _tempPos.x = _row;
                        _tempPos.y = _col;
                        FirstValidMove.Add(_tempPos);

                        _tempPos.x = _row + 1;
                        _tempPos.y = _col;
                        FirstValidMove.Add(_tempPos);

                        return true;
                    }
                }
            }
        }

        return false;
    }

    private Candy _tempCandyA, _tempCandyB;
    private bool WouldMatchAfterSwap(int r1, int c1, int r2, int c2)
    {
        _tempCandyA = _grid.GetCandy(r1, c1);
        _tempCandyB = _grid.GetCandy(r2, c2);

        if (_tempCandyA == null || _tempCandyB == null) return false;

        CandyType typeA = _tempCandyA.CandyType;
        CandyType typeB = _tempCandyB.CandyType;

        if (CheckMatchVirtual(r1, c1, typeB, r2, c2, typeA)) return true;
        if (CheckMatchVirtual(r2, c2, typeA, r1, c1, typeB)) return true;

        return false;
    }

    private bool CheckMatchVirtual(int r, int c, CandyType type, int rSwap, int cSwap, CandyType swapType)
    {
        int count = 1;

        int cc = c - 1;
        while (cc >= 0 && GetVirtualType(r, cc, rSwap, cSwap, swapType) == type)
        {
            count++;
            cc--;
        }

        cc = c + 1;
        while (cc < _grid.Cols && GetVirtualType(r, cc, rSwap, cSwap, swapType) == type)
        {
            count++;
            cc++;
        }

        if (count >= 3) return true;

        count = 1;

        int rr = r - 1;
        while (rr >= 0 && GetVirtualType(rr, c, rSwap, cSwap, swapType) == type)
        {
            count++;
            rr--;
        }

        rr = r + 1;
        while (rr < _grid.Rows && GetVirtualType(rr, c, rSwap, cSwap, swapType) == type)
        {
            count++;
            rr++;
        }

        return count >= 3;
    }

    private Candy _tempVirtualCandy;
    private CandyType GetVirtualType(int r, int c, int rSwap, int cSwap, CandyType swapType)
    {
        if (r == rSwap && c == cSwap)
            return swapType;

        _tempVirtualCandy = _grid.GetCandy(r, c);
        if (_tempVirtualCandy == null) return CandyType.None;

        return _tempVirtualCandy.CandyType;
    }

    //  POOL 

    private MatchResult GetMatch()
    {
        if (_pool.Count > 0)
        {
            MatchResult m = _pool.Pop();
            m.Positions.Clear();
            m.MatchedType = CandyType.None;
            return m;
        }

        return new MatchResult();
    }

    private void ReleaseAllMatches()
    {
        int i;

        for (i = 0; i < _matches.Count; i++)
        {
            MatchResult m = _matches[i];
            m.Positions.Clear();
            _pool.Push(m);
        }

        _matches.Clear();
    }
}