// VampireBall.cs — Restores 5 HP when dealing collision damage
using UnityEngine;

public class VampireBall : BallController
{
    protected override void OnEnemyHit(BallController enemy, Vector3 hitPoint)
    {
        Heal(5f);
    }
}
