using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Player Camera Settings")]
    [SerializeField]
    [Tooltip("Script that contains pitch and yaw for camera position and rotation")]
    private PlayerLook playerLook;
    [SerializeField]
    [Tooltip("Determines offset from player's position")]
    private Vector3 offset;

    // Type of Update that is called after Update(), used for camera movement
    private void LateUpdate()
    {
        transform.position = playerLook.transform.position + offset; // Set the transform position to the player's position plus the offset
        transform.localRotation = Quaternion.Euler(playerLook.pitch, playerLook.yaw, 0f); // Set camera's rotation based on Player Look pitch and yaw
    }
}
