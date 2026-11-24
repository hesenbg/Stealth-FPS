using TMPro;
using UnityEngine;

public class EndScreen : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI Total;

    [SerializeField] TextMeshProUGUI StealthScore;

    [SerializeField] TextMeshProUGUI HsRatio;

    [SerializeField] TextMeshProUGUI KillCount;

    [SerializeField] TextMeshProUGUI ConclusionText;

    [SerializeField] TextMeshProUGUI NextGame;

    private void Awake()
    {

    }

    private void OnEnable()
    {
        ConclusionText.text = GameManager.instance.LastResult.ToString().ToUpper();

        NextGame.text = GameManager.instance.LastResult == GameResult.Win ? "Next" : "Replay";

        KillCount.text = GameManager.instance.KillRatio.ToString();

        HsRatio.text = GameManager.instance.HSratio.ToString();

        StealthScore.text = GameManager.instance.StealthScore.ToString();

        Total.text = (GameManager.instance.StealthScore + GameManager.instance.HSratio + GameManager.instance.KillRatio).ToString();
    }
}
