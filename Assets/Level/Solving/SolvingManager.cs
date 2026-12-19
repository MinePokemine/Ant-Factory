using Unity.VisualScripting;
using UnityEngine;

public class SolvingManager : MonoBehaviour {
    public LevelManager manager;

    // Tunnel Editing
    public TunnelPlacer tunnelP;
    public TunnelBreaker tunnelB;

    public AntPlacer antP;

    public PlacementMode placementMode {
        get => pmode;
        set {
            pmode = value;
            if (value == PlacementMode.TUNNELS) {
                tunnelP.gameObject.SetActive(true);
                tunnelB.gameObject.SetActive(true);
            } else {
                tunnelP.gameObject.SetActive(false);
                tunnelB.gameObject.SetActive(false);
            }

            if (value == PlacementMode.ANTS) {
                antP.gameObject.SetActive(true);
            } else {
                antP.gameObject.SetActive(false);
            }
        }
    }
    PlacementMode pmode;

    public Key.SolvingActions actions => manager.key.Solving;

    public Vector2 mousePos => actions.CurserPosition.ReadValue<Vector2>();
    public bool digging => actions.Place.IsInProgress();

    void OnEnable() {
        actions.Enable();
        placementMode = PlacementMode.TUNNELS;
    }

    public enum PlacementMode {
        TUNNELS, ANTS
    }
}
