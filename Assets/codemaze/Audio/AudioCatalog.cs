using UnityEngine;

[CreateAssetMenu(menuName = "CodeMaze/Audio Catalog")]
public class AudioCatalog : ScriptableObject
{
    public AudioClip backgroundMusic;
    public AudioClip buttonClick;
    public AudioClip coin;
    public AudioClip walking;
    public AudioClip correctAnswer;
    public AudioClip wrongAnswer;
    public AudioClip levelComplete;
    public AudioClip gameOver;

    [Range(0f, 1f)] public float musicVolume = 0.25f;
    [Range(0f, 1f)] public float buttonVolume = 0.5f;
    [Range(0f, 1f)] public float coinVolume = 0.6f;
    [Range(0f, 1f)] public float walkingVolume = 0.2f;
    [Range(0f, 1f)] public float correctVolume = 0.7f;
    [Range(0f, 1f)] public float wrongVolume = 0.6f;
    [Range(0f, 1f)] public float levelVolume = 0.8f;
    [Range(0f, 1f)] public float gameOverVolume = 0.8f;
}
