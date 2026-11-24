using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameResult { Win, Lose , NotEnded }

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    private void Awake()
    {
        instance = this;
    }

    public SettingsData settings;

    public int NextSceneIndex;

    public Action<GameResult> OnGameEnds;

    public GameResult LastResult;

    public int NumberOfEnemies;

    public int NumberOfKills;

    public int NumberOfBodyShots;

    public int NumberOfHS;
    [Header("Map UI")]

    [SerializeField] int YaxisSign;

    [SerializeField] int XaxisSign;

    public GameObject ResultScreen;

    [SerializeField] float PlayerIconPosScale;

    public RectTransform PlayerIconTransform;

    [SerializeField] GameObject MapUI;

    [Header("Score parts")]
    public bool HasWon = false; 

    public float HSratio;  // 10 score

    public float KillRatio; // 70 score

    public float StealthScore;

    public bool HasEnemiesNotified = false; // 20 score


    private void Start()
    {
        ShootLogic.OnHS += OnHsHit; 

        ShootLogic.OnBodyShot += OnBodyHit;

        VisionCone.OnNotified += OnNotified;

        OnGameEnds += GameEnds;

        LastResult = GameResult.NotEnded;

        ResultScreen.SetActive(false);

        settings.OnReset();

        NumberOfEnemies = EnemyManager.instance.enemies.Length;

        lastPlayerPos = PlayerComponents.Instance.Player.transform.position;
    }

    public void GetNextScene()
    {
        SceneManager.LoadSceneAsync(NextSceneIndex);
    }

    private void GameEnds(GameResult result)
    {
        LastResult= result;

        CalculateHSRatio();

        KillRatio = NumberOfKills;

        StealthScore = HasEnemiesNotified ? 20 : 0;
    }

    private void CalculateHSRatio()
    {
        if(NumberOfBodyShots == 0)
        {
            HSratio = 0;
            return;
        }

        HSratio = NumberOfHS / (NumberOfHS + NumberOfBodyShots);

        HSratio *= 100;
    }

    private void LateUpdate()
    {
        if (LastResult == GameResult.NotEnded)
            return;
        Cursor.lockState = CursorLockMode.None;

        Cursor.visible = true;
    }

    private void Update()
    {
        UpdatePlayerIcon();

        if (HasWon || PlayerComponents.Instance.HealthManager.IsPlayerDead)
        {
            OnGameEnds?.Invoke(HasWon? GameResult.Win : GameResult.Lose);
            ResultScreen.SetActive(true);
        }

        NumberOfKills = NumberOfEnemies - EnemyManager.instance.enemies.Length;

        if(NumberOfEnemies == NumberOfKills)
        {
            HasWon = true;
        }
    }

    private Vector3 lastPlayerPos;

    bool IsActive = false;

    private void UpdatePlayerIcon()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            IsActive = !IsActive;
        }

        if (settings.IsGamePaused)
        {
            IsActive = false;
        }

        MapUI.SetActive(IsActive);

        Vector3 playerPos = PlayerComponents.Instance.Player.transform.position;
        Vector3 delta = playerPos - lastPlayerPos;
        PlayerIconTransform.anchoredPosition += new Vector2(XaxisSign* delta.x * PlayerIconPosScale, YaxisSign* delta.z * PlayerIconPosScale);
        lastPlayerPos = playerPos;
    }

    private void OnNotified()
    {
        HasEnemiesNotified = true;
    }

    private void OnBodyHit()
    {
        NumberOfBodyShots++;
    }

    private void OnHsHit()
    {
        NumberOfHS++;
    }
}