using System;
using UnityEngine;

public class ShipDetector_DetectingShip : MonoBehaviour
{
    public float detectingDistance;

    [NonSerialized]
    public bool detected;

    [Header("Debug")]
    public GameObject raycastHit2DObject;

    private GameObject ship;
    private RaycastHit2D raycastHit2D;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ship = GameObject.FindGameObjectWithTag("Ship");
    }

    // Update is called once per frame
    void Update()
    {
        raycastHit2D = Physics2D.Raycast(transform.position, transform.up, detectingDistance, LayerMask.GetMask("Ship", "Planet"));

        if (raycastHit2D.collider == null)
        {
            detected = false;
            //Debug.DrawRay(transform.position, transform.up * detectingDistance, Color.darkRed);
        }
        else if (raycastHit2D.collider.gameObject == ship)
        {
            detected = true;
            //Debug.DrawRay(transform.position, transform.up * detectingDistance, Color.green);
            raycastHit2DObject = raycastHit2D.collider.gameObject;
        }
        else
        {
            detected = false;
            //Debug.DrawRay(transform.position, transform.up * detectingDistance, Color.red);
            raycastHit2DObject = raycastHit2D.collider.gameObject;
        }
    }
}
