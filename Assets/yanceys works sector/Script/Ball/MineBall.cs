// MineBall.cs — Spawns mines every 3s (or on wall hit) dealing 8 damage + knockback
using System.Collections;
using UnityEngine;

public class MineBall : BallController
{
    [Header("Mine Settings")]
    public MineHazard minePrefab;
    public bool spawnOnWallHit = false;
    public float spawnInterval = 3f;

    public override void Launch(Vector3 direction)
    {
        base.Launch(direction);
        if (!spawnOnWallHit)
            StartCoroutine(SpawnMineRoutine());
    }

    protected override void OnWallHit(Collision wall)
    {
        if (spawnOnWallHit)
            DropMine(wall.contacts.Length > 0 ? wall.contacts[0].point : transform.position);
    }

    private IEnumerator SpawnMineRoutine()
    {
        while (isBattling)
        {
            yield return new WaitForSeconds(spawnInterval);
            if (isBattling && !isFrozen)
                DropMine(transform.position);
        }
    }

    private void DropMine(Vector3 pos)
    {
        if (minePrefab == null) return;
        MineHazard mine = Instantiate(minePrefab, pos, Quaternion.identity);
        mine.Init(this, 8f);
    }
}
