using UnityEngine;
using UnityEngine.Rendering;

public class MyScript : MonoBehaviour
{
    public int healthPoints = 100;
    public float mouvementSpeed = 1.5f;
    private string playerName = "Nicolas";
    private char grade = 'S';
    private bool isAlive = true;

    public float jumpAmplitude = 10f;

    AttackData myAttack;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Hello world!");
        Debug.Log(healthPoints);

        healthPoints = healthPoints - 20;
        healthPoints = healthPoints - 20;
        healthPoints = healthPoints - 20;
        healthPoints = healthPoints - 20;

        if (healthPoints < 40 == true)
        {
            healthPoints = 50;
        }
        else
        {
            Debug.Log("I have enouth health points");
        }

        if (healthPoints == 50)
        {
            Debug.Log("I just got healed");
        }

        Debug.Log(healthPoints);


        myAttack.Name = "Slash attack";
        myAttack.Damages = 10;
        myAttack.Cooldown = 1f;

        TakeDamages(myAttack);
        TakeDamages(myAttack);

        //transform.position.x = 10f;
        //transform.position = new Vector3(10f, 0f, 0f);
        //transform.Translate(new Vector3(10f, 0f, 0f));
    }

    void TakeDamages(AttackData attackData)
    {
        Debug.Log("receiving damages from: " + attackData.Name);
        healthPoints = healthPoints - attackData.Damages;
        Debug.Log("New health value: " + healthPoints);
    }

    // Update is called once per frame
    void Update()
    {
        HandleMovement();
        HandleJump();
    }

    void HandleMovement()
    {
        /*
        if(Input.GetKey(KeyCode.W) == true)
        {
            transform.Translate(new Vector3(0f, 0f, mouvementSpeed * Time.deltaTime));
        }
        else if (Input.GetKey(KeyCode.S) == true)
        {
            transform.Translate(new Vector3(0f, 0f, -mouvementSpeed * Time.deltaTime));
        }
        
        if (Input.GetKey(KeyCode.A) == true)
        {
            transform.Translate(new Vector3(-mouvementSpeed * Time.deltaTime, 0f, 0f));
        }
        else if (Input.GetKey(KeyCode.D) == true)
        {
            transform.Translate(new Vector3(mouvementSpeed * Time.deltaTime, 0f, 0f));
        }
        */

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
            transform.Translate(new Vector3(mouvementDirection.x, 0f, mouvementDirection.y).normalized * mouvementSpeed * Time.deltaTime);
        }
    }

    void HandleJump()
    {
        Rigidbody rigibody = GetComponent<Rigidbody>();

        if(Input.GetKeyDown(KeyCode.Space))
        {
            rigibody.AddForce(Vector3.up * jumpAmplitude);
        }

        //float myInt = -8;
        //float result = MyCustomAbs(myInt);
    }

    //float MyCustomAbs(float value)
    //{
    //    float result = Mathf.Sqrt(Mathf.Pow(value, 2));
    //    return result;
    //}

}

struct AttackData
{
    public string Name;
    public int Damages;
    public float Cooldown;
}