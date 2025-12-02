using TMPro;
using UnityEngine;

public class SensorToText : MonoBehaviour
{

    [SerializeField] TextMeshProUGUI accelerometerText;
    [SerializeField] TextMeshProUGUI gyroscopeText;
    [SerializeField] TextMeshProUGUI lightSensorText;

    void Start()
    {
        Sensors.instance.EnableAccelerometer();
        Sensors.instance.EnableGyroscope();
        Sensors.instance.EnableLightSensor();
    }

    // Update is called once per frame
    void Update()
    {
        
        Vector3 acceleration = Sensors.instance.Acceleration;
        accelerometerText.text = acceleration.ToString();

        Vector3 gyroscope = Sensors.instance.GyroscopeValue;
        gyroscopeText.text = gyroscope.ToString();

        float lightSensor = Sensors.instance.LightLevel;
        lightSensorText.text = lightSensor.ToString();
        
    }
}
