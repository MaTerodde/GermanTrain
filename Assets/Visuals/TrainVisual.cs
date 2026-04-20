using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class TrainVisual : MonoBehaviour
{
    float fixedTimeStep;
    Vector3 lastOverlappingPoint;
    bool firstIteration = true;
    

    private void Awake()
    {
        fixedTimeStep = Time.fixedDeltaTime;
        Debug.Log("Fixed Time: " + fixedTimeStep);
    }

    public void MoveTo(string aktuellerName, string naechsterName)
    {
        GameObject actObject = GameObject.Find("Map").GetComponent<Map>().visualReferences.TryGetValue(aktuellerName, out GameObject gameID) ? gameID : null;
        GameObject nextObject = GameObject.Find("Map").GetComponent<Map>().visualReferences.TryGetValue(naechsterName, out GameObject id) ? id : null;
        Vector3 overlappingPoint = findOverlappingPoints(actObject, nextObject);

        // startingPoint
        if (firstIteration)
        {
            Vector2 startingPoint = new Vector2(actObject.transform.position.x, actObject.transform.position.y);
            StartCoroutine(SlerpMovement(startingPoint, new Vector2(overlappingPoint.x, overlappingPoint.y)));
            firstIteration = false;
        } else
        {
            StartCoroutine(SlerpMovement(lastOverlappingPoint, new Vector2(overlappingPoint.x, overlappingPoint.y)));
        }

        lastOverlappingPoint = overlappingPoint;
     }

    public IEnumerator SlerpMovement(Vector2 currentPoint, Vector2 targetPoint)
    {
        Vector2 slerp = targetPoint - currentPoint;
        Debug.Log("Slerp" + slerp);
        Debug.Log("currentPoint" + currentPoint);
        float percentage = Time.deltaTime / fixedTimeStep;
        float timeStepCount = fixedTimeStep / Time.deltaTime;

        timeStepCount = fixedTimeStep / 0.0133f;

        int timeStepCountInt = Mathf.RoundToInt(timeStepCount);
        Debug.Log("TimeStepCount" + timeStepCountInt);
        Debug.Log(Time.deltaTime);

        percentage = 0.0133f / fixedTimeStep;


        for (int i = 0; i < timeStepCountInt; i++)
        {
            gameObject.transform.position = currentPoint + i * slerp * percentage;
            yield return null;
        }
    }

    public Vector3 findOverlappingPoints(GameObject currentObject, GameObject nextObject)
    {
        List<Vector3> currentObjectPoints = new List<Vector3>();
        for(int i = 0; i < currentObject.transform.childCount; i++)
        {
           if (currentObject.transform.GetChild(i).TryGetComponent<LineRenderer>(out LineRenderer LR))
            {
                currentObjectPoints.Add(LR.GetPosition(0));
                currentObjectPoints.Add(LR.GetPosition(1));
            }
        }

        List<Vector3> nextObjectPoints = new List<Vector3>();
        for (int i = 0; i < nextObject.transform.childCount; i++)
        {
            if (nextObject.transform.GetChild(i).TryGetComponent<LineRenderer>(out LineRenderer LR))
            {
                nextObjectPoints.Add(LR.GetPosition(0));
                nextObjectPoints.Add(LR.GetPosition(1));
            }
        }

        for(int i = 0; i < currentObjectPoints.Count; i++)
        {
            if (nextObjectPoints.Contains(currentObjectPoints[i]))
            {
                Debug.Log("This is the point: " + currentObjectPoints[i]);
                return currentObjectPoints[i];
            }
        }
        return new Vector3(0,0,0);
    }
}
