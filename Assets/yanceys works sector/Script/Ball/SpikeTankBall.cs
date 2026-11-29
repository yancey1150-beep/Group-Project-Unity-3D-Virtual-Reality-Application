// SpikeTankBall.cs — Reflects 6 flat damage when hit by an enemy collision
using UnityEngine;

public class SpikeTankBall : BallController
{
    protected override void OnDamageTaken(float amount, BallController attacker, bool isCollisionDamage, bool isReflected)
    {
        // Guard against reflected damage triggering an infinite loop between two SpikeTankBalls
        if (isCollisionDamage && !isReflected && attacker != null)
        {
            attacker.TakeDamage(6f, this, attacker.transform.position, isCollisionDamage: false, isReflected: true);
        }
    }
}
