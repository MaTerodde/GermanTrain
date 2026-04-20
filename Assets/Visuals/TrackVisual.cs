using UnityEngine;


[ExecuteAlways]
public class TrackVisual : MonoBehaviour
{
    public enum trackOrientation { Straight, Up, Down}

    public trackOrientation orientation;

    private void LateUpdate()
    {
        if (orientation == trackOrientation.Straight)
        {
            gameObject.transform.GetChild(0).GetComponent<RenderLine>().endPoint = new Vector2(1, 0);
        }
        else if (orientation == trackOrientation.Up)
        {
            gameObject.transform.GetChild(0).GetComponent<RenderLine>().endPoint = new Vector2(1, 1);
        }
        else if (orientation == trackOrientation.Down)
        {
            gameObject.transform.GetChild(0).GetComponent<RenderLine>().endPoint = new Vector2(1, -1);
        }
    }
}
