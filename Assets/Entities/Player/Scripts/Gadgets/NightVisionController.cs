using UnityEngine;
using UnityEngine.Rendering;
public class NightVisionController : MonoBehaviour
{
    [SerializeField] private Color defaultLightColour;
    [SerializeField] private Color boostedLightColour;
    private bool isNightVisionEnabled;
    [SerializeField] Volume volume;
    public float ChargeAmount = 100;
    [SerializeField] float MaxCharge = 100;
    [SerializeField] float RechargeValue = 8;
    [SerializeField] float DisChargeValue = 16;
    private void Start()
    {
        RenderSettings.ambientLight = defaultLightColour;
        volume.weight = 0;
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.N))
        {
            ToggleNightVision();
        }
        if (isNightVisionEnabled)
        {
            ChargeAmount -= DisChargeValue * Time.deltaTime;
            if (ChargeAmount <= 0)
            {
                ChargeAmount = 0;
                isNightVisionEnabled = false;
                RenderSettings.ambientLight = defaultLightColour;
                volume.weight = 0;
            }
        }
        else
        {
            ChargeAmount = Mathf.Min(ChargeAmount + RechargeValue * Time.deltaTime, MaxCharge);
        }
    }
    private void ToggleNightVision()
    {
        if (!isNightVisionEnabled && ChargeAmount <= 0) return;
        isNightVisionEnabled = !isNightVisionEnabled;
        if (isNightVisionEnabled)
        {
            RenderSettings.ambientLight = boostedLightColour;
            volume.weight = 1;
        }
        else
        {
            RenderSettings.ambientLight = defaultLightColour;
            volume.weight = 0;
        }
    }
}