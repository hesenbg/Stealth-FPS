using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
public enum EnemyType { Guard, Protector, Sniper }

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager instance;
    public EnemyEvents[] enemies {  get; private set; }

    [SerializeField] public List<Vector3> CoverPositions;
    [SerializeField] LayerMask CoverLayers;

    public GameObject[] CoverObjects;

    [SerializeField] public GameObject coverParent;

    [SerializeField] float CoverDistance;

    public Vector3 LKP {  get;  set; }

    public bool IsPlayerInSight = false;

    public int numberofcovers;
    public float range;

    [SerializeField] float CloseDistance;

    private void Awake()
    {
        CheckEnemies();
        instance = this;
    }

    private void Start()
    {

        CoverObjects = new GameObject[coverParent.transform.childCount];
        for (int i = 0; i < coverParent.transform.childCount; i++)
            CoverObjects[i] = coverParent.transform.GetChild(i).gameObject;
    }

    void CheckEnemies()
    {
        enemies = GetComponentsInChildren<EnemyEvents>();
    }

    public bool FindPeekSpot(Vector3 ThreatPos, Vector3 OriginPos, float Range, out PeekData peekData)
    {
        Vector3 PeekPos = Vector3.zero;
        Vector3 PeekDirection = Vector3.zero;

        peekData = new PeekData();

        bool Avalibe = false;

        GameObject Cover = null;
        float ClosestDistance = float.MaxValue;

        for (int i = 0; i < CoverObjects.Length; i++)
        {
            float dist = Vector3.Distance(CoverObjects[i].transform.position, OriginPos);
            if (dist < ClosestDistance)
            {
                Cover = CoverObjects[i];
                ClosestDistance = dist;
            }
        }

        if (Cover == null || ClosestDistance > Range) return Avalibe;

        Collider CoverCollider = Cover.GetComponent<Collider>();
        if (CoverCollider == null) return Avalibe;

        Vector3 DirectionToThreat = (ThreatPos - OriginPos).normalized;
        Vector3 DirectionToCover  = (CoverCollider.transform.position - OriginPos).normalized;
        float Dot = Vector3.Dot(DirectionToThreat, DirectionToCover);

        if (!(Dot > 0.5f)) return Avalibe;

        Vector3 BackwardsFromPlayer = (Cover.transform.position - ThreatPos).normalized;
        Vector3[] localAxes = {
            Cover.transform.forward,
            -Cover.transform.forward,
            Cover.transform.right,
            -Cover.transform.right
        };

        Vector3 snapped = localAxes[0];
        float bestDot = float.MinValue;
        for (int i = 0; i < localAxes.Length; i++)
        {
            float dot = Vector3.Dot(BackwardsFromPlayer, localAxes[i]);
            if (dot > bestDot)
            {
                bestDot = dot;
                snapped = localAxes[i];
            }
        }
        BackwardsFromPlayer = snapped;

        Vector3 CoverCenter = CoverCollider.bounds.center;

        Vector3 CoverToOrigin = (OriginPos - CoverCenter);

        float sideDot = Vector3.Dot(CoverToOrigin, Cover.transform.right);

        Vector3 PeekSide = sideDot > 0 ? Cover.transform.right : -Cover.transform.right;

        Vector3 extents = CoverCollider.bounds.extents;

        Vector3 absPeekSide = new Vector3(Mathf.Abs(PeekSide.x), Mathf.Abs(PeekSide.y), Mathf.Abs(PeekSide.z));

        float PeekPosOffsetFromCenter = Vector3.Dot(extents, absPeekSide) * 0.8f;

        Vector3 PeekPositionSearchPosition = CoverCenter + BackwardsFromPlayer * 2 + PeekSide * PeekPosOffsetFromCenter - BackwardsFromPlayer / 2;

        if (!NavMesh.SamplePosition(PeekPositionSearchPosition, out NavMeshHit hit, 1f, NavMesh.AllAreas)) return Avalibe;
        if (!NavMesh.FindClosestEdge(hit.position, out hit, NavMesh.AllAreas)) return Avalibe;

        PeekPos = hit.position + BackwardsFromPlayer * 0.5f;

        Vector3 forward = (ThreatPos - PeekPos).normalized;

        Vector3 right = Vector3.Cross(Vector3.up, forward);

        PeekDirection = (Vector3.Dot(PeekSide, right) > 0 ? right : -right) * 0.85f;

        Avalibe = true;

        peekData = new PeekData(PeekPos, PeekDirection);

        return Avalibe;
    }

    public List<Vector3> GenerateCoverPos(int NumberOfPositions, float Range, Vector3 Origin)
    {
        List<Vector3> coverposs = new List<Vector3>();
        foreach (GameObject cover in CoverObjects)
        {
            NavMeshHit hit;
            if (coverposs.Count >= NumberOfPositions) break;
            if (Vector3.Distance(cover.transform.position, Origin) > Range) continue;

            Vector3 DirectionToPos = (cover.transform.position - Origin).normalized;
            Vector3 CoverSize = GetMeshSize(cover);
            Vector3 CoverSurface = new Vector3(CoverSize.x * DirectionToPos.x, 0, CoverSize.z * DirectionToPos.z);

            if (!NavMesh.SamplePosition(cover.transform.position + CoverSurface.normalized, out hit, 1.5f, NavMesh.AllAreas)) continue;
            if (!NavMesh.FindClosestEdge(hit.position, out hit, NavMesh.AllAreas)) continue;

            coverposs.Add(hit.position);
        }
        return coverposs;
    }

    Vector3 GetMeshSize(GameObject meshObject)
    {
        Renderer renderer = meshObject.GetComponent<Renderer>();
        return renderer.bounds.size;
    }

    private EnemyEvents CheckEnemyCloseDirect(Vector3 pos, float Range)
    {
        CheckEnemies();
        EnemyEvents closest = null;
        float closestDist = float.MaxValue;
        foreach (EnemyEvents e in enemies)
        {
            if (e.Getdata() == null ) continue;
            EnemyType type = e.Type;

            float dist = type == EnemyType.Sniper
                ? Vector3.Distance(e.transform.position, pos)
                : GetNavMeshDistance(e.transform.position, pos);

            if (e.Getdata().CurrentAwarenessState.AudioDetetctionRange == 0) continue;
            if (dist < e.Getdata().CurrentAwarenessState.AudioDetetctionRange + Range && dist < closestDist)
            {
                closest = e;
                closestDist = dist;
            }
        }
        return closest;
    }


    private EnemyEvents CheckEnemyCloseAngle(Vector3 pos, Vector3 dir)
    {
        CheckEnemies();
        EnemyEvents closest = null;
        float smallestDist = float.MaxValue;

        foreach (EnemyEvents e in enemies)
        {
            if (e.Getdata() == null) continue;

            if (e.Getdata().CurrentAwarenessState.AudioDetetctionRange == 0) continue;

            Vector3 toEnemy = e.transform.position - pos;
            float perpDist = Vector3.Cross(dir, toEnemy).magnitude;

            if (perpDist < smallestDist && perpDist < e.Getdata().CurrentAwarenessState.AudioDetetctionRange)
            {
                smallestDist = perpDist;
                closest = e;
            }
        }
        return closest;
    }


    public void AlertClosestOnSuspiciousEvent(Vector3 pos, HearableObject hearable)
    {
        EnemyEvents closest = CheckEnemyCloseDirect(pos, hearable.Range);
        if (closest == null) return;
        closest.FireSusEvent(new EventData(pos, GetDirection(pos)));
    }

    public void AlertClosestOnGunFire(Vector3 pos, Vector3 dir)
    {
        EnemyEvents closest = CheckEnemyCloseAngle(pos, dir);
        if (closest == null) return;
        closest.FireSusEvent(new EventData(pos,GetDirection(pos)));
    }

    public bool FindFlankPos(Vector3 Origin, Vector3 ThreatPos, float Range, out Vector3 FlankPos, float BehindDistance)
    {
        FlankPos = Vector3.zero;
        NavMeshHit hit;
        Vector3 BackWards = (ThreatPos - Origin).normalized * BehindDistance;
        Vector3 Left = -Vector3.Cross(BackWards, Vector3.up) * BehindDistance;
        Vector3 Right = -Left;

        if (NavMesh.SamplePosition(ThreatPos + BackWards, out hit, BehindDistance, NavMesh.AllAreas))
            if (Vector3.Distance(hit.position, ThreatPos) >= Range && IsPathViable(hit.position, ThreatPos))
            { FlankPos = hit.position; return true; }

        if (NavMesh.SamplePosition(ThreatPos + Left, out hit, BehindDistance, NavMesh.AllAreas))
            if (Vector3.Distance(hit.position, ThreatPos) >= Range && IsPathViable(hit.position, ThreatPos))
            { FlankPos = hit.position; return true; }

        if (NavMesh.SamplePosition(ThreatPos + Right, out hit, BehindDistance, NavMesh.AllAreas))
            if (Vector3.Distance(hit.position, ThreatPos) >= Range && IsPathViable(hit.position, ThreatPos))
            { FlankPos = hit.position; return true; }

        return false;
    }

    private bool IsPathViable(Vector3 from, Vector3 to)
    {
        NavMeshPath path = new NavMeshPath();
        NavMesh.CalculatePath(from, to, NavMesh.AllAreas, path);
        return path.status == NavMeshPathStatus.PathComplete;
    }
    private static float GetNavMeshDistance(Vector3 from, Vector3 to)
    {
        NavMeshPath path = new NavMeshPath();
        if (!NavMesh.CalculatePath(from, to, NavMesh.AllAreas, path))
            return float.MaxValue;
        if (path.status == NavMeshPathStatus.PathInvalid)
            return float.MaxValue;

        float distance = 0f;
        Vector3[] corners = path.corners;
        for (int i = 1; i < corners.Length; i++)
            distance += Vector3.Distance(corners[i - 1], corners[i]);
        return distance;
    }


    public void CallAlliesOnClue(Vector3 pos, int NumberOfAllies, EnemyEvents Sender, EventData sourceData = null)
    {
        CheckEnemies();

        List<(EnemyEvents e, float dist)> sorted = new();

        foreach (EnemyEvents e in enemies)
        {
            if (e == Sender || e.Type == EnemyType.Protector) continue;

            float dist = e.Type == EnemyType.Sniper
                ? Vector3.Distance(e.transform.position, pos)
                : GetNavMeshDistance(e.transform.position, pos);

            sorted.Add((e, dist));
        }

        EventData data = sourceData ?? new EventData(pos, GetDirection(pos));

        sorted.Sort((a, b) => a.dist.CompareTo(b.dist));

        for (int i = 0; i < Mathf.Min(NumberOfAllies, sorted.Count); i++)
            sorted[i].e.FireSearchState(data);

        Sender.FireSearchState(data);
    }

    public void CallAlliesOnAlarm(EnemyEvents Caller)
    {
        CheckEnemies();
        foreach (EnemyEvents e in enemies)
        {
            if (e == Caller) continue;
            e.FireAlarm(new EventData(LKP, GetDirection(LKP)));
        }
    }

    public Vector3 GetPosAroundPlayerForDirect()
    {
        float length = 5f;
        NavMeshHit hit;
        int maxAttempts = 10;

        for (int i = 0; i < maxAttempts; i++)
        {
            Vector3 randPos = LKP + new Vector3(
                Random.Range(-length, length),
                0f,
                Random.Range(-length, length)
            );
            if (NavMesh.SamplePosition(randPos, out hit, 1f, NavMesh.AllAreas))
            {
                if(Physics.Raycast(hit.position,(LKP - hit.position).normalized,out RaycastHit rayhit ,Vector3.Distance(hit.position, LKP)))
                {
                    if(Vector3.Distance(rayhit.point,LKP)<0.5f)
                        return hit.position;
                }
            }
        }
        return LKP;
    }


    public EnemyAlarmState.AlarmedEnemy DefineAlarmedEnemy(Vector3 pos)
    {
        float dist = Vector3.Distance(LKP, pos);

        if (dist <= CloseDistance) return EnemyAlarmState.AlarmedEnemy.Direct;
        else  return EnemyAlarmState.AlarmedEnemy.Peek;
    }

    public Vector3 GetDirection(Vector3 pos)
    {
        return (pos - transform.position).normalized;
    }

}