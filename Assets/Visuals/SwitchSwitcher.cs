using UnityEngine;

public class SwitchSwitcher : MonoBehaviour
{
    string nodeName;
    Node nodeRef;
    
    private Weiche weiche;

    private void Start()
    {
        nodeName = gameObject.GetComponentInParent<Referencer>().refName;
        nodeRef = GameObject.Find("Erstellen").GetComponent<Erstellen>().Nodefinder(nodeName);
        weiche = (Weiche)nodeRef;

        if (gameObject.transform.parent.GetComponent<SwitchVisual>().switchOrientation == SwitchVisual.orientation.leftDown || gameObject.transform.parent.GetComponent<SwitchVisual>().switchOrientation == SwitchVisual.orientation.rightDown)
        {
            gameObject.transform.localPosition += new Vector3(0, -1, 0); 
        }

    }


    private void OnMouseUp()
    {
        if (gameObject.GetComponentInParent<SwitchVisual>().state == SwitchVisual.switchState.UpOpen)
        {
            gameObject.GetComponentInParent<SwitchVisual>().state = SwitchVisual.switchState.DownOpen;
            
            weiche.Schalten();
        }
        else
        {
            gameObject.GetComponentInParent<SwitchVisual>().state = SwitchVisual.switchState.UpOpen;
            weiche.Schalten();
        }
    }
}
