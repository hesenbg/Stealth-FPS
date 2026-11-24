using System.Collections.Generic;
using UnityEngine;
public enum ObservableType { Hostile, Clue }

public class ObservableObject : MonoBehaviour
{
    public Transform Transform { get; private set; }
    public ObservableType Type { get; private set; }
    public int Priority { get;private set; }
    public float Observability;
    public bool HasSeen { get; private set; }

    [SerializeField] ObservableType type;

    [SerializeField] int priority;

    [SerializeField] float BaseObservability;

    [SerializeField] Dictionary<string, float> modifiers = new Dictionary<string, float>();

    private void Start()
    {
        UpdateParams();
    }

    private void Update()
    {
        Observability = GetObservability();
    }


    public float GetObservability()
    {

        if (modifiers.Count == 0 ) return BaseObservability;

        int minLowObsCount = 0;

        float TotalMultipiler = 1f;
        foreach(var modifier in modifiers)
        {
            if(modifier.Value <1f)
                minLowObsCount++;

            if (minLowObsCount >= 2)
                return 0f;
            TotalMultipiler *=  modifier.Value;
        }
        return TotalMultipiler*BaseObservability;
    }

    public void AddModifier(string key, float value) => modifiers[key] = value;

    public void RemoveModifier(string key) => modifiers.Remove(key);

    public void SetObservability(float value)
    {
        Observability = value;
    }

    private void OnValidate()
    {
        UpdateParams();
    }

    public void SetHasSeen()
    {
        HasSeen = true;
    }

    void UpdateParams()
    {
        Transform = transform;
        Type = type;
        Priority = priority;
    }
}