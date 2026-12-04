using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestionManager : MonoBehaviour
{
    [SerializeField] private GameObject questionPanel;
    [SerializeField] private TMP_Text questionText;
    [SerializeField] private TMP_Text feedbackText;
    [SerializeField] private Button[] answerButtons = new Button[4];
    [SerializeField] private TMP_Text[] answerTexts = new TMP_Text[4];
    [SerializeField] private Button closeButton;

    private DoorController currentDoor;
    private Coroutine closeRoutine;
    private QuestionPanelLayout panelLayout;
    private bool answerPending;
    public bool IsOpen => currentDoor != null;
    public static bool BlocksPlayerMovement { get; private set; }

    private void Awake()
    {
        questionPanel.SetActive(false);
        closeButton.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); Close(); });
        for (int i = 0; i < 4; i++)
        {
            int answerIndex = i;
            answerButtons[i].onClick.AddListener(() => SelectAnswer(answerIndex));
        }
    }

    private void OnDisable()
    {
        BlocksPlayerMovement = false;
    }

    public void Show(DoorController door)
    {
        if (IsOpen || door == null || GameFlowUI.BlocksGameplay) return;
        DoorQuestion question = door.Question;
        if (question == null || question.answers == null || question.answers.Length != 4) return;

        currentDoor = door;
        answerPending = false;
        BlocksPlayerMovement = true;
        AudioManager.Instance?.StopWalking();
        questionText.richText = false;
        questionText.text = question.questionText;
        feedbackText.text = string.Empty;
        for (int i = 0; i < 4; i++)
        {
            answerTexts[i].text = question.answers[i];
            answerButtons[i].interactable = true;
        }
        questionPanel.SetActive(true);
        if (panelLayout == null)
        {
            panelLayout = questionPanel.GetComponent<QuestionPanelLayout>();
            if (panelLayout == null) panelLayout = questionPanel.AddComponent<QuestionPanelLayout>();
            panelLayout.Configure(questionText, feedbackText, answerButtons, answerTexts, closeButton);
        }
        panelLayout.Refresh();
    }

    public void SelectAnswer(int index)
    {
        if (!IsOpen || answerPending || index < 0 || index > 3) return;
        AudioManager.Instance?.PlayButton();
        if (index != currentDoor.Question.correctAnswerIndex)
        {
            AudioManager.Instance?.PlayWrong();
            feedbackText.text = "Incorrect. Try again!";
            panelLayout.Refresh();
            ScoreManager.Instance?.AnswerIncorrectly();
            if (GameFlowUI.BlocksGameplay) return;
            answerPending = true;
            StartCoroutine(EnableRetry());
            return;
        }

        answerPending = true;
        AudioManager.Instance?.PlayCorrect();
        feedbackText.text = "Correct!";
        panelLayout.Refresh();
        for (int i = 0; i < 4; i++) answerButtons[i].interactable = false;
        ScoreManager.Instance?.AnswerCorrectly();
        currentDoor.OpenDoor();
        closeRoutine = StartCoroutine(CloseAfterFeedback());
    }

    private IEnumerator EnableRetry()
    {
        yield return new WaitForSecondsRealtime(0.3f);
        answerPending = false;
    }

    private IEnumerator CloseAfterFeedback()
    {
        yield return new WaitForSecondsRealtime(0.8f);
        closeRoutine = null;
        Close();
    }

    public void Close()
    {
        if (closeRoutine != null)
        {
            StopCoroutine(closeRoutine);
            closeRoutine = null;
        }
        currentDoor = null;
        answerPending = false;
        BlocksPlayerMovement = false;
        questionPanel.SetActive(false);
    }
}
