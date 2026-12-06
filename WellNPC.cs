using UnityEngine;
using System.Collections.Generic;

public class WellNPC : MonoBehaviour, IInteractable
{
    public bool CanInteract()
    {
        return true;
    }

    public void Interact()
    {
        if (WellController.Instance == null) return;

        if (WellController.Instance.magicPanel.activeSelf)
        {
            WellController.Instance.CloseWell();
        }
        else
        {
            WellController.Instance.OpenWell(this);
        }
    }
}
