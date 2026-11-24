using UnityEngine;

public class EnvironmentSFX : MonoBehaviour
{
    public static EnvironmentSFX Instance;

    private void Awake()
    {
        Instance = this;
    }

    [SerializeField] AudioClip FlashBang;

    [SerializeField] AudioClip Smoke;

    [SerializeField] AudioClip GlassBreak;

    [SerializeField] AudioClip StoneDrop;

    [SerializeField] float FlashBangVolume;
    [SerializeField] float SmokeVolume;
    [SerializeField] float GlassBreakVolume;
    [SerializeField] float StoneDropVolume;

    float baseFlashBangVolume, baseSmokeVolume, baseGlassBreakVolume, baseStoneDropVolume;

    private void Start()
    {
        baseFlashBangVolume = FlashBangVolume;
        baseSmokeVolume = SmokeVolume;
        baseGlassBreakVolume = GlassBreakVolume;
        baseStoneDropVolume = StoneDropVolume;

        ApplySettings();
    }

    private void FixedUpdate()
    {
        ApplySettings();
    }

    private void ApplySettings()
    {
        FlashBangVolume = baseFlashBangVolume * GameManager.instance.settings.EnvirementSounds;
        SmokeVolume = baseSmokeVolume * GameManager.instance.settings.EnvirementSounds;
        GlassBreakVolume = baseGlassBreakVolume * GameManager.instance.settings.EnvirementSounds;
        StoneDropVolume = baseStoneDropVolume * GameManager.instance.settings.EnvirementSounds;
    }

    public void PlayFlashNadeSFX(Vector3 pos)
    {
        AudioSource.PlayClipAtPoint(FlashBang, pos, FlashBangVolume);
    }

    public void PlaySmokeNade(Vector3 pos)
    {
        AudioSource.PlayClipAtPoint(Smoke, pos, SmokeVolume);
    }

    public void PlayRockDrop(Vector3 pos)
    {
        AudioSource.PlayClipAtPoint(StoneDrop, pos, StoneDropVolume);
    }

    public void PlayGlassBreak(Vector3 pos)
    {
        AudioSource.PlayClipAtPoint(GlassBreak, pos, GlassBreakVolume);
    }
}
