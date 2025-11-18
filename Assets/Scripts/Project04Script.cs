using UnityEngine;

public class Project04Script : MonoBehaviour
{
    [SerializeField] private GameObject controller;
    [SerializeField] private GameObject targetObject;
    [SerializeField] private GameObject floatingTarget;
    private Vector3 floatingTargetOriginalPosition;
    [SerializeField] private GameObject floatingPuck;
    [SerializeField] private Color colorLow;
    [SerializeField] private Color colorMid;
    [SerializeField] private Color colorHigh;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        floatingTargetOriginalPosition = floatingTarget.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        float newRotationY = Time.time * 50f;
        floatingTarget.transform.rotation = Quaternion.Euler(0, newRotationY, 0);

        // distance
        float distance = Mathf.Abs(controller.transform.position.x - targetObject.transform.position.x);
        distance *= 0.3f;
        targetObject.transform.localScale = new Vector3(distance, distance, distance);

        // rotation
        float rotationY = controller.transform.rotation.eulerAngles.y;
        rotationY += 180f;
        targetObject.transform.rotation = Quaternion.Euler(0, rotationY, 0);

        // height
        float height = controller.transform.position.y - targetObject.transform.position.y;
        if (height < 0.05f)
        {
            targetObject.GetComponent<Renderer>().material.color = colorLow;
        }
        else if (height >= 0.05f && height < 0.2f)
        {
            targetObject.GetComponent<Renderer>().material.color = colorMid;
        }
        else
        {
            targetObject.GetComponent<Renderer>().material.color = colorHigh;
        }

        // proximity
        float proximity = Vector3.Distance(floatingPuck.transform.position, targetObject.transform.position);
        if (proximity < 0.1f)
        {
            targetObject.SetActive(false);
            floatingTarget.SetActive(true);
        }
        else
        {
            targetObject.SetActive(true);
            floatingTarget.SetActive(false);
        }
    }
}
