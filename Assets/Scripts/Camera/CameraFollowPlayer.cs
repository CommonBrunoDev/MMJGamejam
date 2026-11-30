using System;
using System.Collections;
using UnityEngine;

public class CameraFollowPlayer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform _playerTransform;
    
    [Header("Flip rotation vars")]
    [SerializeField] private float _flipSpeed = 0.5f;
    
    private Coroutine _flipRoutine;
    
    private GameObject _player;
    
    private bool facingRight = true;

    private void Awake()
    {
        _player = _playerTransform.gameObject; //.GetComponent<Player>();

        //facingRight = _player.IsFacingRight;
    }

    private void Update()
    {
        transform.position = _playerTransform.position;
    }

    public void StartCameraFlip()
    {
        _flipRoutine = StartCoroutine(FlipLerp());
    }

    private IEnumerator FlipLerp()
    {
        float startRot = transform.localEulerAngles.y;
        float endRotAmount = SetEndRotation();
        float rot = 0f;
        
        float time = 0f;
        while (time < _flipSpeed)
        {
            time += Time.deltaTime;
            rot = Mathf.Lerp(startRot, endRotAmount, time / _flipSpeed);
            transform.rotation = Quaternion.Euler(0f, rot, 0f);
            
            yield return null;
        }
    }

    private float SetEndRotation()
    {
        facingRight = !facingRight;
        return facingRight ? 180f : 0f;
    }
}
