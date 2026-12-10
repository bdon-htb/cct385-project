using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndScreenController : MonoBehaviour
{
    [SerializeField] private Health playerHealth;
    [SerializeField] private PlayerCamera playerCamera;
    [SerializeField] private ScoreVariableSO score;
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField, Min(0f)] private float delay = 3f;
    [SerializeField] private string gameOverTitle = "GAME OVER";
    [SerializeField] private string victoryTitle = "VICTORY";
    [SerializeField] private Color victoryColor = new Color(1f, 0.85f, 0f);

    public enum LevelOutcome { None, Defeat, Victory }
    public LevelOutcome Outcome { get; private set; }
    public event Action OnVictoryRegistered;

    private Color gameOverColor;
    private bool restarting;

    private void Awake() => gameOverColor = titleText.color;
    private void OnEnable() => playerHealth.OnDeath += HandleDeath;
    private void OnDisable() => playerHealth.OnDeath -= HandleDeath;

    private void HandleDeath() => ShowAfterDelay(gameOverTitle);

    public void ShowAfterDelay(string title)
    {
        if (Outcome != LevelOutcome.None) return;
        Outcome = LevelOutcome.Defeat;
        StartCoroutine(ShowScreen(title));
    }

    public bool TryCompleteLevel(Health enteringPlayer)
    {
        if (Outcome != LevelOutcome.None || enteringPlayer != playerHealth || playerHealth.IsDead)
            return false;

        Outcome = LevelOutcome.Victory;
        playerHealth.BlockDamage();
        playerHealth.GetComponent<PlayerMovement>().LockGameplayInput();
        playerHealth.GetComponent<PlayerArchery>().LockGameplayInput();
        playerCamera.DisableGameplayInput();
        foreach (var enemy in FindObjectsByType<EnemyAI>())
        {
            if (enemy.gameObject.scene == gameObject.scene)
                enemy.SuspendForVictory();
        }

        // Reward listeners can update the score before it is read for the screen.
        OnVictoryRegistered?.Invoke();
        DisplayScreen(victoryTitle, victoryColor);
        return true;
    }

    private IEnumerator ShowScreen(string title)
    {
        yield return new WaitForSeconds(delay);
        playerCamera.DisableGameplayInput();
        DisplayScreen(title, gameOverColor);
    }

    private void DisplayScreen(string title, Color color)
    {
        score.Freeze();
        titleText.text = title;
        titleText.color = color;
        scoreText.text = $"SCORE: {score.Value:D6}";
        panel.SetActive(true);
    }

    public void Restart()
    {
        if (restarting) return;
        restarting = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
