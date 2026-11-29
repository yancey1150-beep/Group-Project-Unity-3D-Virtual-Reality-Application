// AxeBall.cs — Swings a child axe hitbox; faster spin as HP decreases (-5 HP => +0.5 speed scale)
using UnityEngine;

public class AxeBall : BallController
{
    [Header("Axe Pivot")]
    public Transform axePivot;
    public float baseSpinSpeed = 180f;
    public float spinBoostPer5HP = 30f;

    protected override void Awake()
    {
        base.Awake();
        // Keep the ball upright so the axe spins cleanly on the horizontal plane
        rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotation;
    }

    private void Update()
    {
        if (!isBattling || isFrozen || axePivot == null) return;

        float missingHP = Mathf.Max(0f, MaxHP - currentHP);
        float steps = Mathf.Floor(missingHP / 5f);
        float spinSpeed = baseSpinSpeed + (steps * spinBoostPer5HP);

        axePivot.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
    }
}