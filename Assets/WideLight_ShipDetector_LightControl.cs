using UnityEngine;
using UnityEngine.Rendering.Universal;

public class WideLight_ShipDetector_LightControl : MonoBehaviour
{

    public ShipDetector_DetectingShip shipDetector_DetectingShip;

    public LightModeControl.LightMode shipDetected;
    public LightModeControl.LightMode shipNotDetected;

    private LightModeControl lightModeControl;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lightModeControl = GetComponent<LightModeControl>();
        lightModeControl.CurrentLightMode = shipNotDetected;
    }

    // Update is called once per frame
    void Update()
    {
        if (shipDetector_DetectingShip.detected && lightModeControl.CurrentLightMode == shipNotDetected)
        {
            lightModeControl.CurrentLightMode = shipDetected;
        }
        else if (!shipDetector_DetectingShip.detected && lightModeControl.CurrentLightMode == shipDetected)
        {
            lightModeControl.CurrentLightMode = shipNotDetected;
        }
    }
}
