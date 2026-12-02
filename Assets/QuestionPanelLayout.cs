using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Positions live text over the existing pixel-art question and answer borders.
public sealed class QuestionPanelLayout : MonoBehaviour
{
    private const float BaseWidth = 1000f;
    private const float BaseHeight = 523f;
    private const float SideInset = 115f;
    private const float RowGap = 30f;
    private const float QuestionTop = 0.735f;
    private const float QuestionBottom = 0.48f;
    private const float ButtonHeightRatio = 64f / BaseHeight;

    private RectTransform panel;
    private RectTransform questionViewport;
    private RectTransform questionContent;
    private ScrollRect questionScroll;
    private TMP_Text question;
    private TMP_Text feedback;
    private TMP_Text[] answers;
    private readonly RectTransform[] rows = new RectTransform[2];
    private readonly ScrollRect[] answerScrolls = new ScrollRect[4];
    private Vector2 lastParentSize;
    private bool ready;

    public void Configure(TMP_Text questionText, TMP_Text feedbackText, Button[] buttons,
        TMP_Text[] answerTexts, Button closeButton)
    {
        panel = (RectTransform)transform;
        question = questionText;
        feedback = feedbackText;
        answers = answerTexts;
        panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0.5f);
        panel.anchoredPosition = Vector2.zero;
        Image frame = GetComponent<Image>();
        if (frame != null) frame.preserveAspect = false;

        GameObject viewObject = new GameObject("QuestionViewport", typeof(RectTransform),
            typeof(Image), typeof(RectMask2D), typeof(ScrollRect));
        questionViewport = (RectTransform)viewObject.transform;
        questionViewport.SetParent(panel, false);
        questionViewport.anchorMin = new Vector2(0f, QuestionBottom);
        questionViewport.anchorMax = new Vector2(1f, QuestionTop);
        questionViewport.offsetMin = new Vector2(SideInset, 0f);
        questionViewport.offsetMax = new Vector2(-SideInset, 0f);
        Image viewImage = viewObject.GetComponent<Image>();
        viewImage.color = new Color(1f, 1f, 1f, 0f);
        viewImage.raycastTarget = true;

        GameObject contentObject = new GameObject("QuestionContent", typeof(RectTransform),
            typeof(VerticalLayoutGroup));
        questionContent = (RectTransform)contentObject.transform;
        questionContent.SetParent(questionViewport, false);
        questionContent.anchorMin = new Vector2(0f, 1f);
        questionContent.anchorMax = Vector2.one;
        questionContent.pivot = new Vector2(0.5f, 1f);
        questionContent.anchoredPosition = Vector2.zero;
        questionContent.sizeDelta = Vector2.zero;
        VerticalLayoutGroup column = contentObject.GetComponent<VerticalLayoutGroup>();
        column.childAlignment = TextAnchor.UpperCenter;
        column.childControlWidth = true;
        column.childControlHeight = true;
        column.childForceExpandWidth = true;
        column.childForceExpandHeight = false;

        question.rectTransform.SetParent(questionContent, false);
        question.gameObject.AddComponent<LayoutElement>();
        SetTextSettings(question, 28f);
        question.alignment = TextAlignmentOptions.Center;
        questionScroll = viewObject.GetComponent<ScrollRect>();
        questionScroll.viewport = questionViewport;
        questionScroll.content = questionContent;
        questionScroll.horizontal = false;
        questionScroll.movementType = ScrollRect.MovementType.Clamped;
        questionScroll.scrollSensitivity = 32f;

        feedback.rectTransform.SetParent(panel, false);
        feedback.rectTransform.anchorMin = feedback.rectTransform.anchorMax =
            new Vector2(0.5f, 0.462f);
        feedback.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        feedback.rectTransform.anchoredPosition = Vector2.zero;
        SetTextSettings(feedback, 22f);
        feedback.alignment = TextAlignmentOptions.Center;

