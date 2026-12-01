using UnityEngine;

public static class AudioPreference
{
    private const string MutedKey = "CodeMaze.AudioMuted";
    public static bool IsMuted => PlayerPrefs.GetInt(MutedKey, 0) == 1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ApplyOnStartup() => AudioListener.volume = IsMuted ? 0f : 1f;

    public static void SetMuted(bool muted)
    {
        PlayerPrefs.SetInt(MutedKey, muted ? 1 : 0);
        PlayerPrefs.Save();
        AudioListener.volume = muted ? 0f : 1f;
    }
}
