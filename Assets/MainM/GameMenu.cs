using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameMenu : MonoBehaviour
{
    public void Play()
    {
        gameObject.transform.GetChild(3).gameObject.SetActive(true);
    }

    public void Quit()
    {
        Application.Quit();
    }
    public IEnumerator ExecuteLevel(float delay, string levelName)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(levelName);
    }

    public void Level1()
    {
        StartCoroutine(DriveAway(3f, gameObject.transform.GetChild(3).GetChild(0).gameObject));
        StartCoroutine(ExecuteLevel(1f, "Level0"));
    }
    public void Level2()
    {
        StartCoroutine(DriveAway(3f, gameObject.transform.GetChild(3).GetChild(1).gameObject));
        StartCoroutine(ExecuteLevel(1f, "Level2"));
    }
    public void Level3()
    {
        StartCoroutine(DriveAway(3f, gameObject.transform.GetChild(3).GetChild(2).gameObject));
        StartCoroutine(ExecuteLevel(1f, "Level3"));
    }


    public IEnumerator DriveAway(float speed, GameObject toMove)
    {
        for (int i = 0; i < 300; i++)
        {
            toMove.transform.position += new Vector3(1, 0, 0) * speed;
            yield return null;
        }
        yield return null;
    }
}