        for (int row = 0; row < 2; row++)
        {
            GameObject rowObject = new GameObject("AnswerRow" + (row + 1),
                typeof(RectTransform), typeof(HorizontalLayoutGroup));
            RectTransform rowTransform = (RectTransform)rowObject.transform;
            rowTransform.SetParent(panel, false);
            float y = row == 0 ? 0.368f : 0.207f;
            rowTransform.anchorMin = rowTransform.anchorMax = new Vector2(0.5f, y);
            rowTransform.pivot = new Vector2(0.5f, 0.5f);
            rowTransform.anchoredPosition = Vector2.zero;
            rows[row] = rowTransform;
            HorizontalLayoutGroup group = rowObject.GetComponent<HorizontalLayoutGroup>();
            group.spacing = RowGap;
            group.childControlWidth = true;
            group.childControlHeight = true;
            group.childForceExpandWidth = true;
            group.childForceExpandHeight = true;

            for (int columnIndex = 0; columnIndex < 2; columnIndex++)
            {
                int index = row * 2 + columnIndex;
                RectTransform button = (RectTransform)buttons[index].transform;
                button.SetParent(rowTransform, false);
                LayoutElement element = buttons[index].gameObject.AddComponent<LayoutElement>();
                element.flexibleWidth = 1f;
                RectTransform label = answers[index].rectTransform;
                label.anchorMin = new Vector2(0f, 1f);
                label.anchorMax = Vector2.one;
                label.pivot = new Vector2(0.5f, 1f);
                label.anchoredPosition = new Vector2(0f, -4f);
                label.sizeDelta = new Vector2(-20f, 0f);
                SetTextSettings(answers[index], 24f);
                answers[index].alignment = TextAlignmentOptions.Center;
                buttons[index].gameObject.AddComponent<RectMask2D>();
                ScrollRect answerScroll = buttons[index].gameObject.AddComponent<ScrollRect>();
                answerScroll.viewport = button;
                answerScroll.content = label;
                answerScroll.horizontal = false;
                answerScroll.movementType = ScrollRect.MovementType.Clamped;
                answerScroll.scrollSensitivity = 24f;
                answerScrolls[index] = answerScroll;
            }
        }

        RectTransform close = (RectTransform)closeButton.transform;
        close.anchorMin = close.anchorMax = close.pivot = Vector2.one;
        close.anchoredPosition = new Vector2(-117f, -63f);
        close.SetAsLastSibling();
        ready = true;
    }

    private static void SetTextSettings(TMP_Text label, float size)
    {
        label.enableAutoSizing = false;
        label.fontSize = size;
        label.textWrappingMode = TextWrappingModes.Normal;
        label.overflowMode = TextOverflowModes.Overflow;
        label.lineSpacing = 0f;
    }

    public void Refresh()
    {
        if (!ready || !isActiveAndEnabled) return;
        RectTransform parent = panel.parent as RectTransform;
        if (parent == null) return;
        lastParentSize = parent.rect.size;
        Vector2 scale = panel.localScale;
        float width = Mathf.Min(BaseWidth, (lastParentSize.x - 32f) / Mathf.Max(scale.x, 0.01f));
        float availableHeight = Mathf.Max(200f, (lastParentSize.y - 32f) / Mathf.Max(scale.y, 0.01f));
        width = Mathf.Max(320f, width);
        panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
        float textWidth = Mathf.Max(100f, width - 2f * SideInset);
        float rowWidth = Mathf.Max(150f, width - 300f);
        float answerWidth = Mathf.Max(50f, (rowWidth - RowGap) * 0.5f - 20f);
        float questionHeight = Mathf.Max(question.GetPreferredValues(question.text, textWidth, 10000f).y,
            question.text.Split('\n').Length * question.fontSize * 1.15f) + 8f;
        float answerHeight = 64f;
        for (int i = 0; i < 4; i++)
            answerHeight = Mathf.Max(answerHeight,
                answers[i].GetPreferredValues(answers[i].text, answerWidth, 10000f).y + 16f);
        float desiredHeight = Mathf.Max(BaseHeight,
            (questionHeight + 12f) / (QuestionTop - QuestionBottom),
            answerHeight / ButtonHeightRatio);
        float height = Mathf.Min(desiredHeight, availableHeight);
        panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);

        feedback.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, textWidth);
        feedback.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,
            Mathf.Max(28f, feedback.GetPreferredValues(feedback.text, textWidth, 10000f).y + 4f));
        LayoutElement questionElement = question.GetComponent<LayoutElement>();
        questionElement.preferredHeight = questionHeight;
        questionContent.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, questionHeight);
        LayoutRebuilder.ForceRebuildLayoutImmediate(questionContent);
        questionScroll.verticalNormalizedPosition = 1f;

        float buttonHeight = height * ButtonHeightRatio;
        for (int row = 0; row < 2; row++)
        {
            rows[row].SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, rowWidth);
            rows[row].SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, buttonHeight);
            LayoutRebuilder.ForceRebuildLayoutImmediate(rows[row]);
        }
        for (int i = 0; i < 4; i++)
        {
            RectTransform label = answers[i].rectTransform;
            float labelHeight = Mathf.Max(buttonHeight - 8f,
                answers[i].GetPreferredValues(answers[i].text, answerWidth, 10000f).y + 8f);
            label.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, labelHeight);
            answerScrolls[i].verticalNormalizedPosition = 1f;
        }
    }

    private void OnRectTransformDimensionsChange()
    {
        if (!ready || !isActiveAndEnabled) return;
        RectTransform parent = panel.parent as RectTransform;
        if (parent != null && parent.rect.size != lastParentSize) Refresh();
    }
}
