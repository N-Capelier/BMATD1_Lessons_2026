using UnityEngine;

public class Collectible : MonoBehaviour
{
    public float _randomValue;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out PlayerStats playerStats))
        {
            playerStats.EarnCollectible();
            Destroy(gameObject);
        }
    }
}
