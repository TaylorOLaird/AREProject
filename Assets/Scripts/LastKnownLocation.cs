using UnityEngine;

public class LastKnownLocation : MonoBehaviour
{
    public bool isTracking = false;
    private Vector3 lastKnownPosition;
    public GameObject targetObject;

    void Update()
    {
        if (isTracking)
        {
            lastKnownPosition = targetObject.transform.position;
            transform.position = lastKnownPosition;
        }
    }

    public void StartTracking()
    {
        isTracking = true;
    }

    public void StopTracking()
    {
        isTracking = false;
    }
}
