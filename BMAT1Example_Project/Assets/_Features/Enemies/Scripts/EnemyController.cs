using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public Transform PlayerTransform;
    private EnemyStats _stats;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // transform        <=== this is me (as an enemy)
        // PlayerTransform  <=== this is the player

        _stats = GetComponent<EnemyStats>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 direction = PlayerTransform.position - transform.position;

        transform.Translate(direction.normalized * _stats.MovementSpeed * Time.deltaTime);
    }
}
