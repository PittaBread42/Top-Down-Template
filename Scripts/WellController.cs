using UnityEngine;
using TMPro;

public class WellController : MonoBehaviour
{
    public static WellController Instance;

    [Header("UI")]
    public GameObject magicPanel;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        magicPanel.SetActive(false);
    }

    public void OpenWell(WellNPC well)
    {
        magicPanel.SetActive(true);
        PauseController.SetPause(true);
 
    }

    public void CloseWell()
    {
        magicPanel.SetActive(false);
        PauseController.SetPause(false);
    }
}
