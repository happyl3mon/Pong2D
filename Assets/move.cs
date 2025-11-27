using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class move : MonoBehaviour
{
    public Rigidbody2D rb;
    public float startSpeed;
    public KeyCode keySelect;
    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bool isLeft = UnityEngine.Random.value < 0.5;
        float xVel = 1f;
        float yVel = UnityEngine.Random.Range(-1, 1);

        if (isLeft == true)
        {
            xVel = -1f;
        }

        rb.linearVelocity = new Vector2(xVel * startSpeed, yVel * startSpeed);        
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x >= (11f) || transform.position.x <= (-11f))
        {
            if (Input.GetKeyDown(keySelect))
            {
                bool newLeft = UnityEngine.Random.value < 0.5;
                float xVel = 0;

                if (newLeft == true)
                {
                    xVel = -1f;
                } else
                {
                    xVel = 1f;
                }
                float yVel = UnityEngine.Random.Range(-1, 1);

                rb.linearVelocity = new Vector2(xVel * startSpeed, yVel * startSpeed);

                transform.position = new Vector2(0f,0f);


            }
        }
    }
}
