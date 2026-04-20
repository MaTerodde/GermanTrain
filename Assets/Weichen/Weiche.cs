using System.Collections.Generic;
using UnityEngine;
public class Weiche: Node
{

    public Weiche(string _name)
    {
        name = _name;
    }

    public override Node FindeNaechstenNode(Node von)
    {
        if (eingaenge.Contains(von))
        {
            return ausgaenge[aktiverAnschluss];
        }
        else if (ausgaenge.Contains(von))
        {
            return eingaenge[0];
        }
        else
        {
            Debug.LogError("Ungueltiger Anschluss bei Weiche " + name + ": " + von?.name);
            return null;
        }
    }

    public override List<Node> FindeAlleNodes(Node von)
    {
        if (eingaenge.Contains(von))
        {
            return ausgaenge;
        }
        else if (ausgaenge.Contains(von))
        {
            return eingaenge;
        }
        else
        {
            Debug.LogError("Ungueltiger Anschluss bei Weiche " + name + ": " + von?.name);
            return null;
        }


    }


    public void Schalten()
    { 
        aktiverAnschluss = (aktiverAnschluss + 1) % ausgaenge.Count;
    }



}
