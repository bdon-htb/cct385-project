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

    private bool ending;
    private bool restarting;

    private void OnEnable() => playerHealth.OnDeath += HandleDeath;
    private void OnDisable() => playerHealth.OnDeath -= HandleDeath;

    private void HandleDeath() => ShowAfterDelay(gameOverTitle);

    // Future outcomes can use the same screen without implementing their detection here.
    public void ShowAfterDelay(string title)
    {
        if (ending) return;
        ending = true;
        StartCoroutine(ShowScreen(title));
    }

    private IEnumerator ShowScreen(string title)
    {
        yield return new WaitForSeconds(delay);
        titleText.text = title;
        scoreText.text = $"SCORE: {score.Value:D6}";
        playerCamera.DisableGameplayInput();
        panel.SetActive(true);
    }

    public void Restart()
    {
        if (restarting) return;
        restarting = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
