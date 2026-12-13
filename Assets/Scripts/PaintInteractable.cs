
using UnityEngine;
using UnityEngine.InputSystem;

public class PaintInteractable : MonoBehaviour
{
    [Header("Setari Interactiune")]
    public float interactDistance = 3.5f;
    public float viewDistance = 2.0f;

    [Header("Referinte UI & Scripturi")]
    public GameObject paintMenuUI;
    public GameObject interactPromptUI;
    public CameraController cameraController;

    private PaintCanvas paintCanvas;
    private Camera mainCam;
    private bool isDrawingMode = false;

    public static PaintCanvas activePaintCanvas;

    void Start()
    {
        paintCanvas = GetComponent<PaintCanvas>();
        mainCam = Camera.main;

        if (cameraController == null && mainCam != null)
            cameraController = mainCam.GetComponent<CameraController>();

        if (paintMenuUI != null)
            paintMenuUI.SetActive(false);

        if (interactPromptUI != null)
            interactPromptUI.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (mainCam == null)
            mainCam = Camera.main;

        if (mainCam == null)
            return;

        // Daca desenam deja, pastram interactiunea cu tabla curenta
        if (isDrawingMode)
        {
            float distance = Vector3.Distance(
                mainCam.transform.position,
                transform.position
            );

            if (distance > interactDistance * 2f)
            {
                ToggleDrawingMode(false);
                return;
            }

            if (Keyboard.current.fKey.wasPressedThisFrame ||
                Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                ToggleDrawingMode(false);
            }

            return;
        }

        // Gaseste cel mai apropiat Quad
        PaintInteractable nearestQuad = null;
        float nearestDistance = float.MaxValue;

        PaintInteractable[] allQuads =
            FindObjectsOfType<PaintInteractable>();

        foreach (PaintInteractable quad in allQuads)
        {
            if (quad.isDrawingMode)
                continue;

            float distance = Vector3.Distance(
                mainCam.transform.position,
                quad.transform.position
            );

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestQuad = quad;
            }
        }

        // Doar cel mai apropiat Quad poate afisa promptul
        bool isNearest = nearestQuad == this;
        bool isNear = isNearest && nearestDistance <= interactDistance;

        if (interactPromptUI != null)
            interactPromptUI.SetActive(isNear);

        // Apasa F pentru a desena pe cel mai apropiat Quad
        if (isNear && Keyboard.current.fKey.wasPressedThisFrame)
        {
            nearestQuad.ToggleDrawingMode(true);
        }
    }

    public void ToggleDrawingMode(bool active)
    {
        isDrawingMode = active;

        if (active)
        {
            activePaintCanvas = paintCanvas;
        }
        else if (activePaintCanvas == paintCanvas)
        {
            activePaintCanvas = null;
        }

        if (paintMenuUI != null)
            paintMenuUI.SetActive(isDrawingMode);

        if (interactPromptUI != null)
            interactPromptUI.SetActive(false);

        if (paintCanvas != null)
        {
            paintCanvas.canDraw = isDrawingMode;
            paintCanvas.SetBoardVisible(isDrawingMode);
        }

        if (cameraController != null)
            cameraController.canRotate = !isDrawingMode;

        if (isDrawingMode)
        {
            AlignCameraPerpendicularToQuad();

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            CenterCursorOnQuad();
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void AlignCameraPerpendicularToQuad()
    {
        if (mainCam == null)
            return;

        Vector3 targetPosition =
            transform.position - (transform.forward * viewDistance);

        Quaternion targetRotation =
            Quaternion.LookRotation(transform.forward, Vector3.up);

        mainCam.transform.position = targetPosition;
        mainCam.transform.rotation = targetRotation;

        if (cameraController != null)
            cameraController.SyncRotationFromTransform();
    }

    void CenterCursorOnQuad()
    {
        if (Mouse.current == null || mainCam == null)
            return;

        Vector3 screenCenterOfQuad =
            mainCam.WorldToScreenPoint(transform.position);

        if (screenCenterOfQuad.z > 0f)
        {
            Mouse.current.WarpCursorPosition(
                new Vector2(screenCenterOfQuad.x, screenCenterOfQuad.y)
            );
        }
    }
}
