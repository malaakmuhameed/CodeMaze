using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HomeMenuController : MonoBehaviour
{
    [SerializeField] private GameObject mainButtons;
    [SerializeField] private GameObject howToPlayPanel;
    [SerializeField] private GameObject creditsPanel;
    [SerializeField] private Button playButton;
    [SerializeField] private Button howToPlayButton;
    [SerializeField] private Button creditsButton;
    [SerializeField] private Button howToPlayBackButton;
    [SerializeField] private Button creditsBackButton;
    [SerializeField] private Button soundButton;
    [SerializeField] private Image soundIcon;
    [SerializeField] private Sprite soundOnSprite;
    [SerializeField] private Sprite soundOffSprite;
    [SerializeField] private TMP_Text soundLabel;

    private bool startingGame;

    private void Awake()
    {
        mainButtons.SetActive(true);
        howToPlayPanel.SetActive(false);
        creditsPanel.SetActive(false);
        playButton.onClick.AddListener(Play);
        howToPlayButton.onClick.AddListener(ShowHowToPlay);
        creditsButton.onClick.AddListener(ShowCredits);
        howToPlayBackButton.onClick.AddListener(Back);
        creditsBackButton.onClick.AddListener(Back);
        soundButton.onClick.AddListener(ToggleSound);
        RefreshSound();
    }

    private void Update()
    {
        if (UnityEngine.InputSystem.Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            Back();
    }

    public void Play()
    {
        if (startingGame) return;
        AudioManager.Instance?.PlayButton();
        startingGame = true;
        ScoreManager.Instance?.StartNewGame();
        SceneManager.LoadScene("Level1");
    }

    public void ShowHowToPlay()
    {
        AudioManager.Instance?.PlayButton();
        mainButtons.SetActive(false);
        creditsPanel.SetActive(false);
        howToPlayPanel.SetActive(true);
        howToPlayBackButton.Select();
    }

    public void ShowCredits()
    {
        AudioManager.Instance?.PlayButton();
        mainButtons.SetActive(false);
        howToPlayPanel.SetActive(false);
        creditsPanel.SetActive(true);
        creditsBackButton.Select();
    }

    public void Back()
    {
        if (!howToPlayPanel.activeSelf && !creditsPanel.activeSelf) return;
        AudioManager.Instance?.PlayButton();
        howToPlayPanel.SetActive(false);
        creditsPanel.SetActive(false);
        mainButtons.SetActive(true);
        playButton.Select();
    }

    public void ToggleSound()
    {
        if (AudioPreference.IsMuted)
        {
            AudioPreference.SetMuted(false);
            AudioManager.Instance?.PlayButton();
        }
        else
        {
            AudioManager.Instance?.PlayButton();
            AudioPreference.SetMuted(true);
        }
        RefreshSound();
    }

    private void RefreshSound()
    {
        soundIcon.sprite = AudioPreference.IsMuted ? soundOffSprite : soundOnSprite;
        soundLabel.text = AudioPreference.IsMuted ? "SOUND OFF" : "SOUND ON";
    }
}
