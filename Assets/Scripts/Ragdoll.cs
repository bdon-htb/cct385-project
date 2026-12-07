using UnityEngine;

public class Ragdoll : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Transform skeletonRoot;

    private Rigidbody[] rigidBodies;
    private Collider[] ragdollColliders;

    public bool IsActive { get; private set; }

    private void Awake()
    {
        rigidBodies = skeletonRoot.GetComponentsInChildren<Rigidbody>();

        ragdollColliders = new Collider[rigidBodies.Length];

        for (int i = 0; i < rigidBodies.Length; i++)
        {
            ragdollColliders[i] = rigidBodies[i].GetComponent<Collider>();
        }

        SetActive(false);
    }

    public void SetActive(bool active)
    {
        IsActive = active;
        animator.enabled = !active;

        foreach (Rigidbody rb in rigidBodies)
        {
            rb.isKinematic = !active;
            rb.useGravity = active;
        }

        foreach (Collider col in ragdollColliders)
        {
            if (col != null)
                col.enabled = active;
        }
    }
}