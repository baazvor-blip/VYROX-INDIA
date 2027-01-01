using UnityEngine;

public class WeaponSystem : MonoBehaviour
{
    [Header("VYROX INDIA Weapon")]
    public string weaponName = "Indian Assault Rifle";
    public float damage = 25f;
    public float fireRate = 0.2f;
    public float range = 100f;

    private float nextFireTime;

    public void Fire()
    {
        if (Time.time < nextFireTime) return;

        nextFireTime = Time.time + fireRate;

        RaycastHit hit;

        if (Physics.Raycast(
            transform.position,
            transform.forward,
            out hit,
            range))
        {
            PlayerHealth target =
                hit.collider.GetComponent<PlayerHealth>();

            if (target != null)
            {
                target.TakeDamage(damage);
            }

            Debug.Log("Hit: " + hit.collider.name);
        }
    }
}
