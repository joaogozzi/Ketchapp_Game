using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private UiController ui;
    [SerializeField] private WinPopup winPopup;
    [SerializeField] private TargetController target;
    [SerializeField] private KnifeController knifeController;

    [SerializeField] private DifficultyConfig difficulty;
    [SerializeField] private int pointsPerKnife = 10;

    private int knivesAmt;
    private int knivesInFlight;
    private int pointsAtStageStart;
    private bool playing;
    private bool stageCleared;

    public int points { get; private set; }
    public int maxKnives { get; private set; }
    public int currentStage { get; private set; }

    public int StageScore => points - pointsAtStageStart;

    public int KnivesAmt
    {
        get { return knivesAmt; }
        set
        {
            if (value <= 0)
                knivesAmt = 0;
            else
                knivesAmt = value;
        }
    }

    private static GameManager instance = null;
    public static GameManager Instance { get { return instance; } }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
            Destroy(gameObject);
    }

    public void StartGame()
    {
        currentStage = 1;
        pointsAtStageStart = 0;
        StartStage();
    }

    private void StartStage()
    {
        CancelInvoke();

        StageData stageData = difficulty.Evaluate(currentStage);

        maxKnives = stageData.knives;
        KnivesAmt = maxKnives;
        knivesInFlight = 0;
        points = pointsAtStageStart;
        playing = true;
        stageCleared = false;

        winPopup.RestartScreen();
        target.ResetTarget();
        target.ApplyDifficulty(stageData.speed, stageData.speedVariation);
        knifeController.PrepareLevel(target, stageData.obstacles, stageData.seed);

        ui.UpdatePoints();
        ui.UpdateKnives();
        ui.SetCurrentStage();
    }

    public void RestartGame()
    {
        StartStage();
    }

    public void NextStage()
    {
        if (!stageCleared)
            return;

        currentStage++;
        pointsAtStageStart = points;
        StartStage();
    }

    public void AddPoints(int point)
    {
        points += point;
        ui.UpdatePoints();
    }

    public void KnifeUsed()
    {
        if (knivesAmt == 0)
            return;

        knivesAmt--;
        knivesInFlight++;
        ui.UpdateKnives();
    }

    public bool CanThrow()
    {
        return playing && knivesAmt >= 1;
    }

    public void KnifeStuck()
    {
        if (!playing)
            return;

        knivesInFlight--;
        AddPoints(pointsPerKnife);

        if (knivesAmt == 0 && knivesInFlight <= 0)
        {
            playing = false;
            stageCleared = true;
            winPopup.OpenWinPopUp();
        }
    }

    public void KnifeFailed()
    {
        if (!playing)
            return;

        playing = false;
        winPopup.OpenLosePopUp();
    }
}