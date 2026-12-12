using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Stare")]
    public bool canRotate = true;

    [Header("Setări Mișcare (WASD)")]
    public float moveSpeed = 8f;

    [Header("Setări Rotație (Mouse)")]
    public float mouseSensitivity = 15f;

    private float xRotation = 0f;
    private float yRotation = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;

        Vector3 startAngles = transform.localEulerAngles;
        xRotation = startAngles.x;
        yRotation = startAngles.y;
    }

    void Update()
    {
        // Rotește camera DOAR când canRotate este true (adică când NU desenezi)
        if (canRotate)
        {
            RotateWithMouse();
        }

        MoveWithWASD();
    }

    void RotateWithMouse()
    {
        if (Mouse.current == null) return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        float mouseX = mouseDelta.x * mouseSensitivity * Time.deltaTime;
        float mouseY = mouseDelta.y * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        yRotation += mouseX;

        transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);
    }

    void MoveWithWASD()
    {
        if (Keyboard.current == null) return;

        Vector3 forward = transform.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 right = transform.right;
        right.y = 0f;
        right.Normalize();

        Vector3 moveDirection = Vector3.zero;
        if (Keyboard.current.wKey.isPressed) moveDirection += forward;
        if (Keyboard.current.sKey.isPressed) moveDirection -= forward;
        if (Keyboard.current.dKey.isPressed) moveDirection += right;
        if (Keyboard.current.aKey.isPressed) moveDirection -= right;

        if (moveDirection.sqrMagnitude > 1f)
            moveDirection.Normalize();

        transform.position += moveDirection * moveSpeed * Time.deltaTime;
    }

    // Actualizează unghiurile interne după ce camera a fost repoziționată automat
    public void SyncRotationFromTransform()
    {
        Vector3 angles = transform.localEulerAngles;
        xRotation = angles.x > 180f ? angles.x - 360f : angles.x;
        yRotation = angles.y;
    }
}