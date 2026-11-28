using UnityEngine;
using TMPro;
using DG.Tweening;

public class UiController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI pointsTxt;
    [SerializeField] private TextMeshProUGUI knivesTxt;
    [SerializeField] private TextMeshProUGUI stageTxt;
    [SerializeField] private CanvasGroup tapTxt;

    [SerializeField] private float fadeDuration = 0.5f;

    private Sequence _fadeSequence;

    private void Start()
    {
        FadeTapText();
    }

    public void UpdatePoints()
    {
        pointsTxt.text = GameManager.Instance.points.ToString();
    }

    public void UpdateKnives()
    {
        knivesTxt.text = $"{GameManager.Instance.KnivesAmt}/{GameManager.Instance.maxKnives} Knives";
    }

    public void SetCurrentStage()
    {
        stageTxt.text = $"Stage {GameManager.Instance.currentStage}";
    }

    void FadeTapText()
    {
        _fadeSequence = DOTween.Sequence();
        _fadeSequence
            .Append(tapTxt.DOFade(0f, fadeDuration).SetEase(Ease.InOutSine))
            .Append(tapTxt.DOFade(1f, fadeDuration).SetEase(Ease.InOutSine))
            .SetLoops(-1, LoopType.Restart);
    }
}