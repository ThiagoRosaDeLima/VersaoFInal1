using UnityEngine;

public static class GameSettings
{
    public const float MinSensitivity = 0.2f;
    public const float MaxSensitivity = 2.5f;

    const string VolumeKey = "opcoes_volume";
    const string SfxKey = "opcoes_efeitos";
    const string SensitivityKey = "opcoes_sensibilidade";

    public static float Volume { get; private set; } = 1f;        // volume geral (0 a 1)
    public static float SfxVolume { get; private set; } = 1f;     // efeitos sonoros (0 a 1)
    public static float Sensitivity { get; private set; } = 1f;   // multiplicador da sensibilidade da câmera

    // Carrega os valores salvos assim que o jogo abre, em qualquer cena
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        Volume = PlayerPrefs.GetFloat(VolumeKey, 1f);
        SfxVolume = PlayerPrefs.GetFloat(SfxKey, 1f);
        Sensitivity = Mathf.Clamp(PlayerPrefs.GetFloat(SensitivityKey, 1f), MinSensitivity, MaxSensitivity);
        AudioListener.volume = Volume;
    }

    public static void SetVolume(float value)
    {
        Volume = Mathf.Clamp01(value);
        AudioListener.volume = Volume;
        PlayerPrefs.SetFloat(VolumeKey, Volume);
    }

    public static void SetSfxVolume(float value)
    {
        SfxVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(SfxKey, SfxVolume);
    }

    public static void SetSensitivity(float value)
    {
        Sensitivity = Mathf.Clamp(value, MinSensitivity, MaxSensitivity);
        PlayerPrefs.SetFloat(SensitivityKey, Sensitivity);
    }

    public static void Save()
    {
        PlayerPrefs.Save();
    }
}