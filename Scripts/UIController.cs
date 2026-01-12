using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIController : MonoBehaviour
{
    [SerializeField] private TMP_Text turnText;
    [SerializeField] private TMP_Text playerHpText;
    [SerializeField] private TMP_Text enemyHpText;

    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text gameOverText;

    private GridManager grid;

    private void Start()
    {
        grid = FindObjectOfType<GridManager>();
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    private void Update()
    {
        if (TurnManager.Instance == null || grid == null) return;

        UpdateTurnText();
        UpdateHpText();
        UpdateGameOverPanel();
    }

    private void UpdateTurnText()
    {
        if (turnText == null) return;

        if (TurnManager.Instance.State == GameState.GameOver)
        {
            turnText.text = "Game Over";
            return;
        }

        string who = TurnManager.Instance.CurrentTurn == TurnState.PlayerTurn ? "Player" : "Enemy";
        turnText.text = $"Turn: {who}\nRound: {TurnManager.Instance.RoundCount}/{TurnManager.Instance.MaxRounds}";
    }

    private void UpdateHpText()
    {
        var p = grid.PlayerHealth;
        var e = grid.EnemyHealth;

        if (playerHpText != null && p != null) playerHpText.text = $"Player HP: {p.HP}";
        if (enemyHpText != null && e != null) enemyHpText.text = $"Enemy HP: {e.HP}";
    }

    private void UpdateGameOverPanel()
    {
        if (TurnManager.Instance.State != GameState.GameOver) return;

        if (gameOverPanel != null && !gameOverPanel.activeSelf)
            gameOverPanel.SetActive(true);

        if (gameOverText != null)
            gameOverText.text = grid.LastResultText;
    }

    // Button Restart
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Button Main Menu
    public void GoToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
