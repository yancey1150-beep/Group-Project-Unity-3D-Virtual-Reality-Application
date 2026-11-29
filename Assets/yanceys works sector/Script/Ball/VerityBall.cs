// VerityBall.cs — 30% chance on damage taken to transform (max 2x: +15% scale, +20 dmg, +1 speed)
using UnityEngine;

public class VerityBall : BallController
{
    private int transformCount;

    public override void Initialize()
    {
        base.Initialize();
        transformCount = 0;
    }

    protected override void OnDamageTaken(float amount, BallController attacker, bool isCollisionDamage, bool isReflected)
    {
        if (transformCount >= 2) return;

        if (Random.value <= 0.30f)
        {
            transformCount++;
            transform.localScale *= 1.15f;
            currentDamage += 20f;
            currentSpeed += 1f;
        }
    }
}
