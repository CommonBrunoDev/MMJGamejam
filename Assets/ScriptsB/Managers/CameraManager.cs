using System;
using Unity.Cinemachine;
using UnityEngine;

public class CameraManager : Singleton<CameraManager>
{
    [SerializeField] private CinemachineCamera playerCamera;
    [HideInInspector] public CinemachineCamera activeCamera;

    private void Start()
    {
        playerCamera = playerController.Instance.cam;
        playerCamera.Priority = 20;
        activeCamera = playerCamera;
    }

    public void SwitchToCamera(CinemachineCamera newCam)
    {
        activeCamera = newCam;
        activeCamera.Priority = 20;
        playerCamera.Priority = 10;
    }
    
    public void SwitchBackCamera()
    {
        if (activeCamera != playerCamera)
        {
            activeCamera.Priority = 10;
            playerCamera.Priority = 20;
            activeCamera = playerCamera;
        }
    }
}
