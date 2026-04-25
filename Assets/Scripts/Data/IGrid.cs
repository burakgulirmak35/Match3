using UnityEngine;

public interface IGrid
{
    int Rows { get; }
    int Cols { get; }

    Candy GetCandy(int row, int col);
    Candy GetCandy(Vector2Int pos);

    void SetCandy(Vector2Int pos, Candy candy);
    void ClearCell(Vector2Int pos);

    bool AreAdjacent(Vector2Int a, Vector2Int b);

    Vector3 GridToWorld(Vector2Int pos);
}