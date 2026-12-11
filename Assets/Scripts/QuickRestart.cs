using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

public class QuickRestart : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private EndScreenController endScreen;
    [SerializeField] private GameObject prompt;
    [SerializeField] private TMP_Text promptText;
    [SerializeField] private Image progress;
    [SerializeField, Min(0.01f)] private float holdDuration = 1f;

    private InputAction restart;
    private float heldTime;
    private bool armed;

    private void Awake()
    {
        restart = inputActions.FindAction("Player/RestartLevel", true);
        prompt.SetActive(false);
    }

    private void OnEnable() => restart.Enable();
    private void OnDisable()
    {
        restart.Disable();
        heldTime = 0f;
        armed = false;
        if (prompt != null) prompt.SetActive(false);
    }

    private void Update()
    {
        bool anyHeld = false;
        foreach (var bindingControl in restart.controls)
            if (bindingControl is ButtonControl button && button.isPressed) { anyHeld = true; break; }

        if (!anyHeld)
        {
            armed = true;
            heldTime = 0f;
            prompt.SetActive(false);
            return;
        }
        if (!armed) return;

        heldTime += Time.unscaledDeltaTime;
        var control = restart.activeControl;
        string label = control != null ? control.displayName : "Restart";
        promptText.text = $"HOLD {label.ToUpperInvariant()} TO RESTART";
        float fraction = Mathf.Clamp01(heldTime / Mathf.Max(holdDuration, 0.01f));
        progress.rectTransform.localScale = new Vector3(fraction, 1f, 1f);
        prompt.SetActive(true);
        if (heldTime >= holdDuration)
        {
            armed = false;
            endScreen.Restart();
        }
    }
}
