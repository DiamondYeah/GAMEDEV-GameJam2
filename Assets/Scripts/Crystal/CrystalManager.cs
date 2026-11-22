using System;
using UnityEngine;

public class CrystalManager : MonoBehaviour
{
    // One slot in the manager: a Crystal prefab plus whether it should be fake.
    [Serializable]
    public class CrystalEntry
    {
        public Crystal crystalPrefab;
        public bool isFake;
    }

    // Add prefabs here in the Inspector and tick "Is Fake" per entry.
    [SerializeField] private CrystalEntry[] crystals;
    private readonly System.Collections.Generic.List<Crystal> spawned = new System.Collections.Generic.List<Crystal>();


    void Start()
    {
        //Loops through crystal array and sets it to fake
        foreach (CrystalEntry entry in crystals)
        {
            if (entry.crystalPrefab != null)
                entry.crystalPrefab.setFake(entry.isFake);
        }

    }


    public void SpawnCrystals()
    {

    }


    public void ClearCrystals()
    {
        
    }

    //Add what makes crystal logic fake by specifying what should make it fake
    public void SetEntryFake(int index, bool value)
    {
        if (crystals == null || index < 0 || index >= crystals.Length) return;
        crystals[index].isFake = value;
        
    }

}