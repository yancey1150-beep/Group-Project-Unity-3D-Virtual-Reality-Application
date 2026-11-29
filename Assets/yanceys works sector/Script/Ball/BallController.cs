using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class BallController : MonoBehaviour
{
    [Header("Data & VFX")]
    public BallData data;
    public ParticleSystem collisionVFX;

    [Header("Physics Safety")]
    public float maxSpeed = 25f;
    public bool full3DMovement = false;
    public float freezeImmunityDuration = 1.5f;

    protected Rigidbody rb;
    protected float currentHP;
    protected float currentSpeed;
    protected float currentDamage;
    protected bool isBattling;
    protected bool isFrozen;

    private Vector3 initialScale;
    private float lastHitTime;
    private float freezeImmuneUntil;
    private const float HitCooldown = 0.08f;

    public BallController EnemyTarget { get; set; }
    public float CurrentHP => currentHP;
    public float MaxHP => data != null ? data.maxHP : 100f;

    public event Action<float, float> OnHealthChanged;
    public event Action<float, Vector3> OnDamageNumberRequested;
    public event Action<BallController> OnBallDied;

    protected virtual void Awake()
    {
        initialScale = transform.localScale;

        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.linearDamping = 0f;
        rb.angularDamping = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.maxLinearVelocity = maxSpeed;
        rb.constraints = full3DMovement
            ? RigidbodyConstraints.None
            : RigidbodyConstraints.FreezePositionY;
    }

    public virtual void Initialize()
    {
        StopAllCoroutines();
        isFrozen = false;
        isBattling = false;
        freezeImmuneUntil = 0f;

        currentHP = data.maxHP;
        currentSpeed = Mathf.Min(data.baseSpeed, maxSpeed);
        currentDamage = data.baseDamage;

        rb.maxLinearVelocity = maxSpeed;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.localScale = initialScale;

        OnHealthChanged?.Invoke(currentHP, data.maxHP);
    }

    public virtual void Launch(Vector3 direction)
    {
        Vector3 launchDir = full3DMovement
            ? direction
            : new Vector3(direction.x, 0f, direction.z);

        launchDir = launchDir.sqrMagnitude > 0.001f ? launchDir.normalized : Vector3.forward;

        currentSpeed = Mathf.Min(currentSpeed, maxSpeed);
        isBattling = true;
        rb.linearVelocity = launchDir * currentSpeed;
    }

    public void StopBall()
    {
        isBattling = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    protected virtual void FixedUpdate()
    {
        if (!isBattling) return;

        if (isFrozen)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }

        currentSpeed = Mathf.Min(currentSpeed, maxSpeed);
        rb.maxLinearVelocity = maxSpeed;

        Vector3 vel = rb.linearVelocity;
        if (!full3DMovement) vel.y = 0f;

        if (vel.sqrMagnitude > 0.001f)
            rb.linearVelocity = vel.normalized * currentSpeed;
    }

    protected virtual void OnCollisionEnter(Collision collision)
    {
        if (!isBattling) return;

        if (collision.gameObject.CompareTag("Wall"))
        {
            OnWallHit(collision);
            ApplyAntiStuckPerturbation();
        }
        else if (collision.gameObject.TryGetComponent(out BallController enemy))
        {
            if (Time.time - lastHitTime < HitCooldown) return;
            lastHitTime = Time.time;

            Vector3 hitPoint = collision.contacts.Length > 0 ? collision.contacts[0].point : transform.position;
            SpawnHitVFX(hitPoint);

            enemy.TakeDamage(currentDamage, this, hitPoint, isCollisionDamage: true);
            OnEnemyHit(enemy, hitPoint);
        }
    }

    private void ApplyAntiStuckPerturbation()
    {
        Vector3 vel = full3DMovement
            ? rb.linearVelocity
            : new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        if (vel.sqrMagnitude < 0.001f) return;

        currentSpeed = Mathf.Min(currentSpeed, maxSpeed);

        float randomYaw = UnityEngine.Random.Range(-3f, 3f);
        float randomPitch = full3DMovement ? UnityEngine.Random.Range(-3f, 3f) : 0f;
        Vector3 perturbedDir = Quaternion.Euler(randomPitch, randomYaw, 0f) * vel.normalized;

        if (!full3DMovement) perturbedDir.y = 0f;
        rb.linearVelocity = perturbedDir.normalized * currentSpeed;
    }

    public virtual void TakeDamage(float amount, BallController attacker, Vector3 hitPoint, bool isCollisionDamage = false, bool isReflected = false)
    {
        if (!isBattling || currentHP <= 0f) return;

        currentHP = Mathf.Max(0f, currentHP - amount);
        OnHealthChanged?.Invoke(currentHP, data.maxHP);
        OnDamageNumberRequested?.Invoke(amount, hitPoint);

        OnDamageTaken(amount, attacker, isCollisionDamage, isReflected);

        if (currentHP <= 0f)
            Die();
    }

    public void Heal(float amount)
    {
        if (currentHP <= 0f) return;

        currentHP = Mathf.Min(data.maxHP, currentHP + amount);
        OnHealthChanged?.Invoke(currentHP, data.maxHP);
    }

    public void ApplyFreeze(float duration)
    {
        if (!isBattling || isFrozen || Time.time < freezeImmuneUntil) return;
        StartCoroutine(FreezeRoutine(duration));
    }

    private IEnumerator FreezeRoutine(float duration)
    {
        Vector3 savedDir = rb.linearVelocity.sqrMagnitude > 0.01f
            ? rb.linearVelocity.normalized
            : Vector3.forward;

        isFrozen = true;
        yield return new WaitForSeconds(duration);
        isFrozen = false;
        freezeImmuneUntil = Time.time + freezeImmunityDuration;

        if (isBattling)
            rb.linearVelocity = savedDir * Mathf.Min(currentSpeed, maxSpeed);
    }

    public void ApplyKnockback(Vector3 direction)
    {
        if (!isBattling || isFrozen) return;

        Vector3 knockDir = full3DMovement
            ? direction
            : new Vector3(direction.x, 0f, direction.z);

        if (knockDir.sqrMagnitude > 0.001f)
            rb.linearVelocity = knockDir.normalized * Mathf.Min(currentSpeed, maxSpeed);
    }

    protected void SpawnHitVFX(Vector3 point)
    {
        if (collisionVFX != null)
            Instantiate(collisionVFX, point, Quaternion.identity);
    }

    protected virtual void OnWallHit(Collision wall) { }
    protected virtual void OnEnemyHit(BallController enemy, Vector3 hitPoint) { }
    protected virtual void OnDamageTaken(float amount, BallController attacker, bool isCollisionDamage, bool isReflected) { }

    protected virtual void Die()
    {
        StopBall();
        OnBallDied?.Invoke(this);
        gameObject.SetActive(false);
    }
}
