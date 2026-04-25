using UnityEngine;

public class GridManager : MonoBehaviour
{
    [SerializeField] private GameSettings gameSettings;

    private LevelData _levelData;

    public int Rows { get; private set; }
    public int Cols { get; private set; }

    private Candy[,] _grid;

    //  LEVEL 

    public void SetLevel(LevelData levelData)
    {
        _levelData = levelData;
    }

    public void Initialize()
    {
        Rows = _levelData.rows;
        Cols = _levelData.cols;

        _grid = new Candy[Rows, Cols];
    }

    //  GRID 

    public Candy GetCandy(int row, int col)
    {
        if (!IsValid(row, col)) return null;
        return _grid[row, col];
    }

    public Candy GetCandy(Vector2Int pos)
    {
        return GetCandy(pos.x, pos.y);
    }

    public void SetCandy(Vector2Int pos, Candy candy)
    {
        _grid[pos.x, pos.y] = candy;

        if (candy != null)
            candy.SetGridPos(pos);
    }

    public void ClearCell(Vector2Int pos)
    {
        _grid[pos.x, pos.y] = null;
    }

    public bool AreAdjacent(Vector2Int a, Vector2Int b)
    {
        int dr = Mathf.Abs(a.x - b.x);
        int dc = Mathf.Abs(a.y - b.y);

        return (dr == 1 && dc == 0) || (dr == 0 && dc == 1);
    }

    //  WORLD 

    public Vector3 GridToWorld(Vector2Int pos)
    {
        return GridToWorld(pos.x, pos.y);
    }

    public Vector3 GridToWorld(int row, int col)
    {
        float step = gameSettings.cellSize + gameSettings.tileSpacing;

        float ox = -(Cols - 1) * step * 0.5f;
        float oy = -(Rows - 1) * step * 0.5f;

        return new Vector3(
            ox + col * step,
            oy + row * step,
            0f
        );
    }

    public Vector3 SpawnWorldPos(int col, int rowAbove)
    {
        return GridToWorld(Rows + rowAbove, col);
    }

    //  UTIL 

    private bool IsValid(int row, int col)
    {
        return row >= 0 && row < Rows && col >= 0 && col < Cols;
    }

    public bool IsValid(Vector2Int pos)
    {
        return IsValid(pos.x, pos.y);
    }
}