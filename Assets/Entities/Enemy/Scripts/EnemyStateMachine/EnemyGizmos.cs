using UnityEngine;
using System;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class EnemyGizmos : MonoBehaviour
{
    [Serializable]
    struct EnemyEntry
    {
        public EnemyAIData data;
        public Transform root;
    }
    [SerializeField] List<EnemyEntry> enemies;
    [SerializeField] float radius;
    [SerializeField] bool DrawGizmos = true;
    Vector3[][] SpherePos;
    private void Start()
    {
        AssignValues();

        SpherePos = new Vector3[enemies.Count][];
        for (int i = 0; i < enemies.Count; i++)
        {
            EnemyAIData data = enemies[i].data;
            Transform root = enemies[i].root;
            if (data == null || root == null || data.PatrolPositions == null) continue;
            SpherePos[i] = new Vector3[data.PatrolPositions.Length];
            for (int j = 0; j < data.PatrolPositions.Length; j++)
            {
                SpherePos[i][j] = root.TransformPoint(data.PatrolPositions[j].Position);
            }
        }
    }
    public void AssignValues()
    {
        enemies.Clear();
        foreach (Transform ai in GetComponentsInChildren<Transform>())
        {
            EnemyEntry entry = new EnemyEntry();
            entry.root = ai;
            if (ai.gameObject.TryGetComponent<EnemyStateMachine>(out EnemyStateMachine fsm))
            {
                entry.data = fsm.context.enemyAIData;
                enemies.Add(entry);
            }
            else if (ai.gameObject.TryGetComponent<SniperStateMachine>(out SniperStateMachine sfsm))
            {
                entry.data = sfsm.context.GetData;
                enemies.Add(entry);
            }
        }
    }
    private void OnDrawGizmos()
    {
        if (!DrawGizmos)
            return;
        if (enemies == null) return;
        for (int i = 0; i < enemies.Count; i++)
        {
            EnemyAIData data = enemies[i].data;
            Transform root = enemies[i].root;
            if (data == null || root == null || data.PatrolPositions == null) continue;
            for (int j = 0; j < data.PatrolPositions.Length; j++)
            {
                Vector3 worldPos = root.TransformPoint(data.PatrolPositions[j].Position);
                Vector3 pos = SpherePos == null ? worldPos : SpherePos[i][j];
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(pos, radius);
                int next = (j + 1) % data.PatrolPositions.Length;
                Vector3 nextWorldPos = root.TransformPoint(data.PatrolPositions[next].Position);
                Vector3 nextPos = SpherePos == null ? nextWorldPos : SpherePos[i][next];
                Gizmos.DrawLine(pos, nextPos);
            }
        }
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(EnemyGizmos))]
public class EnemyGizmosEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        EnemyGizmos gizmos = (EnemyGizmos)target;
        if (GUILayout.Button("Assign Values"))
        {
            gizmos.AssignValues();
            EditorUtility.SetDirty(gizmos);
        }
    }
}
#endif