using System.Collections.Generic;
using UnityEngine;

public class Erstellen : MonoBehaviour
{
    public LevelData levelData;
    public GameObject ZugPrefab;
    
    public Dictionary<string, Node> nodeMap = new Dictionary<string, Node>();
    public Dictionary<string,string> nodeNameToId = new Dictionary<string, string>();

    private void Awake()
    {
        BaueLevelAuf();
    }

    public Node Nodefinder(string name)
    {
        string id = nodeNameToId.TryGetValue(name, out string foundId) ? foundId : null;
        Node foundNote = nodeMap.TryGetValue(id, out Node node) ? node : null;
        if (foundNote == null)
        {
            Debug.LogError("Node mit Namen " + name + " nicht gefunden.");
        }
        return foundNote;
    }

    private void BaueLevelAuf()
    {
        foreach (var d in levelData.nodes)
        {
            nodeMap[d.id] = d.type switch
            {
                NodeType.Bahnhof => new Bahnhof(d.name),
                NodeType.Weiche  => new Weiche(d.name),
                NodeType.Gerade  => new Gerade(d.name),
                _                => new Gerade(d.name)
            };
            nodeNameToId[d.name] = d.id;
        }

        foreach (var d in levelData.nodes)
        {
            Node node = nodeMap[d.id];

            foreach (var eId in d.eingangIds)
                if (nodeMap.TryGetValue(eId, out Node eingang))
                    node.SetzeEingang(eingang);

            foreach (var aId in d.ausgangIds)
                if (nodeMap.TryGetValue(aId, out Node a))
                    node.SetzeAusgang(a);
        }
    }

    private void MacheHardcoded()
    {
        Node Duiscastle = new Bahnhof("Duiscastle");
        Node Eat = new Bahnhof("Eat");
        Node Upperhousen = new Bahnhof("Upperhousen");
        Node Theremouth = new Bahnhof("Theremouth");

        Node W1 = new Weiche("W1");
        Node W2 = new Weiche("W2");
        Node W3 = new Weiche("W3");

        Node G1 = new Gerade("G1");

        Duiscastle.SetzeEingang(W1);
        Duiscastle.SetzeAusgang(W1);

        Upperhousen.SetzeEingang(W1);
        Upperhousen.SetzeAusgang(W3);

        Eat.SetzeEingang(W3);
        Eat.SetzeAusgang(Theremouth);

        Theremouth.SetzeEingang(Eat);
        Theremouth.SetzeAusgang(G1);

        W1.SetzeEingang(Duiscastle);
        W1.SetzeAusgang(W2);
        W1.SetzeAusgang(Upperhousen);

        W2.SetzeEingang(W1);
        W2.SetzeAusgang(G1);
        W2.SetzeAusgang(W3);

        W3.SetzeEingang(Eat);
        W3.SetzeAusgang(W2);
        W3.SetzeAusgang(Upperhousen);

        G1.SetzeEingang(W2);
        G1.SetzeAusgang(Theremouth);

        GameObject zug1 = Instantiate(ZugPrefab, new Vector3(0, 0, 0), Quaternion.identity);
        zug1.GetComponent<Zug>().SetzeReise(W1, Duiscastle, Theremouth, 1, "ER1");
    }
}
