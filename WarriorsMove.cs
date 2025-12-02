using UnityEngine;

public class WarriorsMove : MonoBehaviour
{
    public float accelerationMultiplier = 5f;
    public float rotationSlerpSpeed = 5f;

    public float allowedLatitudeOffset = 0.00020f;
    public float allowedLongitudeOffset = 0.00020f;

    float startingLatitude;
    float startingLongitude;

    Vector3 velocity;

    void Start()
    {
        Sensors.instance.EnableAccelerometer();
        Sensors.instance.EnableAttitudeSensor();
        Sensors.instance.EnableMagneticFieldSensor();

        Input.location.Start(1f, 0.5f);
        Input.compass.enabled = true;

        StartCoroutine(InitializeStartingCoordinates());
    }

    System.Collections.IEnumerator InitializeStartingCoordinates()
    {
        while (Input.location.status == LocationServiceStatus.Initializing)
            yield return null;

        startingLatitude = Input.location.lastData.latitude;
        startingLongitude = Input.location.lastData.longitude;
    }

    void Update()
    {
        if (startingLatitude == 0 && startingLongitude == 0)
            return;

        HandleMovement();
        HandleRotation();
    }

    void HandleMovement()
    {
        if (IsOutsideArea())
        {
            velocity = Vector3.zero;
            return;
        }

        float forwardAcceleration = GetForwardAcceleration();
        velocity += transform.forward * forwardAcceleration * Time.deltaTime;
        transform.position += velocity * Time.deltaTime;
    }

    bool IsOutsideArea()
    {
        float currentLatitude = Input.location.lastData.latitude;
        float currentLongitude = Input.location.lastData.longitude;

        bool outsideLatitude =
            currentLatitude < startingLatitude - allowedLatitudeOffset ||
            currentLatitude > startingLatitude + allowedLatitudeOffset;

        bool outsideLongitude =
            currentLongitude < startingLongitude - allowedLongitudeOffset ||
            currentLongitude > startingLongitude + allowedLongitudeOffset;

        return outsideLatitude || outsideLongitude;
    }

    float GetForwardAcceleration()
    {
        Vector3 rawAcceleration = Sensors.instance.Acceleration;
        float z = -rawAcceleration.z;
        return z * accelerationMultiplier;
    }

    void HandleRotation()
    {
        float heading = Input.compass.trueHeading;
        Quaternion targetRotation = BuildTargetRotation(heading);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSlerpSpeed * Time.deltaTime
        );
    }

    Quaternion BuildTargetRotation(float heading)
    {
        Quaternion northRotation = Quaternion.Euler(0, heading, 0);
        Quaternion correctionRotation = Quaternion.Euler(0, 0, 90);
        return northRotation * correctionRotation;
    }
}
