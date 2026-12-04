using UnityEngine;

public class VehicleEngineSound : MonoBehaviour
{
    public AudioSource engineSource;

    public float maxDistance = 10f;
    public float maxVolume = 1f;
    public float volumeChangeSpeed = 3f;

    private VehicleScript[] vehicles;
    private float refreshTimer;

    void Start()
    {
        engineSource.volume = 0;
        engineSource.loop = true;
        engineSource.Play();
    }

    void Update()
    {
        // Refresh the vehicle list every half a second
        refreshTimer -= Time.deltaTime;

        if (refreshTimer <= 0)
        {
            vehicles = FindObjectsByType<VehicleScript>(
                FindObjectsSortMode.None
            );

            refreshTimer = 0.5f;
        }

        float closestDistance = maxDistance;

        // Find the closest vehicle
        foreach (VehicleScript vehicle in vehicles)
        {
            if (vehicle == null) continue;

            float distance = Vector2.Distance(
                transform.position,
                vehicle.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
            }
        }

        // Calculate the target volume
        float targetVolume = Mathf.InverseLerp(
            maxDistance,
            0,
            closestDistance
        ) * maxVolume;

        // Smoothly change the volume
        engineSource.volume = Mathf.MoveTowards(
            engineSource.volume,
            targetVolume,
            volumeChangeSpeed * Time.deltaTime
        );
    }
}