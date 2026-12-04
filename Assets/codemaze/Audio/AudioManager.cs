using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    private AudioCatalog catalog;
    private AudioSource musicSource;
    private AudioSource effectsSource;
    private AudioSource walkingSource;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        if (Instance != null) return;
        new GameObject("CodeMaze Audio Manager").AddComponent<AudioManager>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        // The two startup hooks may run in either order; honor the saved mute state before playback.
        AudioListener.volume = AudioPreference.IsMuted ? 0f : 1f;
        catalog = Resources.Load<AudioCatalog>("CodeMazeAudio");
        if (catalog == null)
        {
            Debug.LogError("CodeMaze audio catalog is missing from Assets/Resources/CodeMazeAudio.asset.");
            return;
        }

        musicSource = gameObject.AddComponent<AudioSource>();
        effectsSource = gameObject.AddComponent<AudioSource>();
        walkingSource = gameObject.AddComponent<AudioSource>();
        musicSource.spatialBlend = effectsSource.spatialBlend = walkingSource.spatialBlend = 0f;
        musicSource.playOnAwake = effectsSource.playOnAwake = walkingSource.playOnAwake = false;
        effectsSource.ignoreListenerPause = true;
        musicSource.clip = catalog.backgroundMusic;
        musicSource.volume = catalog.musicVolume;
        musicSource.loop = true;
        walkingSource.clip = catalog.walking;
        walkingSource.volume = catalog.walkingVolume;
        walkingSource.loop = true;
        if (musicSource.clip != null) musicSource.Play();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Play(AudioClip clip, float volume)
    {
        if (effectsSource != null && clip != null) effectsSource.PlayOneShot(clip, volume);
    }

    public void PlayButton() => Play(catalog?.buttonClick, catalog != null ? catalog.buttonVolume : 0f);
    public void PlayCoin() => Play(catalog?.coin, catalog != null ? catalog.coinVolume : 0f);
    public void PlayCorrect() => Play(catalog?.correctAnswer, catalog != null ? catalog.correctVolume : 0f);
    public void PlayWrong() => Play(catalog?.wrongAnswer, catalog != null ? catalog.wrongVolume : 0f);
    public void PlayLevelComplete() => Play(catalog?.levelComplete, catalog != null ? catalog.levelVolume : 0f);
    public void PlayGameOver() => Play(catalog?.gameOver, catalog != null ? catalog.gameOverVolume : 0f);

    public void SetWalking(bool moving)
    {
        if (walkingSource == null || walkingSource.clip == null || walkingSource.isPlaying == moving) return;
        if (moving) walkingSource.Play();
        else walkingSource.Stop();
    }

    public void StopWalking() => SetWalking(false);
}
