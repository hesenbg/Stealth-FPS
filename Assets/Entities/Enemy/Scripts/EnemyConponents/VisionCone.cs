using System;
using UnityEngine;
public class VisionCone : MonoBehaviour
{
    #region Configuration
    [SerializeField] float ForwardMin;
    [SerializeField] float IndicatorAngleDiff;
    [SerializeField] LayerMask VisionMask;
    [SerializeField] LayerMask CheckMask; // maks used to check the target item
    [SerializeField] int ChecksPerSecond = 10;
    [SerializeField] bool HasPlayerSeen = false;
    #endregion

    #region Awareness Settings
    [Header("Awareness")]
    public float AlarmAwareness;
    public float SuspiciousAwareness;
    public float currentAwareness;
    #endregion

    #region Debug & Data
    [Header("Debug")]
    public float forwardCos;

    public EnemyAIData data;
    #endregion

    #region Events
    public event EventHandler<EventData> TargetFullySeen;
    public event EventHandler<EventData> TargetAnomalySeen;
    public event EventHandler<EventData> TargetSuspiciousSight;
    public event EventHandler<EventData> TargetoutSight;
    private event EventHandler<EventData> TargetEnterSight;

    public static Action OnNotified;
    static bool HasNotified = false;
    #endregion

    #region Private State
    private bool inSight;
    public bool inCone;
    private bool suspiciousFired;
    private bool alarmFired;
    private float timer;
    private Indicator SightIndicator;
    private ObservableObject MainTargetedObject;
    private ObservableObject previousTarget;
    private EventData lastSightData;
    private float smoothedAngle;
    private enum TargetType { Player, DeadBody }
    #endregion

    private void Awake()
    {
        TargetEnterSight += OnTargetEnterSight;
        TargetoutSight += OnTargetoutSight;
    }

    private void Start()
    {
        if (data == null)
        {
            EnemyStateMachine esm = GetComponentInParent<EnemyStateMachine>();
            if (esm != null)
                data = esm.context.enemyAIData;
            else
                data = GetComponentInParent<SniperStateMachine>()?.context.GetData;
        }
    }

    private void Update()
    {
        UpdateUI();
        if (!CheckUpdate()) return;
        UpdateLogic();
    }

    private void FixedUpdate()
    {
        UpdateAwareness();
    }

    bool CheckUpdate()
    {
        timer += Time.deltaTime;
        float interval = ChecksPerSecond > 0 ? 1f / ChecksPerSecond : float.MaxValue;
        if (timer < interval) return false;
        timer = 0f;
        return true;
    }

    Collider[] Targets;

    void UpdateLogic()
    {
        Targets = Physics.OverlapSphere(transform.position, data.CurrentAwarenessState.SightRange, VisionMask);

        ObservableObject highestPriority = null;

        foreach (Collider target in Targets)
        {
            if (!target.TryGetComponent<ObservableObject>(out ObservableObject observable)) continue;
            if (observable.HasSeen) continue;
            if (observable.GetObservability() == 0 && Vector3.Distance(transform.position, observable.transform.position) >= data.CurrentAwarenessState.ClearSightThreshold) continue;

            Vector3 direction = (target.transform.position - transform.position).normalized;
            forwardCos = MathFunc.ForwardSight(direction, transform.forward);
            inCone = forwardCos >= ForwardMin && forwardCos < data.CurrentAwarenessState.Angle;

            if (!inCone) continue;
            if (!CheckInSight(target.gameObject)) continue;

            if (highestPriority == null || observable.Priority < highestPriority.Priority)
                highestPriority = observable;
        }
        MainTargetedObject = highestPriority;

        inSight = MainTargetedObject != null;
    }

    bool CheckInSight(GameObject InSightObject)
    {
        Vector3 direction = (InSightObject.transform.position - transform.position).normalized;
        if (Physics.Raycast(transform.position, direction, out RaycastHit hit,
            data.CurrentAwarenessState.SightRange, CheckMask, QueryTriggerInteraction.Collide))
        {
            if (hit.collider.gameObject == InSightObject || hit.collider.transform.IsChildOf(InSightObject.transform))
                return true;
        }
        return false;
    }

