// IceTrailHazard.cs — Attach to Ice Patch Prefab (Collider with IsTrigger = true)
using UnityEngine;

public class IceTrailHazard : MonoBehaviour
{
    private BallController owner;
    private float damage;
    private float freezeDuration;

    public void Init(BallController ownerBall, float dmg, float duration)
    {
        owner = ownerBall;
        damage = dmg;
        freezeDuration = duration;
        Destroy(gameObject, 4f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out BallController target) && target != owner)
        {
            target.TakeDamage(damage, owner, transform.position);
            target.ApplyFreeze(freezeDuration);
            Destroy(gameObject);
        }
    }
}
