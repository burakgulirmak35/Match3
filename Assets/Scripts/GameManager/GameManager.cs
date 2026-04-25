using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Level")]
    [SerializeField] private int currentLevel = 0;
    [SerializeField] private LevelData[] levels;

    public LevelData CurrentLevelData { get; private set; }

    public GameState CurrentState { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        LoadLevel();
    }

    private void LoadLevel()
    {
        if (levels == null || levels.Length == 0)
        {
            Debug.LogError("Level list boş!");
            return;
        }

        int index = Mathf.Clamp(currentLevel, 0, levels.Length - 1);

        LevelData level = levels[index];

        Debug.Log($"Loaded Level: {index}");

        GameEvents.LevelLoaded(level);
    }

    // Eventten gelecek
    public void SetState(GameState state)
    {
        CurrentState = state;
    }
}