using UnityEngine;

public class SimpleWaypointDriver : MonoBehaviour
{
    public RCC_CarControllerV4 car;
    public RCC_AIWaypointsContainer waypoints;
    public float targetSpeed = 40f;      // km/h
    public float steerStrength = 2.5f;
    public float reachDistance = 5f;

    int index;

    void Start()
    {
        Debug.Log("fucking script active");
        if (!car)
            car = GetComponent<RCC_CarControllerV4>();
    }

    void FixedUpdate()
    {
        if (!car || waypoints == null || waypoints.waypoints == null || waypoints.waypoints.Count == 0)
            return;

        Transform target = waypoints.waypoints[index].transform;

        Vector3 local = transform.InverseTransformPoint(target.position);
        float distance = local.magnitude;
        if (distance < 0.1f)
            return;

        float steer = Mathf.Clamp(local.x / distance * steerStrength, -1f, 1f);
        car.steerInput = steer;

        float speed = car.speed;
        float throttle = speed < targetSpeed ? 1f : 0f;
        float brake = speed > targetSpeed + 5f ? 1f : 0f;

        car.throttleInput = throttle;
        car.brakeInput = brake;

        if (distance < reachDistance)
            index = (index + 1) % waypoints.waypoints.Count;
    }
}
