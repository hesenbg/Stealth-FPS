using UnityEngine;

public class Bush : MonoBehaviour
{
    [SerializeField] float bushObs;

    [SerializeField] string Key;

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.TryGetComponent<ObservableObject>(out ObservableObject obs))
        {
            obs.AddModifier(Key, bushObs);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.TryGetComponent<ObservableObject>(out ObservableObject obs))
        {
            obs.AddModifier(Key, bushObs);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.TryGetComponent<ObservableObject>(out ObservableObject obs))
        {
            obs.RemoveModifier(Key);
        }
    }
}
