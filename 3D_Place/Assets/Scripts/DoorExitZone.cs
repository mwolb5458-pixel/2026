using UnityEngine;

public class DoorExitZone : MonoBehaviour
{
    public SimpleDoorToTitle doorController;

    private void OnTriggerEnter(Collider other)
    {
        if (doorController != null)
        {
            doorController.TriggerExitToTitle(other);
        }
    }
}
