using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class WinPopup : MonoBehaviour
{
    [SerializeField] private MainMenuController mainMenu;

    [SerializeField] private GameObject blockInput;
    [SerializeField] private CanvasGroup panelAlpha;
    [SerializeField] private RectTransform window;
    [SerializeField] private TextMeshProUGUI titleTxt;
    [SerializeField] private TextMeshProUGUI pointsTxt;
    [SerializeField] private TextMeshProUGUI buttonTxt;
    [SerializeField] private Button nextButton;

    System.Action FINISH_CLOSE;

    private void Awake()
    {
        RestartScreen();
    }

    public void OpenWinPopUp()
    {
        RestartScreen();
        SetupWinPopUp();

        StartCoroutine(ShowPopup());
    }

    public void OpenLosePopUp()
    {
        RestartScreen();
        SetupLosePopUp();

        StartCoroutine(ShowPopup());
    }

    IEnumerator ShowPopup()
    {
        Tween t = null;

        panelAlpha.DOFade(1, 0.4f);
        t = window.DOAnchorPosY(-17.5f, 0.4f);

        yield return t.WaitForCompletion();

        blockInput.SetActive(false);
    }

    public void ClosePopUp(System.Action action)
    {
        FINISH_CLOSE = action;

        blockInput.SetActive(true);

        StartCoroutine(HidePopUp());
    }

    IEnumerator HidePopUp()
    {
        Tween t = null;

        panelAlpha.DOFade(0, 0.4f);
        t = window.DOAnchorPosY(-Screen.height, 0.4f);

        yield return t.WaitForCompletion();

        blockInput.SetActive(false);
        FINISH_CLOSE?.Invoke();
    }

    public void RestartScreen()
    {
        blockInput.SetActive(true);
        window.anchoredPosition = new Vector2(0, -Screen.height);
        panelAlpha.alpha = 0;
    }

    void SetupWinPopUp()
    {
        buttonTxt.text = "Next Stage";
        titleTxt.text = $"Stage {GameManager.Instance.currentStage} Complete!";
        pointsTxt.text = $"{GameManager.Instance.points} Points";
        nextButton.interactable = true;
        nextButton.onClick.AddListener(NextLvl);
        window.gameObject.SetActive(true);
    }

    void SetupLosePopUp()
    {
        buttonTxt.text = "Restart Stage";
        titleTxt.text = $"Stage {GameManager.Instance.currentStage} Lost!";
        pointsTxt.text = $"{GameManager.Instance.points} Points";
        nextButton.interactable = true;
        nextButton.onClick.AddListener(RestartLvl);
        window.gameObject.SetActive(true);
    }

    public void NextLvl()
    {
        nextButton.interactable = false;
        nextButton.onClick.RemoveAllListeners();
        ClosePopUp(GameManager.Instance.NextStage);
    }

    public void RestartLvl()
    {
        nextButton.interactable = false;
        nextButton.onClick.RemoveAllListeners();
        ClosePopUp(GameManager.Instance.RestartGame);
    }

    public void GoToMainMenu()
    {
        ClosePopUp(mainMenu.OpenMainMenu);
    }
}