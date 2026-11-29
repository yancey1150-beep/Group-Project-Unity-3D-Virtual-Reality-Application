// EightBall.cs — Every 3s aims a pool cue at the enemy and strikes for 20 damage
using System.Collections;
using UnityEngine;

public class EightBall : BallController
{
    [Header("8-Ball Cue Skill")]
    public GameObject cueVisualPrefab;
    public float skillInterval = 3f;
    public float cueDamage = 20f;
    public float cueRange = 8f;

    public override void Launch(Vector3 direction)
    {
        base.Launch(direction);
        StartCoroutine(CueAttackRoutine());
    }

    private IEnumerator CueAttackRoutine()
    {
        while (isBattling)
        {
            yield return new WaitForSeconds(skillInterval);
            if (!isBattling || isFrozen || EnemyTarget == null || !EnemyTarget.gameObject.activeInHierarchy)
                continue;

            Vector3 dirToEnemy = (EnemyTarget.transform.position - transform.position).normalized;
            dirToEnemy.y = 0f;

            if (cueVisualPrefab != null)
            {
                GameObject cue = Instantiate(cueVisualPrefab, transform.position, Quaternion.LookRotation(dirToEnemy));
                Destroy(cue, 0.4f);
            }

            if (Physics.Raycast(transform.position, dirToEnemy, out RaycastHit hit, cueRange))
            {
                if (hit.collider.TryGetComponent(out BallController target) && target == EnemyTarget)
                {
                    target.TakeDamage(cueDamage, this, hit.point);
                }
            }
        }
    }
}
