using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [Header("Required References")]
    [SerializeField] private Health health;
    [SerializeField] private Image heartPrefab;
    [SerializeField] private Image damageOverlay;

    [Header("Heart Appearance")]
    [SerializeField] private Color fullHeartColor = Color.red;
    [SerializeField] private Color emptyHeartColor = Color.gray;

    [Header("Damage Feedback")]
    [SerializeField, Range(0f, 1f)]
    private float damageOpacity = 0.4f;

    [SerializeField, Min(0.01f)]
    private float damageFadeDuration = 0.5f;

    private int previousHealth;
    private float overlayAlpha;
    private Image[] hearts;

    private void OnEnable()
    {
        health.OnHealthChanged += RefreshHealth;

        if (hearts != null)
            RefreshHealth();
    }

    private void OnDisable()
    {
        health.OnHealthChanged -= RefreshHealth;
    }

    private void Start()
    {
        CreateHearts();

        previousHealth = health.Value;
        RefreshHealth();
        SetOverlayAlpha(0f);
    }

    private void Update()
    {
        if (overlayAlpha <= 0f)
            return;

        SetOverlayAlpha(
            Mathf.MoveTowards(
                overlayAlpha,
                0f,
                damageOpacity / damageFadeDuration
                    * Time.unscaledDeltaTime
            )
        );
    }

    private void CreateHearts()
    {
        hearts = new Image[health.MaxHealth];

        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i] = Instantiate(heartPrefab, transform);
        }
    }

    private void RefreshHealth()
    {
        if (hearts == null)
            return;

        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].color = i < health.Value
                ? fullHeartColor
                : emptyHeartColor;
        }

        if (health.Value < previousHealth)
            SetOverlayAlpha(damageOpacity);

        previousHealth = health.Value;
    }

    private void SetOverlayAlpha(float alpha)
    {
        overlayAlpha = alpha;

        Color color = damageOverlay.color;
        color.a = alpha;
        damageOverlay.color = color;
    }
}