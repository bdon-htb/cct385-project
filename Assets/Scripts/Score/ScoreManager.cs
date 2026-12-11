using System.Collections.Generic;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private ScoreVariableSO score;

    [Header("Scoring")]
    [SerializeField, Min(0)] private int enemyKillPoints = 100;
    [SerializeField, Min(0)] private int headshotBonus = 50;
    [SerializeField, Min(0)] private int detectionPenalty = 50;
    [SerializeField, Min(0)] private int completionPoints = 500;
    [SerializeField, Min(0)] private int undetectedBonus = 250;
    [SerializeField, Min(0f)] private float detectionGracePeriod = 0.75f;

    private readonly HashSet<EnemyAI> seeingEnemies = new();
    private readonly HashSet<Health> scoredEnemies = new();
    private EndScreenController endScreen;
    private bool encounterActive;
    private float sightLostAt;

    public bool HasEverBeenDetected { get; private set; }

    private void Awake()
    {
        score.Reset();
        foreach (var controller in FindObjectsByType<EndScreenController>())
        {
            if (controller.gameObject.scene == gameObject.scene)
            {
                endScreen = controller;
                break;
            }
        }
    }

    private void OnEnable()
    {
        EnemyAI.OnDirectSightChanged += HandleDirectSight;
        ArrowProjectile.OnEnemyKilled += HandleEnemyKilled;
        if (endScreen != null) endScreen.OnVictoryRegistered += AwardCompletion;

        foreach (var enemy in FindObjectsByType<EnemyAI>())
            if (enemy.CanDirectlySeePlayer) HandleDirectSight(enemy, true);
    }

    private void OnDisable()
    {
        EnemyAI.OnDirectSightChanged -= HandleDirectSight;
        ArrowProjectile.OnEnemyKilled -= HandleEnemyKilled;
        if (endScreen != null) endScreen.OnVictoryRegistered -= AwardCompletion;
        seeingEnemies.Clear();
    }

    private void Update()
    {
        if (encounterActive && seeingEnemies.Count == 0 &&
            Time.time - sightLostAt >= detectionGracePeriod)
            encounterActive = false;
    }

    private void HandleDirectSight(EnemyAI enemy, bool visible)
    {
        if (enemy.gameObject.scene != gameObject.scene) return;
        if (!visible)
        {
            if (seeingEnemies.Remove(enemy) && seeingEnemies.Count == 0)
                sightLostAt = Time.time;
            return;
        }
        if (endScreen != null && endScreen.Outcome != EndScreenController.LevelOutcome.None)
            return;
        if (encounterActive && seeingEnemies.Count == 0 &&
            Time.time - sightLostAt >= detectionGracePeriod)
            encounterActive = false;
        if (!seeingEnemies.Add(enemy)) return;
        if (!encounterActive)
        {
            encounterActive = true;
            HasEverBeenDetected = true;
            score.Add(-detectionPenalty);
        }
    }

    private void HandleEnemyKilled(Health enemy, bool headshot)
    {
        if (enemy.gameObject.scene != gameObject.scene || !scoredEnemies.Add(enemy)) return;
        score.Add(enemyKillPoints);
        if (headshot) score.Add(headshotBonus);
    }

    private void AwardCompletion()
    {
        score.Add(completionPoints);
        if (!HasEverBeenDetected) score.Add(undetectedBonus);
    }

    public void AwardPoints(int points) => score.Add(points);
}
