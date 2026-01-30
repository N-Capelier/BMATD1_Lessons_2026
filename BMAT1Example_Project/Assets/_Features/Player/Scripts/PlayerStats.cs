using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public int PlayerHealth = 100;
    public float PlayerMovementSpeed = 10f;
    public float PlayerJumpForce = 10f;

    private int _collectibleAmount = 0;

    public void EarnCollectible()
    {
        _collectibleAmount++;

        if(_collectibleAmount >= 5)
        {
            Debug.Log("Win");
        }
    }

    public void TakeDamage(int damageAmount)
    {
        PlayerHealth = PlayerHealth - damageAmount;
        //PlayerHealth -= damageAmount;

        if(PlayerHealth < 0)
        {
            PlayerHealth = 0;
        }

        Debug.Log("Current health: " + PlayerHealth);

        if(PlayerHealth == 0)
        {
            Debug.Log("Player is dead");
        }
    }


}
