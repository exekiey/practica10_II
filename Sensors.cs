using UnityEngine;
using UnityEngine.InputSystem;

public class Sensors : MonoBehaviour
{

    public static Sensors instance;
    
    SensorsInput sensorsInput;


    private void Start()
    {
        sensorsInput = new SensorsInput();
        sensorsInput.SensorsMap.Enable();
    }

    public void EnableAccelerometer()
    {
        InputSystem.EnableDevice(Accelerometer.current);
        sensorsInput.SensorsMap.Acceleration.Enable();
    }
    public Vector3 Acceleration { get => sensorsInput.SensorsMap.Acceleration.ReadValue<Vector3>(); }
    public void EnableGyroscope()
    {
        InputSystem.EnableDevice(UnityEngine.InputSystem.Gyroscope.current);
        sensorsInput.SensorsMap.Gyroscope.Enable();
    }
    public Vector3 GyroscopeValue { get => sensorsInput.SensorsMap.Gyroscope.ReadValue<Vector3>(); }
    public void EnableGravitySensor()
    {
        InputSystem.EnableDevice(GravitySensor.current);
        sensorsInput.SensorsMap.Gravity.Enable();
    }
    public Vector3 Gravity { get => sensorsInput.SensorsMap.Gravity.ReadValue<Vector3>(); }

    public void EnableAttitudeSensor()
    {
        InputSystem.EnableDevice(AttitudeSensor.current);
        sensorsInput.SensorsMap.Attitude.Enable();
    }
    public Quaternion Attitude { get => sensorsInput.SensorsMap.Attitude.ReadValue<Quaternion>(); }

    public void EnableLinearAccelerationSensor()
    {
        InputSystem.EnableDevice(LinearAccelerationSensor.current);
        sensorsInput.SensorsMap.LinearAcceleration.Enable();
    }
    public Vector3 LinearAcceleration { get => sensorsInput.SensorsMap.LinearAcceleration.ReadValue<Vector3>(); }

    public void EnableMagneticFieldSensor()
    {
        InputSystem.EnableDevice(MagneticFieldSensor.current);
        sensorsInput.SensorsMap.MagneticField.Enable();
    }
    public Vector3 MagneticField { get => sensorsInput.SensorsMap.MagneticField.ReadValue<Vector3>(); }

    public void EnableLightSensor()
    {
        InputSystem.EnableDevice(LightSensor.current);
        sensorsInput.SensorsMap.LightLevel.Enable();
    }
    public float LightLevel { get => sensorsInput.SensorsMap.LightLevel.ReadValue<float>(); }

    public void EnablePressureSensor()
    {
        InputSystem.EnableDevice(PressureSensor.current);
        sensorsInput.SensorsMap.Pressure.Enable();
    }
    public float AtmosphericPressure { get => sensorsInput.SensorsMap.Pressure.ReadValue<float>(); }

    AndroidJavaObject sensorManager;
    AndroidJavaObject proximitySensor;
    float lastProximity = -1f;

    public void EnableProximitySensor()
    {
        #if UNITY_ANDROID && !UNITY_EDITOR
                var unityActivity = new AndroidJavaClass("com.unity3d.player.UnityPlayer")
                                        .GetStatic<AndroidJavaObject>("currentActivity");
                sensorManager = unityActivity.Call<AndroidJavaObject>("getSystemService", "sensor");
                proximitySensor = sensorManager.Call<AndroidJavaObject>("getDefaultSensor", 8); // TYPE_PROXIMITY
        #endif
    }

    public void EnableHumiditySensor()
    {
        InputSystem.EnableDevice(HumiditySensor.current);
        sensorsInput.SensorsMap.Humidity.Enable();
    }
    public float RelativeHumidity { get => sensorsInput.SensorsMap.Humidity.ReadValue<float>(); }

    public void EnableAmbientTemperatureSensor()
    {
        InputSystem.EnableDevice(AmbientTemperatureSensor.current);
        sensorsInput.SensorsMap.AmbientTemperature.Enable();
    }
    public float AmbientTemperature { get => sensorsInput.SensorsMap.AmbientTemperature.ReadValue<float>(); }

    public void EnableStepCounter()
    {
        InputSystem.EnableDevice(StepCounter.current);
        sensorsInput.SensorsMap.Steps.Enable();
    }
    public int StepCount { get => sensorsInput.SensorsMap.Steps.ReadValue<int>(); }

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

    }
}
