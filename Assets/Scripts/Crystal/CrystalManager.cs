using JetBrains.Annotations;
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
    [SerializeField]
    private CrystalEntry[] crystals;

    [SerializeField]
    [Tooltip("Tag attached to crystal prefab")]
    private string crystalTag;

    private readonly System.Collections.Generic.List<Crystal> spawned = new System.Collections.Generic.List<Crystal>();

    public static int crystalCount;
    public static int crystalConsumed;


    // Sets the valye for crystalConsumed and crystalCount to 0 when the game starts
    private void Awake()
    {
        crystalConsumed = 0;
        crystalCount = 0;
    }

    // Add events to be observed when active
    private void OnEnable()
    {
        EventManager.CollectedCrystal += HandleCollectedCrystal;
    }

    // Disable events when disabled or destroyed as common pracitce for events
    private void OnDisable()
    {
        EventManager.CollectedCrystal -= HandleCollectedCrystal;
    }

    void Start()
    {
        //Loops through crystal array and sets it to fake
        foreach (CrystalEntry entry in crystals)
        {
            if (entry.crystalPrefab != null)
                entry.crystalPrefab.setFake(entry.isFake);
        }

        // Get the crystal count and call event manager to tell crystal UI to update its display
        crystalCount = GameObject.FindGameObjectsWithTag(crystalTag).Length;
        EventManager.RaiseUpdatedCrystalCount(crystalCount);

    }

    // Method handles collected crystal by decrementing crystal and calling event manager to update crystal display in monitor
    private void HandleCollectedCrystal()
    {

        crystalCount--;
        crystalConsumed++;
            
        // Raise Event once all crystals have been collected
        if(crystalCount == 0)
        {
            EventManager.RaiseCollectedAllCrystals();
        }

        EventManager.RaiseUpdatedCrystalCount(crystalCount);
    }

    //Add what makes crystal logic fake by specifying what should make it fake
    public void SetEntryFake(int index, bool value)
    {
        if (crystals == null || index < 0 || index >= crystals.Length) return;
        crystals[index].isFake = value;

    }


    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    // Reset static variables when the game is reloaded in the editor
    private static void ResetStatics()
    {
        crystalConsumed = 0;
        crystalCount = 0;
    }
}