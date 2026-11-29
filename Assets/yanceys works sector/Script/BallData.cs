using UnityEngine;

[CreateAssetMenu(fileName = "NewBallData", menuName = "BallBattle/BallData")]
public class BallData : ScriptableObject
{
    public string ballName;
    public float maxHP = 100f;
    public float baseSpeed = 10f;
    public float baseDamage = 5f;
    public GameObject ballPrefab;
}
