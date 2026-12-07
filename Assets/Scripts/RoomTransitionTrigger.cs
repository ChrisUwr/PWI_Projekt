
using UnityEngine;
using Unity.Cinemachine;

[RequireComponent(typeof(Collider2D))]
public class RoomTransitionTrigger : MonoBehaviour
{
    [SerializeField] private CinemachineCamera roomCamera;

    private CinemachineCamera[] allRoomCameras;

    private void Awake()
    {
        allRoomCameras = FindObjectsByType<CinemachineCamera>(
            FindObjectsSortMode.None);
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (!col.CompareTag(Tags.Player))
            return;

        foreach (CinemachineCamera camera in allRoomCameras)
        {
            camera.Priority = camera == roomCamera ? 10 : 0;
        }
    }
}
