using UnityEngine;
using UnityEngine.Rendering.Universal;

public class BlinkingLight_LightControl : MonoBehaviour
{
    public float period;
    public float duration;

    private LightModeControl lightModeControl;
    private Light2D light2D;
    private LightModeControl.LightMode onLightMode;
    private LightModeControl.LightMode offLightMode;

    private float periodTimer;
    private float durationTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        light2D = GetComponent<Light2D>();
        lightModeControl = GetComponent<LightModeControl>();
        onLightMode = new LightModeControl.LightMode(light2D.pointLightInnerRadius, light2D.pointLightOuterRadius, light2D.color);
        offLightMode = new LightModeControl.LightMode(0f, 0f, Color.black);
        lightModeControl.CurrentLightMode = onLightMode;
    }

    // Update is called once per frame
    void Update()
    {
        periodTimer += Time.deltaTime;
        durationTimer += Time.deltaTime;
        if (periodTimer > period)
        {
            lightModeControl.CurrentLightMode = onLightMode;
            periodTimer = 0f;
            durationTimer = 0f;
        }
        if (durationTimer > duration)
        {
            lightModeControl.CurrentLightMode = offLightMode;
        }
    }
}
