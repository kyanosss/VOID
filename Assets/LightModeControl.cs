using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightModeControl : MonoBehaviour
{

    [System.Serializable]
    public class LightMode
    {
        public float innerRadius;
        public float outerRadius;
        public Color color;

        public LightMode(float innerRadius, float outerRadius, Color color)
        {
            this.innerRadius = innerRadius;
            this.outerRadius = outerRadius;
            this.color = color;
        }
    }

    private LightMode currentLightMode;
    public LightMode CurrentLightMode
    {
        get
        {
            return currentLightMode;
        }
        set
        {
            currentLightMode = value;
            SetLightMode(value);
        }
    }

    private Light2D light2D;

    private void Awake()
    {
        light2D = GetComponent<Light2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void SetLightMode(LightMode lightMode)
    {
        light2D.color = lightMode.color;
        light2D.pointLightInnerRadius = lightMode.innerRadius;
        light2D.pointLightOuterRadius = lightMode.outerRadius;
    }
}
