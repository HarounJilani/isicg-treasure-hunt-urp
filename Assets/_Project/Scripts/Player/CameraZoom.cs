using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine; 

public class CameraZoom : MonoBehaviour
{
    public float minDistance = 3.5f;
    public float maxDistance = 10f;
    public float zoomSpeed = 2f;
    public float smoothSpeed = 10f;

    private CinemachineThirdPersonFollow follow;
    private float targetDistance;

    void Start()
    {
        follow = GetComponent<CinemachineThirdPersonFollow>();

        if (follow != null)
            targetDistance = follow.CameraDistance;
    }

    void Update()
    {
        if (follow == null || Mouse.current == null) return;

        float scroll = Mouse.current.scroll.ReadValue().y;
        if (scroll != 0f)
        {
            targetDistance -= Mathf.Sign(scroll) * zoomSpeed;
            targetDistance = Mathf.Clamp(targetDistance, minDistance, maxDistance);
        }

        follow.CameraDistance = Mathf.Lerp(follow.CameraDistance, targetDistance, Time.deltaTime * smoothSpeed);
    }
}