using UnityEngine;

public struct StageData
{
    public int knives;
    public float speed;
    public float speedVariation;
    public int obstacles;
    public int seed;
}

[CreateAssetMenu(fileName = "DifficultyConfig", menuName = "KnifeHit/Difficulty Config")]
public class DifficultyConfig : ScriptableObject
{
    public int baseKnives = 6;
    public int knivesEveryNStages = 2;
    public int maxKnives = 12;

    public float baseSpeed = 90f;
    public float speedPerStage = 8f;
    public float maxSpeed = 260f;
    public bool alternateDirection = true;

    public int variationStartStage = 3;
    [Range(0f, 1f)] public float variationPerStage = 0.15f;
    [Range(0f, 1f)] public float maxVariation = 1f;

    public int obstacleStartStage = 2;
    public int obstacleEveryNStages = 2;
    public int maxObstacles = 6;

    public StageData Evaluate(int stage)
    {
        stage = Mathf.Max(1, stage);

        StageData data = new StageData();

        data.knives = Mathf.Min(maxKnives, baseKnives + (stage - 1) / Mathf.Max(1, knivesEveryNStages));

        float speed = Mathf.Min(maxSpeed, baseSpeed + (stage - 1) * speedPerStage);
        if (alternateDirection && stage % 2 == 0) speed = -speed;
        data.speed = speed;

        data.speedVariation = stage >= variationStartStage
            ? Mathf.Clamp((stage - variationStartStage + 1) * variationPerStage, 0f, maxVariation)
            : 0f;

        data.obstacles = stage >= obstacleStartStage
            ? Mathf.Min(maxObstacles, 1 + (stage - obstacleStartStage) / Mathf.Max(1, obstacleEveryNStages))
            : 0;

        data.seed = stage * 7919 + 17;

        return data;
    }
}
