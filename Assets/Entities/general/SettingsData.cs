using UnityEngine;
[CreateAssetMenu(menuName = "Settings")]
public class SettingsData : ScriptableObject
{
    [SerializeField] private float senitivity;
    [SerializeField] private bool isVsyncEnabled;
    [Header("Sounds")]
    [SerializeField] private float aiSound;
    [SerializeField] private float playerSounds;
    private float envirementSounds;
    [Header("General")]
    public bool IsGamePaused = false;

    public SettingsData data;

    public float Senitivity;

    public bool IsVsyncEnabled;

    public float AIsound;

    public float PlayerSounds;

    public float EnvirementSounds;

    public void OnReset()
    {
        IsGamePaused = false;
    }
}