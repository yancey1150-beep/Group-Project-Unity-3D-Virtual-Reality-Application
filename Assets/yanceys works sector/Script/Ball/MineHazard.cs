// MineHazard.cs — Attach to Mine Prefab (Collider with IsTrigger = true)
using UnityEngine;

public class MineHazard : MonoBehaviour
{
    private BallController owner;
    private float damage;

    public void Init(BallController ownerBall, float dmg)
    {
        owner = ownerBall;
        damage = dmg;
        Destroy(gameObject, 10f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out BallController target) && target != owner)
        {
            Vector3 knockDir = (target.transform.position - transform.position).normalized;
            target.TakeDamage(damage, owner, transform.position);
            target.ApplyKnockback(knockDir);
            Destroy(gameObject);
        }
    }
}
