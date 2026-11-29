using System.Collections;
using TMPro;
using UnityEngine;

public class ArenaManager : MonoBehaviour
{
    public enum ArenaState { Aiming, Battling, RoundEnd, MatchOver }

    [Header("References")]
    public AimLauncher aimLauncher;
    public Transform playerSpawn;
    public Transform enemySpawn;

    [Header("Match Config")]
    public BallData playerBallData;
    public BallData enemyBallData;
    public int winsNeeded = 2; // 2 for Best-of-3, 1 for Beginner Gym

    [Header("HUD")]
    public TMP_Text scoreText;
    public TMP_Text statusText;

    public ArenaState CurrentState { get; private set; }

    private BallController playerBall;
    private BallController enemyBall;
    private int playerWins;
    private int enemyWins;
    private int currentRound = 1;

    private void OnEnable()
    {
        if (aimLauncher != null)
            aimLauncher.OnLaunchConfirmed += HandlePlayerLaunch;
    }

    private void OnDisable()
    {
        if (aimLauncher != null)
            aimLauncher.OnLaunchConfirmed -= HandlePlayerLaunch;
    }

    private void Start()
    {
        StartMatch();
    }

    public void StartMatch()
    {
        playerWins = 0;
        enemyWins = 0;
        currentRound = 1;
        StartRound();
    }

    private void StartRound()
    {
        CleanupBalls();
        CurrentState = ArenaState.Aiming;

        playerBall = SpawnBall(playerBallData, playerSpawn.position);
        enemyBall = SpawnBall(enemyBallData, enemySpawn.position);

        playerBall.EnemyTarget = enemyBall;
        enemyBall.EnemyTarget = playerBall;

        playerBall.OnBallDied += HandleBallDied;
        enemyBall.OnBallDied += HandleBallDied;

        UpdateHUD($"Round {currentRound} — Aim & Click to Launch!");
        aimLauncher.BeginAim(playerBall.transform);
    }

    private BallController SpawnBall(BallData data, Vector3 position)
    {
        GameObject obj = Instantiate(data.ballPrefab, position, Quaternion.identity);
        BallController controller = obj.GetComponent<BallController>();
        controller.data = data;
        controller.Initialize();
        return controller;
    }

    private void HandlePlayerLaunch(Vector3 playerDir)
    {
        if (CurrentState != ArenaState.Aiming) return;

        CurrentState = ArenaState.Battling;
        UpdateHUD($"Round {currentRound} — FIGHT!");

        // Launch player in chosen direction and AI in a randomized direction
        playerBall.Launch(playerDir);
        Vector3 aiDir = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward;
        enemyBall.Launch(aiDir);
    }

    private void HandleBallDied(BallController deadBall)
    {
        if (CurrentState != ArenaState.Battling) return;

        CurrentState = ArenaState.RoundEnd;
        playerBall.StopBall();
        enemyBall.StopBall();

        if (deadBall == enemyBall)
        {
            playerWins++;
            UpdateHUD("Player Wins the Round!");
        }
        else
        {
            enemyWins++;
            UpdateHUD("Enemy Wins the Round!");
        }

        StartCoroutine(NextStepRoutine());
    }

    private IEnumerator NextStepRoutine()
    {
        yield return new WaitForSeconds(2f);

        if (playerWins >= winsNeeded || enemyWins >= winsNeeded)
        {
            CurrentState = ArenaState.MatchOver;
            string winner = playerWins >= winsNeeded ? "VICTORY!" : "DEFEAT!";
            UpdateHUD($"{winner} ({playerWins} - {enemyWins})");
        }
        else
        {
            currentRound++;
            StartRound();
        }
    }

    private void CleanupBalls()
    {
        if (playerBall != null)
        {
            playerBall.OnBallDied -= HandleBallDied;
            Destroy(playerBall.gameObject);
        }
        if (enemyBall != null)
        {
            enemyBall.OnBallDied -= HandleBallDied;
            Destroy(enemyBall.gameObject);
        }
    }

    private void UpdateHUD(string message)
    {
        if (scoreText != null) scoreText.text = $"{playerWins} : {enemyWins}";
        if (statusText != null) statusText.text = message;
    }
}
