using UnityEngine;
using UnityEngine.InputSystem;

public class PaintInteractable : MonoBehaviour
{
    [Header("Setări Interacțiune")]
    [Tooltip("Distanța maximă de la care poți apăsa F pentru a începe")]
    public float interactDistance = 3.5f;

    [Tooltip("Distanța la care se așază camera perpendicular în fața Quad-ului")]
    public float viewDistance = 2.0f;

    [Header("Referințe UI & Scripturi")]
    public GameObject paintMenuUI;
    public GameObject interactPromptUI;
    public CameraController cameraController;

    private PaintCanvas paintCanvas;
    private Camera mainCam;
    private bool isDrawingMode = false;

    void Start()
    {
        paintCanvas = GetComponent<PaintCanvas>();
        mainCam = Camera.main;

        if (cameraController == null && mainCam != null)
            cameraController = mainCam.GetComponent<CameraController>();

        if (paintMenuUI != null) paintMenuUI.SetActive(false);
        if (interactPromptUI != null) interactPromptUI.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current == null) return;
        if (mainCam == null) mainCam = Camera.main;

        float distance = Vector3.Distance(mainCam.transform.position, transform.position);
        bool isNear = distance <= interactDistance;

        if (interactPromptUI != null)
        {
            interactPromptUI.SetActive(isNear && !isDrawingMode);
        }

        if (isDrawingMode)
        {
            // Iese automat dacă te îndepărtezi cu WASD la peste 2x distanța
            if (distance > interactDistance * 2f)
            {
                ToggleDrawingMode(false);
                return;
            }

            if (Keyboard.current.fKey.wasPressedThisFrame || Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                ToggleDrawingMode(false);
            }
        }
        else
        {
            if (isNear && Keyboard.current.fKey.wasPressedThisFrame)
            {
                ToggleDrawingMode(true);
            }
        }
    }

    public void ToggleDrawingMode(bool active)
    {
        isDrawingMode = active;

        if (paintMenuUI != null)
            paintMenuUI.SetActive(isDrawingMode);

        if (interactPromptUI != null && isDrawingMode)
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
            // 1. Mută camera exact în fața Quad-ului și o orientează perpendicular pe el
            AlignCameraPerpendicularToQuad();

            // 2. Deblochează cursorul și îl pune în centrul ecranului (mijlocul Quad-ului)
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
        if (mainCam == null) return;

        // Fața vizibilă a unui Quad în Unity este spre -transform.forward
        Vector3 targetPosition = transform.position - (transform.forward * viewDistance);
        Quaternion targetRotation = Quaternion.LookRotation(transform.forward, Vector3.up);

        mainCam.transform.position = targetPosition;
        mainCam.transform.rotation = targetRotation;

        // Sincronizează unghiurile în CameraController ca să nu sară camera când ieși din desen
        if (cameraController != null)
        {
            cameraController.SyncRotationFromTransform();
        }
    }

    void CenterCursorOnQuad()
    {
        if (Mouse.current == null || mainCam == null) return;

        Vector3 screenCenterOfQuad = mainCam.WorldToScreenPoint(transform.position);
        if (screenCenterOfQuad.z > 0f)
        {
            Mouse.current.WarpCursorPosition(new Vector2(screenCenterOfQuad.x, screenCenterOfQuad.y));
        }
    }
}