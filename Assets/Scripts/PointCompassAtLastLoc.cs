using UnityEngine;

public class PointCompassAtLastLoc : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Transform compassArrow;

    void Update()
    {
        Vector3 directionToTarget = target.position - compassArrow.position;
        float angle = Mathf.Atan2(directionToTarget.y, directionToTarget.x) * Mathf.Rad2Deg;
        compassArrow.rotation = Quaternion.Euler(new Vector3(0, 0, angle - 90));
    }
}
