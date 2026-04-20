using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSwitcher : MonoBehaviour
{
    public float switchTime = 60f;
    public string nextSceneName = "MainMenu";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Switch());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public IEnumerator Switch()
    {

        yield return new WaitForSeconds(switchTime);
        SceneManager.LoadScene(nextSceneName);
    }
}
