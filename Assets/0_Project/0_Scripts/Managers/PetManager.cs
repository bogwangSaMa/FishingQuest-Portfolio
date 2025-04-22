using System.Collections.Generic;
using UnityEngine;

public class PetManager : MonoBehaviour
{
    public static PetManager Instance { get; private set; }

    private Dictionary<string, PetSO> petDict = new();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadAllPets();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void LoadAllPets()
    {
        PetSO[] pets = Resources.LoadAll<PetSO>("Pets"); // Resources/Pets 폴더 기준
        foreach (var pet in pets)
        {
            if (!petDict.ContainsKey(pet.id))
                petDict[pet.id] = pet;
            else
                Debug.LogWarning($"[PetManager] 중복된 펫 ID 발견: {pet.id}");
        }

        Debug.Log($"[PetManager] 총 {petDict.Count}개의 펫 로드 완료");
    }

    public PetSO GetPetById(string id)
    {
        petDict.TryGetValue(id, out var pet);
        return pet;
    }

    public List<PetSO> GetAllPets()
    {
        return new List<PetSO>(petDict.Values);
    }
}
