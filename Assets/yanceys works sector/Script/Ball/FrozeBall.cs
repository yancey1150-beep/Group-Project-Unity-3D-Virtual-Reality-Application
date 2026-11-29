// FrozeBall.cs — Leaves ice trail triggers that freeze enemies for 3s and deal 4 damage
using System.Collections;
using UnityEngine;

public class FrozeBall : BallController
{
    [Header("Ice Trail")]
    public IceTrailHazard icePrefab;
    public float dropInterval = 0.25f;

    public override void Launch(Vector3 direction)
    {
        base.Launch(direction);
        StartCoroutine(DropIceRoutine());
    }

    private IEnumerator DropIceRoutine()
    {
        while (isBattling)
        {
            yield return new WaitForSeconds(dropInterval);
            if (isBattling && !isFrozen && icePrefab != null)
            {
                IceTrailHazard ice = Instantiate(icePrefab, transform.position, Quaternion.identity);
                ice.Init(this, 4f, 3f);
            }
        }
    }
}
