using UnityEngine;

[RequireComponent(typeof(Collider))]
public class TriggerZone : MonoBehaviour
{
    [TextArea] public string message = "Approaching intersection";

    void Reset()
    {
        var col = GetComponent<Collider>();
        col.isTrigger = true;
    }



    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("TrafficCar"))
        {
            Debug.Log("TriggerZone hit by " + other.name);
            AlertManager.Instance?.Show(message);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("TrafficCar"))
            AlertManager.Instance?.Clear();
    }
}