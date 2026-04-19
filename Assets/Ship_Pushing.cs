using UnityEngine;

public class Ship_Pushing : MonoBehaviour
{
    public float pushForce;
    public float directionalForceDecreaseFactor;

    public ParticleSystem jet;

    private Rigidbody2D rigidbody2D;

    private Vector3 mousePosition;
    private Vector3 pushDirection;
    private float pushAngle;
    private Vector3 velocity;
    private float actualPushForce;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        GetPushDirection();

        if (Input.GetMouseButton(0))
        {
            CalculateForce();
            Push();
        }
        if (Input.GetMouseButtonDown(0))
        {
            jet.Play();
        }
        if(Input.GetMouseButtonUp(0))
        {
            jet.Stop();
        }

    }

    void GetPushDirection()
    {
        mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        pushDirection = Vector3.Normalize(mousePosition - transform.position);
        pushAngle = Mathf.Atan2(pushDirection.y, pushDirection.x) * Mathf.Rad2Deg;
        jet.transform.rotation = Quaternion.Euler(0f, 0f, pushAngle);
    }

    void CalculateForce()
    {
        velocity = rigidbody2D.linearVelocity;
        actualPushForce = -Vector3.Dot(velocity, pushDirection) * directionalForceDecreaseFactor + pushForce;
    }

    void Push()
    {
        rigidbody2D.AddForce(pushDirection * actualPushForce);
    }
}
