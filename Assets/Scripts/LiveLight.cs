using UnityEngine;

public class LiveLight : MonoBehaviour
{
    [SerializeField] private Color red;
    [SerializeField] private Color black;
    private bool isRed = false;
    private Renderer objRenderer;
    private float timer;

    void Start()
    {
        objRenderer = GetComponent<Renderer>();
        timer = 0f;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 0.5f)
        {
            isRed = !isRed;
            objRenderer.material.color = isRed ? red : black;
            timer = 0f;
        }
    }
}

