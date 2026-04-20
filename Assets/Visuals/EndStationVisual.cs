using UnityEngine;

[ExecuteAlways]
public class EndStationVisual : MonoBehaviour
{
    public enum stationOrientation { left, right}
    public stationOrientation orientation;

    private void LateUpdate()
    {
        if (orientation == stationOrientation.left)
        {
            gameObject.transform.Find("Node").transform.localPosition = new Vector3(1, 0, 0);
            gameObject.transform.Find("Station").transform.localPosition = new Vector3(0, 0.05f, 0);
        }
        else
        {
            gameObject.transform.Find("Node").transform.localPosition = new Vector3(0, 0, 0);
            gameObject.transform.Find("Station").transform.localPosition = new Vector3(1, 0.05f, 0);
        }
    }
}
