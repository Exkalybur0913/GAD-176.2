using NUnit.Framework;
using UnityEngine;

public class WetMan : WeMan
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    void Start()
    {

        declareWeather();

        triggerWeatherEvent("tada");

      
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    public override void eventTriggered()
    {
        throw new System.NotImplementedException();
    }

    protected override void triggerWeatherEvent(string weatherEventName)
    {
        throw new System.NotImplementedException();
    }
}
