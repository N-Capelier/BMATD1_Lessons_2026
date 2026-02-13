using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private EnemyStats _stats;

    public Transform Renderer;

    public Animator AnimatorController;

    public float AttackDuration = 1.2f;
    private float _attackCooldownDelta = 0f;

    void Start()
    {
        // transform        <=== this is me (as an enemy)
        // PlayerTransform  <=== this is the player

        _stats = GetComponent<EnemyStats>();
    }

    // Update is called once per frame
    void Update()
    {
        HandleMovement();
        HandleAttack();
    }

    private void HandleMovement()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, Player.Instance.transform.position);

        if (distanceToPlayer > _stats.AttackRange && distanceToPlayer < _stats.DetectionRange && _attackCooldownDelta <= 0f)
        {
            Vector3 direction = Player.Instance.transform.position - transform.position;
            transform.Translate(direction.normalized * _stats.MovementSpeed * Time.deltaTime);

            AnimatorController.SetBool("IsMoving", true);
        }
        else
        {
            AnimatorController.SetBool("IsMoving", false);
        }

        Renderer.LookAt(Player.Instance.transform);
    }

    private void HandleAttack()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, Player.Instance.transform.position);

        if(distanceToPlayer <= _stats.AttackRange && _attackCooldownDelta <= 0)
        {
            _attackCooldownDelta = AttackDuration;

            PlayerStats playerStats = Player.Instance.GetComponent<PlayerStats>();
            playerStats.TakeDamage(15);

            AnimatorController.SetTrigger("TriggerAttack");
        }
        else
        {
            _attackCooldownDelta -= Time.deltaTime;
        }
    }
}