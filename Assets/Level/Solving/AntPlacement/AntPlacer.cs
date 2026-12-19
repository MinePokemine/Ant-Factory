using UnityEngine;

public class AntPlacer : MonoBehaviour {
    public SolvingManager manager;
    AntSystem ants => manager.manager.ants;

    public AntChooser chooser;
}
