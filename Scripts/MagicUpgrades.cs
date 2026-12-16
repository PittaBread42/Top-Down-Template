using UnityEngine;

public class MagicUpgrades : MonoBehaviour
{
    public int fireLevel = 0;
    public int iceLevel = 0;
    public int arborLevel = 0;
    public int terraLevel = 0;
    public int tormentLevel = 0;

    void Start()
    {
        Completed completedComponent = GetComponent<Completed>(); 
    }
    
    private void FireUpgrades()
    {
        if (fireLevel == 1)
        {
            if(completedComponent.magicLevel == 1)
            {
                IsCompleted = true;
            }
        }
        else if (fireLevel == 2)       
        {  
            if(completedComponent.magicLevel == 2)
            {
                IsCompleted = true;
            }
        }
        else if (fireLevel == 3)
        {
            if(completedComponent.magicLevel == 3)
            {
                IsCompleted = true;
            }
        }
    }

    private void IceUpgrades()
    {
        if (iceLevel == 1)
        {
            if(completedComponent.magicLevel == 1)
            {
                IsCompleted = true;
            }
        }
        else if (iceLevel == 2)
        {
            if(completedComponent.magicLevel == 2)
            {
                IsCompleted = true;
            }
        }
        else if (iceLevel == 3)
        {
            if(completedComponent.magicLevel == 3)
            {
                IsCompleted = true;
            }
        }
    }

    private void ArborUpgrades()
    {
        if (arborLevel == 1)
        {
            if(completedComponent.magicLevel == 1)
            {
                IsCompleted = true;
            }
        }
        else if (arborLevel == 2)
        {
            if(completedComponent.magicLevel == 2)
            {
                IsCompleted = true;
            }
        }
        else if (arborLevel == 3)
        {
            if(completedComponent.magicLevel == 3)
            {
                IsCompleted = true;
            }
        }
    }

    private void TerraUpgrades()
    {
        if (terraLevel == 1)
        {
            if(completedComponent.magicLevel == 1)
            {
                IsCompleted = true;
            }
        }
        else if (terraLevel == 2)
        {
            if(completedComponent.magicLevel == 2)
            {
                IsCompleted = true;
            }
        }
        else if (terraLevel == 3)
        {
            if(completedComponent.magicLevel == 3)
            {
                IsCompleted = true;
            }
        }
    }

    private void TormentUpgrades()
    {
        if (tormentLevel == 1)
        {
            if(completedComponent.magicLevel == 1)
            {
                IsCompleted = true;
            }
        }
        else if (tormentLevel == 2)
        {
            if(completedComponent.magicLevel == 2)
            {
                IsCompleted = true;
            }
        }
        else if (tormentLevel == 3)
        {
            if(completedComponent.magicLevel == 3)
            {
                IsCompleted = true;
            }
        }
    }
}
