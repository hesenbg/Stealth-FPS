using UnityEngine;
[CreateAssetMenu(menuName = "Settings")]
public class SettingsData : ScriptableObject
{
    public bool IsGamePaused = false;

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