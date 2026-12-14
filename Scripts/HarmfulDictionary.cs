using UnityEngine;
using System.Collections.Generic;

public class HarmfulDictionary : MonoBehaviour
{
    public List<Harm> harmPrefabs;
    private Dictionary<int, GameObject> harmDictionary;

    private void Awake()
    {
        harmDictionary = new Dictionary<int, GameObject>();

        for (int i = 0; i < harmPrefabs.Count; i++)
        {
            if (harmPrefabs[i] != null)
            {
                harmPrefabs[i].ID = i + 1; 
            }
        }

        foreach (Harm harm in harmPrefabs)
        {
            harmDictionary[harm.ID] = harm.gameObject;
        }
    }

    public GameObject GetHarmPrefab(int harmID)
    {
        harmDictionary.TryGetValue(harmID, out GameObject prefab);
        if (prefab == null)
        {
            Debug.LogWarning($"Attacker with Id {harmID} was not found in dictionary");
        }
        return prefab;
    }
}
