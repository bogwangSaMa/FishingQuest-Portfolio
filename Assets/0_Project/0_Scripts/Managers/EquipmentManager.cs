using System.Collections.Generic;
using UnityEngine;

public class EquipmentManager : MonoBehaviour
{
    public static EquipmentManager Instance;

    private Dictionary<string, RodSO> rodDict = new();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            foreach (var rod in Resources.LoadAll<RodSO>("Equipments/Rods"))
                rodDict[rod.id] = rod;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public RodSO GetRod(string id) => rodDict.TryGetValue(id, out var rod) ? rod : null;
}
