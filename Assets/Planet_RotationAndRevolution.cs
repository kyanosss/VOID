using UnityEngine;

public class Planet_RotationAndRevolution : MonoBehaviour
{
    public Transform revolvingCentre;
    public Vector2 revolvingCentreOffset;
    public float rotatingAngularVelocity;
    public float revolvingAngularVelocity;

    private Vector3 revolvingCentrePosition;
    private float revolvingRadius;
    private float revolvingAngle;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (revolvingCentre!=null)
        {
            revolvingCentreOffset = revolvingCentre.position - transform.position;
        }
        revolvingCentrePosition = transform.position + (Vector3)revolvingCentreOffset;
        revolvingRadius = revolvingCentreOffset.magnitude;
        revolvingAngle = Mathf.Atan2(-revolvingCentreOffset.y, -revolvingCentreOffset.x);
    }

    // Update is called once per frame
    void Update()
    {
        Rotate();
        Revolve();
    }

    void Rotate()
    {
        transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles + Vector3.forward * rotatingAngularVelocity * Time.deltaTime * Mathf.Rad2Deg);
    }

    void Revolve()
    {
        revolvingAngle += Time.deltaTime * revolvingAngularVelocity;
        transform.position = revolvingCentrePosition + revolvingRadius * new Vector3(Mathf.Cos(revolvingAngle), Mathf.Sin(revolvingAngle), 0f);

        Debug.DrawLine(transform.position, revolvingCentrePosition,Color.aliceBlue);
    }
}
