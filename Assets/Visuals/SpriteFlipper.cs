using UnityEngine;
using System.Collections.Generic;

public class SpriteFlipper : MonoBehaviour
{
    Vector3 lastFramePoint = new Vector3(0,0,0);

    List<Vector3> lastFramePoints = new List<Vector3>();


    private void Start()
    {
        lastFramePoints.Add(gameObject.transform.position);
        lastFramePoints.Add(gameObject.transform.position);
        lastFramePoints.Add(gameObject.transform.position);
    }

    /*
    public void Update()
    {
        if (lastFramePoint.x == gameObject.transform.position.x)
        {

        }
        else if (gameObject.transform.position.x > lastFramePoint.x)
        {
            GetComponent<SpriteRenderer>().flipX = false;
        }
        else
        {
            GetComponent<SpriteRenderer>().flipX = true;
        }

        lastFramePoint = gameObject.transform.position;
    }
    */

    public void Update()
    {
        if (lastFramePoints[0].x > gameObject.transform.position.x && lastFramePoints[1].x > gameObject.transform.position.x && lastFramePoints[2].x > gameObject.transform.position.x)
        {
            GetComponent<SpriteRenderer>().flipX = true;
        }
        else if (lastFramePoints[0].x < gameObject.transform.position.x && lastFramePoints[1].x < gameObject.transform.position.x && lastFramePoints[2].x < gameObject.transform.position.x)
        {
            GetComponent<SpriteRenderer>().flipX = false;         
        }
        else
        {
            
        }


        lastFramePoints.Add(gameObject.transform.position);
        lastFramePoints.RemoveAt(0);
    }
}
