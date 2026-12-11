using TMPro;
using UnityEngine;

public class EnemyAwarenessIndicator : MonoBehaviour
{
    [SerializeField] private EnemyAI enemyAI;
    [SerializeField] private Canvas indicatorCanvas;
    [SerializeField] private TMP_Text indicatorText;
    [SerializeField] private Color investigateColor = new Color(1f, 0.85f, 0f);
    [SerializeField] private Color alertColor = new Color(0.85f, 0.08f, 0.03f);
    [SerializeField, Min(0f)] private float maxVisibilityDistance = 20f;

    private void OnDisable()
    {
        indicatorCanvas.enabled = false;
    }

    private void LateUpdate()
    {
        var state = enemyAI.State;
        bool investigating = state == EnemyAI.EnemyState.Investigate;
        bool alert = state == EnemyAI.EnemyState.Chase || state == EnemyAI.EnemyState.Attack;
        Camera view = Camera.main;
        bool visible = !enemyAI.IsSuspended && (investigating || alert) && view != null &&
            (view.transform.position - indicatorCanvas.transform.position).sqrMagnitude <=
            maxVisibilityDistance * maxVisibilityDistance;

        indicatorCanvas.enabled = visible;
        if (!visible)
            return;

        indicatorText.text = investigating ? "?" : "!";
        indicatorText.color = investigating ? investigateColor : alertColor;
        indicatorCanvas.transform.rotation = view.transform.rotation;
    }
}
