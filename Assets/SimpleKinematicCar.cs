using UnityEngine;
using System.Collections.Generic;

public class SimpleKinematicCar : MonoBehaviour
{
    public Transform waypointsParent;
    public float speed = 8f;       // units per second
    public float turnSpeed = 2f;    // how quickly it turns
    public float reachDistance = 3f;

    private readonly List<Transform> points = new();
    private int index = 0;

    void Start()
    {
        if (!waypointsParent)
        {
            Debug.LogError("SimpleKinematicCar: No waypointsParent assigned.");
            enabled = false;
            return;
        }

        points.Clear();
        foreach (Transform t in waypointsParent)
            points.Add(t);

        if (points.Count == 0)
        {
            Debug.LogError("SimpleKinematicCar: waypointsParent has no children.");
            enabled = false;
            return;
        }

        Debug.Log("SimpleKinematicCar: " + points.Count + " waypoints loaded.");
    }

    void Update()
    {
        if (points.Count == 0)
            return;

        Transform target = points[index];

        // Direction on XZ plane
        Vector3 toTarget = target.position - transform.position;
        Vector3 flat = new Vector3(toTarget.x, 0f, toTarget.z);

        // If close -> go to next waypoint
        if (flat.magnitude < reachDistance)
        {
            index = (index + 1) % points.Count;
            return;
        }

        // Rotate like a car
        if (flat.sqrMagnitude > 0.001f)
        {
            Quaternion desired = Quaternion.LookRotation(flat.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, desired, turnSpeed * Time.deltaTime);
        }

        // Move forward
        transform.position += transform.forward * speed * Time.deltaTime;
    }
}