using System;
using Unity.Cinemachine;
using UnityEngine;

public class CameraFocusZone : MonoBehaviour
{
    private CinemachineCamera zoneCam;

    private void Start()
    {
        zoneCam =  GetComponent<CinemachineCamera>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player") { CameraManager.Instance.SwitchToCamera(zoneCam); }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Player") { CameraManager.Instance.SwitchBackCamera(); }
    }
}
