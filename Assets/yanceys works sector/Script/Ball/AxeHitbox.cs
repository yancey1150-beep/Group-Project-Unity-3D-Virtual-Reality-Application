// AxeHitbox.cs — Attach to the Axe child object (Collider with IsTrigger = true)
using UnityEngine;

public class AxeHitbox : MonoBehaviour
{
    public BallController owner;
    public float axeDamage = 10f;
    private float lastSwingHit;

    private void OnTriggerEnter(Collider other)
    {
        if (Time.time - lastSwingHit < 0.25f) return;

        if (other.TryGetComponent(out BallController target) && target != owner)
        {
            lastSwingHit = Time.time;
            target.TakeDamage(axeDamage, owner, other.ClosestPoint(transform.position));
        }
    }
}
