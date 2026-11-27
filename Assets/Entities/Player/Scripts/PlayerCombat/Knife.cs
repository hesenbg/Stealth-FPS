using TMPro;
using UnityEngine;

public class Knife : MonoBehaviour
{
    [SerializeField] Transform Origin;
    [SerializeField] EnemyVisualAudios audios;

    [Header("Hitbox args")]
    [SerializeField] float Radius = 0.3f;
    [SerializeField] float Distance = 1.0f;
    

    [SerializeField] bool ShowGizmos;
    [SerializeField] LayerMask Enemy;
    [SerializeField] TextMeshProUGUI AttackIndicator;

    private void FixedUpdate()
    {
        if (Physics.Raycast(Origin.position, Origin.forward, Distance+Radius,Enemy))
        {
            AttackIndicator.gameObject.SetActive(true);
        }
        else
        {
            AttackIndicator.gameObject.SetActive(false);
        }
    }

    public void Damage()
    {
        RaycastHit HitInfo;

        PlayerSoundManager.instance.PlayKnifeSlash(transform.position);

        if (Physics.SphereCast(Origin.position, Radius, Origin.forward, out HitInfo, Distance,Enemy,QueryTriggerInteraction.Collide))
        {
            if (HitInfo.collider.CompareTag("Head") || HitInfo.collider.CompareTag("Body"))
            {
                PlayerSoundManager.instance.PlayKnifeStab(HitInfo.point);
                HitInfo.collider.gameObject.GetComponentInParent<HealthManager>().ApplyKnifeDamage();
                audios.PlayBloodVFX(HitInfo.point);
            }
            else
            {
                HitInfo.collider.gameObject.GetComponentInParent<HealthManager>().ApplyLethalDamage();
            }
        }
    }

    void OnDrawGizmos()
    {
        if (ShowGizmos == false) return;

        Gizmos.color = Color.red;

        Vector3 start = Origin.position;
        Vector3 end = start + Origin.forward * Distance;

        // Start sphere
        Gizmos.DrawWireSphere(start, Radius);

        // End sphere
        Gizmos.DrawWireSphere(end, Radius);

        // Lines showing the cast path
        Gizmos.DrawLine(start , end );
    }
}