    void UpdateAwareness()
    {
        if (inSight && MainTargetedObject == null)
            inSight = false;

        float prev = currentAwareness;

        if (inSight)
        {
            if (currentAwareness < AlarmAwareness)
            {
                float observability = Vector3.Distance(transform.position, MainTargetedObject.transform.position) < data.CurrentAwarenessState.ClearSightThreshold
                    ? 1f
                    : MainTargetedObject.GetObservability();
                currentAwareness += data.CurrentAwarenessState.AwarenessSpeed * observability * Time.deltaTime;
            }
        }
        else
        {
            if (currentAwareness > 0f)
                currentAwareness -= data.CurrentAwarenessState.AwarenessSpeed * Time.deltaTime;
        }

        currentAwareness = Mathf.Clamp(currentAwareness, 0f, AlarmAwareness);

        if (inSight)
        {
            Vector3 targetPos = MainTargetedObject.transform.position;
            Vector3 direction = (targetPos - transform.position).normalized;
            EventData sightData = new EventData(targetPos, direction, MainTargetedObject);
            lastSightData = sightData;

            if (prev == 0f)
                TargetEnterSight?.Invoke(this, sightData);

            if (!suspiciousFired && currentAwareness >= SuspiciousAwareness)
            {
                suspiciousFired = true;
                TargetSuspiciousSight?.Invoke(this, sightData);
            }

            if (currentAwareness >= AlarmAwareness)
            {
                if (MainTargetedObject.Type == ObservableType.Hostile)// && !HasPlayerSeen
                {
                    EnemyManager.instance.LKP = targetPos;

                    TargetFullySeen?.Invoke(this, sightData);

                    HasPlayerSeen = true;
                    if (!HasNotified)
                    {
                        OnNotified?.Invoke();
                        HasNotified = true;
                    }
                }
                else if (MainTargetedObject.Type == ObservableType.Clue && !alarmFired)
                {
                    alarmFired = true;
                    MainTargetedObject.SetHasSeen();
                    TargetAnomalySeen?.Invoke(this, sightData);
                    MainTargetedObject = null;
                    inSight = false;
                }
            }
        }

        if (!inSight)
        {
            if (suspiciousFired && currentAwareness < SuspiciousAwareness)
                suspiciousFired = false;

            if (alarmFired && currentAwareness < AlarmAwareness)
                alarmFired = false;

            if (prev > 0f && currentAwareness <= 0f)
            {
                TargetoutSight?.Invoke(this, lastSightData ?? new EventData());
                lastSightData = null;
            }
        }

        if (MainTargetedObject != previousTarget)
        {
            bool wasHostile = previousTarget?.Type == ObservableType.Hostile;
            bool isHostile = MainTargetedObject?.Type == ObservableType.Hostile;

            if (wasHostile && !isHostile)
            {
                if (SightIndicator != null) { Destroy(SightIndicator.parent); SightIndicator = null; }
            }
            else if (!wasHostile && isHostile)
            {
                if (SightIndicator != null) Destroy(SightIndicator.parent);
                SightIndicator = PlayerComponents.Instance.PlayerUI.CreateIndicator();
            }

            previousTarget = MainTargetedObject;
        }
    }

    void UpdateUI()
    {
        if (SightIndicator == null) return;

        Vector3 dir = (transform.position - PlayerComponents.Instance.Player.transform.position).normalized;
        float targetAngle = Vector3.SignedAngle(dir, PlayerComponents.Instance.Player.transform.forward, Vector3.up) - IndicatorAngleDiff;

        smoothedAngle = Mathf.LerpAngle(smoothedAngle, targetAngle, Time.deltaTime * 20f);

        SightIndicator.UpdateIndicator(currentAwareness, AlarmAwareness, smoothedAngle);
    }

    private void OnTargetEnterSight(object sender, EventData e)
    {
        if (e?.TargetType != ObservableType.Hostile) return;
        if (SightIndicator != null) Destroy(SightIndicator.parent);
        SightIndicator = PlayerComponents.Instance.PlayerUI.CreateIndicator();
    }

    private void OnTargetoutSight(object sender, EventData e)
    {
        HasPlayerSeen = false;

        if (SightIndicator == null) return;
        Destroy(SightIndicator.parent);
        SightIndicator = null;
    }

    private void OnDestroy()
    {
        TargetEnterSight -= OnTargetEnterSight;
        TargetoutSight -= OnTargetoutSight;
        if (SightIndicator != null) Destroy(SightIndicator.parent);
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (!Application.isPlaying)
            return;
        float halfCone = data.CurrentAwarenessState.Angle;
        Gizmos.color = inSight ? Color.green : Color.red;

        Vector3 leftDir = Quaternion.AngleAxis(-halfCone, transform.up) * transform.forward;
        Vector3 rightDir = Quaternion.AngleAxis(halfCone, transform.up) * transform.forward;
        Gizmos.DrawLine(transform.position, transform.position + leftDir * data.CurrentAwarenessState.SightRange);
        Gizmos.DrawLine(transform.position, transform.position + rightDir * data.CurrentAwarenessState.SightRange);

        int steps = 8;
        Vector3 prev = Vector3.zero;
        for (int i = 0; i <= steps; i++)
        {
            float a = Mathf.Lerp(-halfCone, halfCone, (float)i / steps);
            Vector3 p = transform.position + (Quaternion.AngleAxis(a, transform.up) * transform.forward) * data.CurrentAwarenessState.SightRange;
            if (i > 0) Gizmos.DrawLine(prev, p);
            prev = p;
        }
    }
#endif
}