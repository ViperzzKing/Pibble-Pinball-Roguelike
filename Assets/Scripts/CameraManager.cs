using System;
using Unity.Cinemachine;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [Header("References")] 
    [SerializeField] private CinemachineCamera newCamera;

    [SerializeField] private GameObject player;

    private void Start()
    {
        newCamera.GetComponent<CinemachineCamera>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            newCamera.Target.TrackingTarget = null;
        }
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            newCamera.Target.TrackingTarget = player.transform;
        }
    }
}
