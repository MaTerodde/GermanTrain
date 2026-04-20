using UnityEngine;


[ExecuteAlways]
public class RenderLine : MonoBehaviour
{
    private LineRenderer lineRenderer;

    public Vector2 startPoint;
    public Vector2 endPoint;

    void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();

        // Line settings
        lineRenderer.positionCount = 2;
        lineRenderer.startWidth = 0.05f;
        lineRenderer.endWidth = 0.05f;
        lineRenderer.numCapVertices = 5;

        // Optional: material (important for visibility)
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));

        // Optional: color
        lineRenderer.startColor = Color.white;
        lineRenderer.endColor = Color.white;

        // Set positions
        lineRenderer.SetPosition(0, new Vector3(startPoint.x, startPoint.y, 0));
        lineRenderer.SetPosition(1, new Vector3(endPoint.x, endPoint.y, 0));
    }

    private void Update()
    {
        lineRenderer.SetPosition(0, gameObject.transform.parent.position + new Vector3(startPoint.x, startPoint.y, 0));
        lineRenderer.SetPosition(1, gameObject.transform.parent.position + new Vector3(endPoint.x, endPoint.y, 0));
    }
}
