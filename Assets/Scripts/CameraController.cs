using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Setări Mișcare (WASD)")]
    public float moveSpeed = 8f;

    [Header("Setări Rotație (Mouse)")]
    public float mouseSensitivity = 15f;

    private float xRotation = 0f;
    private float yRotation = 0f;

    void Start()
    {
        // Blochează cursorul în centrul ecranului și îl ascunde
        Cursor.lockState = CursorLockMode.Locked;

        // Preia unghiurile inițiale ale camerei din scenă
        Vector3 startAngles = transform.localEulerAngles;
        xRotation = startAngles.x;
        yRotation = startAngles.y;
    }

    void Update()
    {
        RotateWithMouse();
        MoveWithWASD();
    }

    void RotateWithMouse()
    {
        if (Mouse.current == null) return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        float mouseX = mouseDelta.x * mouseSensitivity / 3 * Time.deltaTime;
        float mouseY = mouseDelta.y * mouseSensitivity / 3 * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        yRotation += mouseX;

        transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);
    }

    void MoveWithWASD()
    {
        if (Keyboard.current == null) return;

        // Calculează direcțiile față și dreapta strict pe orizontală (ignorând privitul sus/jos)
        Vector3 forward = transform.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 right = transform.right;
        right.y = 0f;
        right.Normalize();

        // Citește tastele W, A, S, D
        Vector3 moveDirection = Vector3.zero;
        if (Keyboard.current.wKey.isPressed) moveDirection += forward;
        if (Keyboard.current.sKey.isPressed) moveDirection -= forward;
        if (Keyboard.current.dKey.isPressed) moveDirection += right;
        if (Keyboard.current.aKey.isPressed) moveDirection -= right;

        // Normalizează ca să nu se miște mai repede pe diagonală
        if (moveDirection.sqrMagnitude > 1f)
            moveDirection.Normalize();

        transform.position += moveDirection * moveSpeed * Time.deltaTime;
    }
}