using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(RCC_CarControllerV4))]
public class SimpleLoopDriver : MonoBehaviour
{
    public Transform waypointsParent;      // parent object containing waypoint transforms as children
    public float targetSpeed = 40f;        // km/h
    public float steerStrength = 2.5f;
    public float reachDistance = 5f;

    private RCC_CarControllerV4 car;
    private List<Transform> points = new List<Transform>();
    private int index = 0;

    void Awake()
    {
        car = GetComponent<RCC_CarControllerV4>();
    }

    void Start()
    {
        if (!waypointsParent)
        {
            Debug.LogError("No waypointsParent set on SimpleLoopDriver.");
            enabled = false;
            return;
        }

        points.Clear();
        foreach (Transform t in waypointsParent)
        {
            points.Add(t);
        }

        if (points.Count == 0)
        {
            Debug.LogError("SimpleLoopDriver: waypointsParent has no children.");
            enabled = false;
        }
        else
        {
            Debug.Log("SimpleLoopDriver: " + points.Count + " waypoints loaded.");
        }
    }

    void FixedUpdate()
    {
        if (!car || points.Count == 0)
            return;

        Transform target = points[index];
        Vector3 local = transform.InverseTransformPoint(target.position);
        float distance = local.magnitude;
        if (distance < 0.01f)
            return;

        // Steering
        float steer = Mathf.Clamp(local.x / distance * steerStrength, -1f, 1f);
        car.steerInput = steer;

        // Speed control using RCC speed (km/h)
        float speed = car.speed;
        float throttle = speed < targetSpeed ? 1f : 0f;
        float brake = speed > targetSpeed + 5f ? 1f : 0f;

        car.throttleInput = throttle;
        car.brakeInput = brake;

        // Next waypoint
        if (distance < reachDistance)
        {
            index = (index + 1) % points.Count;
        }
    }
}