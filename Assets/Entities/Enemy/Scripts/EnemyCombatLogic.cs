using UnityEngine;
public class EnemyCombatLogic : MonoBehaviour
{
    [SerializeField] float TimeBetweenShots = 1f; // time between shots in seconds

    [SerializeField] EnemyVisualAudios audios;

    float fireTimer = 0f;
    [SerializeField] int damage;
     Vector3 _lastShotDirection = Vector3.zero;
    public void Shoot(Vector3 Pos, EnemyType Type)
    {
        Vector3 Direction = (Pos - transform.position);

        _lastShotDirection = Direction;

        if (Physics.Raycast(transform.position, Direction, out RaycastHit hit, 100f))
        {
            if (hit.collider.TryGetComponent<HealthManager>(out HealthManager healthmanager))
            {
                healthmanager.ApplyDamage(damage, 1f, hit.point);
            }
        }

        if (Type == EnemyType.Sniper)
            audios.PlaySniperFireSound(transform.position);
        else
            audios.PlayPistolFireSound(transform.position);
    }

    void Update()
    {
        if (fireTimer > 0f)
            fireTimer -= Time.deltaTime;
    }
    public bool CanShoot()
    {
        if (fireTimer > 0f) return false;
        fireTimer = TimeBetweenShots;
        return true;
    }
    void OnDrawGizmos()
    {

        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, _lastShotDirection * 100f);
    }
}