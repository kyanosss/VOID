using UnityEngine;

public class ShipDetector_LookingAtShip : MonoBehaviour
{
    private GameObject ship;
    private Vector3 shipDirection;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ship = GameObject.FindGameObjectWithTag("Ship");
    }

    // Update is called once per frame
    void Update()
    {
        shipDirection = ship.transform.position - transform.position;
        transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(shipDirection.y, shipDirection.x) * Mathf.Rad2Deg - 90f);
    }
}
