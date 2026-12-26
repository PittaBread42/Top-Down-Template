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
            Harm harm = harmPrefabs[i];

            if (harm != null)
            {
                harm.ID = i + 1;
                harmDictionary[harm.ID] = harm.gameObject;
            }
        }
    }

    public GameObject GetHarmPrefab(int harmID)
    {
        harmDictionary.TryGetValue(harmID, out GameObject prefab);

        if (prefab == null)
        {
            Debug.LogWarning(
                $"Attacker with ID {harmID} was not found in dictionary"
            );
        }

        return prefab;
    }

    public bool IsHarmful(GameObject obj)
    {
        Harm harm = obj.GetComponent<Harm>();

        if (harm == null)
        {
            return false;
        }

        return harmDictionary.ContainsKey(harm.ID);
    }
}
