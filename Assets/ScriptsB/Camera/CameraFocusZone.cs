using System;
using Unity.Cinemachine;
using UnityEngine;

public class CameraFocusZone : MonoBehaviour
{
    [SerializeField] private CinemachineCamera zoneCam;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player") { CameraManager.Instance.SwitchToCamera(zoneCam); }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Player") { CameraManager.Instance.SwitchBackCamera(); }
    }
}
