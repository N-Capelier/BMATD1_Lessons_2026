using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private PlayerStats _playerStats;
    private Rigidbody _rigidbody;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _playerStats = GetComponent<PlayerStats>();
        _rigidbody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        HandleMovement();
        HandleJump();
    }

    void HandleMovement()
    {
        Vector2 mouvementDirection = Vector2.zero;

        if (Input.GetKey(KeyCode.W) == true)
        {
            //mouvementDirection.y = mouvementDirection.y + 1;
            mouvementDirection.y++;
        }
        else if (Input.GetKey(KeyCode.S))
        {
            mouvementDirection.y--;
        }

        if (Input.GetKey(KeyCode.A) == true)
        {
            //mouvementDirection.y = mouvementDirection.y + 1;
            mouvementDirection.x--;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            mouvementDirection.x++;
        }

        if (mouvementDirection != Vector2.zero)
        {
            transform.Translate(new Vector3(mouvementDirection.x, 0f, mouvementDirection.y).normalized * _playerStats.PlayerMovementSpeed * Time.deltaTime);
        }
    }

    void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            _rigidbody.AddForce(Vector3.up * _playerStats.PlayerJumpForce);
        }
    }
}
