using UnityEngine;

public class BallMovement : MonoBehaviour
{
    [SerializeField]
    Vector2 Launched;
    bool isBallLaunched = false;
    private Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Launch") && !isBallLaunched) 
        {
            rb.AddForce(Launched);
            transform.parent = null;
            isBallLaunched=true;

        }
        
    }
}
