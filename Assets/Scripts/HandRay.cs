using Unity.VisualScripting;
using UnityEngine;

public class HandRay : MonoBehaviour
{
    [Header("Ray Settings")]
    public float rayDistance = 10f;
    public LayerMask hitLayers;

    [Header("Input")]
    public HandPinchButton pinchButton;

    public GameObject hoverInstance;
    public GameObject ClickObject;

    [Header("Line Renderer")]
    public LineRenderer lineRenderer;

    void Start()
    {
        lineRenderer.positionCount = 2;
    }
    private Coroutine Couroutin;

    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        Vector3 rayEndPoint = transform.position + transform.forward * rayDistance;

        if (Physics.Raycast(ray, out hit, rayDistance, hitLayers))
        {
            if (hit.collider.GetComponent<InteractPart>())
            {
                rayEndPoint = hit.point;
                lineRenderer.enabled = true;
                ShowHoverObject();

                if (pinchButton.GetPinchDown() || Input.GetKeyDown(KeyCode.Space))
                {
                    ClickObject.SetActive(true);
                }
                else if(pinchButton.GetPinchUp() || Input.GetKeyUp(KeyCode.Space))
                {
                    ClickObject.SetActive(false);
                }
            }
        }
        else
        {
            lineRenderer.enabled = false;
            HideHoverObject();
        }

        // Update Line Renderer
        lineRenderer.SetPosition(0, transform.position);
        lineRenderer.SetPosition(1, rayEndPoint);
    }

    void ShowHoverObject()
    {
        hoverInstance.SetActive(true);
    }

    void HideHoverObject()
    {
        if (hoverInstance != null)
        {
            hoverInstance.SetActive(false);
        }

        ClickObject.SetActive(false);
    }
}
