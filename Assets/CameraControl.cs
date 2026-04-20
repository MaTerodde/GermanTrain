using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class CameraControl : MonoBehaviour
{

    public float speed;
    public float zoomSpeed;

    private void Update()
    {
        if (Keyboard.current.aKey.isPressed)
        {
            gameObject.transform.position += new Vector3(-1, 0, 0) * Time.deltaTime * speed;
        }
        if (Keyboard.current.dKey.isPressed)
        {
            gameObject.transform.position += new Vector3(1, 0, 0) * Time.deltaTime * speed;
        }
        if (Keyboard.current.wKey.isPressed)
        {
            gameObject.transform.position += new Vector3(0, 1, 0) * Time.deltaTime * speed;
        }
        if (Keyboard.current.sKey.isPressed)
        {
            gameObject.transform.position += new Vector3(0, -1, 0) * Time.deltaTime * speed;
        }

        if (Mouse.current.scroll.y.value < 0)
        {
            GetComponent<Camera>().orthographicSize += zoomSpeed * Time.deltaTime;
        }
        if (Mouse.current.scroll.y.value > 0)
        {
            GetComponent<Camera>().orthographicSize += -zoomSpeed * Time.deltaTime;
        }
    }

}
