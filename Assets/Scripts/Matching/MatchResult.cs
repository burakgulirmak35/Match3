using System.Collections.Generic;
using UnityEngine;

public class MatchResult
{
    public List<Vector2Int> Positions { get; } = new();
    public CandyPower SpawnPower { get; set; } = CandyPower.None;
    public CandyType MatchedType { get; set; }
    public Vector2Int FocusPos { get; set; }

    public int Count => Positions.Count;

    public void Add(Vector2Int pos)
    {
        Positions.Add(pos);
    }
}
