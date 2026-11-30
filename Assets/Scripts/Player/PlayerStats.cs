using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Scriptable Objects/PlayerStats")]
public class PlayerStats : ScriptableObject
{
    [Header("Player Health")]
    public float health;
    public bool isVulnerable;

    [Space(14)]
    [Header("Player Horizontal Movement Settings")]
    public float baseSpeedMultipler;
    public float maxVelocity;

    [Space(14)]
    [Header("Player Sprint Settings")]
    public float sprintSpeedMultiplier;
    public float sprintSpeedStamina;
    public float sprintStaminaDrain;
    public float sprintStaminaGain;


    [HideInInspector]
    public float movementSpeedMultiplier = 0f;
    [HideInInspector]
    public float currentSpeed = 0f;
}
