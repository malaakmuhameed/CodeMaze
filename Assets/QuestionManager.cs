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
    private bool answerPending;
    public bool IsOpen => currentDoor != null;
    public static bool BlocksPlayerMovement { get; private set; }

    private void Awake()
    {
        questionPanel.SetActive(false);
        closeButton.onClick.AddListener(Close);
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
        questionText.text = question.questionText;
        feedbackText.text = string.Empty;
        for (int i = 0; i < 4; i++)
        {
            answerTexts[i].text = question.answers[i];
            answerButtons[i].interactable = true;
        }
        questionPanel.SetActive(true);
    }

    public void SelectAnswer(int index)
    {
        if (!IsOpen || answerPending || index < 0 || index > 3) return;
        if (index != currentDoor.Question.correctAnswerIndex)
        {
            feedbackText.text = "Incorrect. Try again!";
            ScoreManager.Instance?.AnswerIncorrectly();
            if (GameFlowUI.BlocksGameplay) return;
            answerPending = true;
            StartCoroutine(EnableRetry());
            return;
        }

        answerPending = true;
        feedbackText.text = "Correct!";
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
