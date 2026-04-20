using System;
using TMPro;
using UnityEngine;

public class ZeitAnzeige : MonoBehaviour
{
    private TextMeshProUGUI zeitUI;
    private TextMeshProUGUI geschafftUI;
    private int geschafft;

    void Start()
    {
        zeitUI = gameObject.transform.GetChild(0).GetChild(0).GetComponent<TMPro.TextMeshProUGUI>();
        geschafftUI = gameObject.transform.GetChild(1).GetChild(0).GetComponent<TMPro.TextMeshProUGUI>();
    }

    void Update()
  {
    int zeit = (int)Time.timeSinceLevelLoad;
    int gameTime = zeit * 5;
    string uhrzeitString = zeitString(gameTime);
    zeitUI.text = uhrzeitString;
    geschafftUI.text = geschafft + " trains arrived";
  }

  private string zeitString(int minute)
  {
    int startZeit = 720;
    int restMinuten = minute % 60;
    int stunden = ((startZeit + minute - restMinuten) / 60) % 24; 
    string uhrzeitString = stunden.ToString("D2") + ":" + restMinuten.ToString("D2");
    return uhrzeitString;
  }

  public void ZugGeschafft()
  {
    geschafft++;
  }

 
}
