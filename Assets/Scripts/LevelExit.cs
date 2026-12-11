using UnityEngine;

[RequireComponent(typeof(Collider))]
public class LevelExit : MonoBehaviour
{
    private bool activated;

    private void OnTriggerEnter(Collider other)
    {
        if (activated) return;
        var player = other.GetComponentInParent<PlayerHealth>();
        if (player == null) return;

        var controller = FindAnyObjectByType<EndScreenController>();
        if (controller != null && controller.TryCompleteLevel(player.GetComponent<Health>()))
            activated = true;
    }
}
