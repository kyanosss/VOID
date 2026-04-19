using System;
using System.Collections.Generic;
using UnityEngine;

public class PlanetGenerator : MonoBehaviour
{
    [Serializable]
    public class PlanetPrefabsInfo
    {
        public GameObject prefab;
        public float weight;

        [NonSerialized]
        public float weightRangeInSum;
    }

    [Serializable]
    public struct Range
    {
        public float min;
        public float max;
    }

    public Range generatingRadiusRange;
    public int planetsCountMin;
    public Range planetsScaleRange;
    public Range planetsRevolvingRadiusRange;
    public Range planetsRevolvingAngularVelocityRange;
    public Range planetsRotatingAngularVelocityRange;

    public List<PlanetPrefabsInfo> planetPrefabsInfos;

    private List<GameObject> planets;
    private GameObject ship;

    private float planetPrefabsWeightSum;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        planets = new List<GameObject>(GameObject.FindGameObjectsWithTag("Planet"));
        ship = GameObject.FindGameObjectWithTag("Ship");
        foreach (PlanetPrefabsInfo planetPrefabsInfo in planetPrefabsInfos)
        {
            planetPrefabsWeightSum += planetPrefabsInfo.weight;
            planetPrefabsInfo.weightRangeInSum = planetPrefabsWeightSum;
        }
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = planets.Count - 1; i >= 0; i--)
        {
            CheckPlanetDistance(planets[i]);
        }
        if (planets.Count < planetsCountMin)
        {
            GeneratePlanet();
        }

    }

    void CheckPlanetDistance(GameObject planet)
    {
        if (Vector3.Distance(ship.transform.position, planet.transform.position) > generatingRadiusRange.max)
        {
            DestroyPlanet(planet);
        }
    }

    void DestroyPlanet(GameObject planet)
    {
        Destroy(planet);
        planets.Remove(planet);
    }

    void GeneratePlanet()
    {
        float planetPrefabsDice = UnityEngine.Random.Range(0, planetPrefabsWeightSum);
        
        float distance = UnityEngine.Random.Range(generatingRadiusRange.min, generatingRadiusRange.max);
        float angle = UnityEngine.Random.Range(-Mathf.PI, Mathf.PI);
        float scale = UnityEngine.Random.Range(planetsScaleRange.min, planetsScaleRange.max);
        
        float revolvingRadius = UnityEngine.Random.Range(planetsRevolvingRadiusRange.min, planetsRevolvingRadiusRange.max);
        float revolvingCentreOffsetInitialAngle = UnityEngine.Random.Range(-Mathf.PI, Mathf.PI);
        float revolvingAngularVelocity = UnityEngine.Random.Range(planetsRevolvingAngularVelocityRange.min, planetsRevolvingAngularVelocityRange.max);
        float rotatingAngularVelocity = UnityEngine.Random.Range(planetsRotatingAngularVelocityRange.min, planetsRotatingAngularVelocityRange.max);
                
        foreach (PlanetPrefabsInfo planetPrefabsInfo in planetPrefabsInfos)
        {
            if (planetPrefabsInfo.weightRangeInSum >= planetPrefabsDice)
            {
                GameObject newPlanet = Instantiate(planetPrefabsInfo.prefab);
                planets.Add(newPlanet);

                newPlanet.transform.position = ship.transform.position + distance * new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f);
                newPlanet.transform.localScale = Vector3.one * scale;

                Planet_RotationAndRevolution planet_RotationAndRevolution = newPlanet.GetComponent<Planet_RotationAndRevolution>();
                planet_RotationAndRevolution.revolvingCentreOffset = revolvingRadius * new Vector2(Mathf.Cos(revolvingCentreOffsetInitialAngle), Mathf.Sin(revolvingCentreOffsetInitialAngle));
                planet_RotationAndRevolution.revolvingAngularVelocity = revolvingAngularVelocity;
                planet_RotationAndRevolution.rotatingAngularVelocity = rotatingAngularVelocity;
                break;
            }
        }
    }

}
