using UnityEngine;

public class DamageZone : MonoBehaviour
{
    public float DamageCooldownDuration = 1f;
    private float _damageCooldownDelta = 0f;

    // Update is called once per frame
    void Update()
    {
        if(_damageCooldownDelta > 0)
        {
            _damageCooldownDelta -= Time.deltaTime;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        /*PlayerStats stats = other.gameObject.GetComponent<PlayerStats>();

        if (stats != null)
        {
            stats.TakeDamage(10);
        }

        The same as*/

        if(_damageCooldownDelta > 0)
        {
            return;
        }

        if (other.gameObject.TryGetComponent(out PlayerStats playerStats))
        {
            playerStats.TakeDamage(10);

            _damageCooldownDelta = DamageCooldownDuration;
        }
    }
}
