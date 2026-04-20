using System.Collections.Generic;
using System.Linq;
using UnityEngine;
public class Bahnhof : Node
{
    public Bahnhof(string _name)
    {
        name = _name;
    }

    public override Node FindeNaechstenNode(Node von)
    {
        List<Node> weiterfahren = new List<Node>();

        if (ausgaenge.Count == 1 && eingaenge.Count == 1 && ausgaenge[0] == eingaenge[0]) return eingaenge[0];

        weiterfahren.AddRange(ausgaenge);
        weiterfahren.AddRange(eingaenge);
        weiterfahren = weiterfahren.Distinct().ToList();
        weiterfahren.Remove(von);

        if (weiterfahren.Count == 0)
        {
            return von;
        }

        return weiterfahren[0];

    }

    public override List<Node> FindeAlleNodes(Node von)
    {
        List<Node> weiterfahren = new List<Node>();

        if (ausgaenge.Count == 1 && eingaenge.Count == 1 && ausgaenge[0] == eingaenge[0]) return eingaenge;

        weiterfahren.AddRange(ausgaenge);
        weiterfahren.AddRange(eingaenge);
        weiterfahren = weiterfahren.Distinct().ToList();
        weiterfahren.Remove(von);

        if (weiterfahren.Count == 0)
        {
            weiterfahren.Add(von);
            return weiterfahren;
        }

    return weiterfahren;

    }
}
