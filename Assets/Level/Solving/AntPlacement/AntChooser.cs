using UnityEngine;

public class AntChooser : MonoBehaviour {
    public AntPlacer manager;

    public AntPrefab[] ants;
    public int selected;

    public GameObject Prefab { get {
        return ants[selected].prefab;
    } }
}
