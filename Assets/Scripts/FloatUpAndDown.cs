using UnityEngine;

public class FloatUpAndDown : MonoBehaviour
{
    [SerializeField] private GameObject offset;

    void Update()
    {
        float newZ = offset.transform.position.z + Mathf.Sin(Time.time) * 0.2f;
        transform.position = new Vector3(offset.transform.position.x, offset.transform.position.y, newZ);
    }

}
