using UnityEngine;

public class Level3OneShotTrigger : MonoBehaviour
{
    public enum ActionType
    {
        SwapToB,
        SwapBackToA,
        DoorRoller
    }

    public Level3RollerAndSequence controller;
    public ActionType action = ActionType.SwapToB;

    private bool used = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (used || controller == null) return;
        if (!other.CompareTag("Player")) return;

        bool accepted = false;

        if (action == ActionType.SwapToB)
            accepted = controller.TriggerSwapToB();
        else if (action == ActionType.SwapBackToA)
            accepted = controller.TriggerSwapBackToA();
        else if (action == ActionType.DoorRoller)
            accepted = controller.TriggerDoorRoller();

        if (!accepted) return;

        used = true;
        Debug.Log("Triggered: " + action + " on " + gameObject.name);

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
    }
}