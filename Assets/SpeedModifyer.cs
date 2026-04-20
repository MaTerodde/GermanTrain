using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SpeedModifyer : MonoBehaviour
{
    public List<Vector2> timesWhenTimeIsSpedUp;


    private void Start()
    {
        StartCoroutine(SpeedUpTheSimulation());
    }

    private IEnumerator SpeedUpTheSimulation()
    {
        for (int i = 0; i < timesWhenTimeIsSpedUp.Count; i++)
        {
            yield return new WaitForSeconds(timesWhenTimeIsSpedUp[i].x);
            Time.fixedDeltaTime = timesWhenTimeIsSpedUp[i].y;

        }
        yield return null;
    }
}
