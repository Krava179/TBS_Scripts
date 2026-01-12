using UnityEngine;
using UnityEngine.SceneManagement;

public enum TurnState { PlayerTurn, EnemyTurn }
public enum GameState { Playing, GameOver }

public class TurnManager : MonoBehaviour
{
    public static TurnManager Instance { get; private set; }

    [SerializeField] private int maxRounds = 50;

    public TurnState CurrentTurn { get; private set; } = TurnState.PlayerTurn;
    public GameState State { get; private set; } = GameState.Playing;

    public int RoundCount { get; private set; } = 0;
    public int MaxRounds => maxRounds;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Update()
    {
        // Quick restart
        if (State == GameState.GameOver && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public bool IsPlayerTurn() => CurrentTurn == TurnState.PlayerTurn;

    public void SetGameOver()
    {
        if (State == GameState.GameOver) return;

        State = GameState.GameOver;
        Debug.Log("GAME OVER");
    }

    // Switches between player/enemy turns
    public void EndTurn()
    {
        if (State == GameState.GameOver) return;

        CurrentTurn = (CurrentTurn == TurnState.PlayerTurn)
            ? TurnState.EnemyTurn
            : TurnState.PlayerTurn;

        Debug.Log(CurrentTurn == TurnState.PlayerTurn ? "Player turn" : "Enemy turn");
    }

    // Call once after both player and enemy have acted (end of full round)
    public bool OnRoundFinished()
    {
        if (State == GameState.GameOver) return false;

        RoundCount++;
        if (RoundCount >= maxRounds)
        {
            SetGameOver();
            return true; // timeout
        }

        return false;
    }
}

