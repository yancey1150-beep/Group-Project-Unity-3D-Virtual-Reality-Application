// BerserkerBall.cs — +1 Damage and +0.5 Speed every wall bounce
using UnityEngine;

public class BerserkerBall : BallController
{
    protected override void OnWallHit(Collision wall)
    {
        currentDamage += 1f;
        currentSpeed += 0.5f;
    }
}