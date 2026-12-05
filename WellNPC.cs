using UnityEngine;
using System.Collections.Generic;

public class WellNPC : MonoBehaviour, IInteractable
{   
    public bool CanInteract()
    {
        return true;
    }

    public bool Interact()
    {
        if (WellController.Instance == null) return;

        if (WellController.Instance.wellPanel.activeSelf) ?
        {
            WellController.Instance.CloseWell();
        }
        else
        {
            WellController.Instance.OpenWell(this);
        }
    }
}
