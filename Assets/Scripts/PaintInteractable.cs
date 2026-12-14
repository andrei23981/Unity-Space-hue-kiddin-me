using UnityEngine;
using UnityEngine.InputSystem;

public class PaintInteractable : MonoBehaviour
{
    [Header("Setari Scena & Interactiune")]
    public string lessonSceneName = "LessonScene"; // Numele exact al scenei cu canvasul
    public float interactDistance = 3.5f;
    public float viewDistance = 2.0f;

    [Header("Referinte UI & Scripturi")]
    public PaintCanvas paintCanvas;
    public GameObject paintMenuUI;
    public GameObject interactPromptUI;
    public CameraController cameraController;

    private Camera mainCam;
    private bool isDrawingMode = false;

    public static PaintCanvas activePaintCanvas;

    void Start()
    {
        if (paintCanvas == null)
            paintCanvas = GetComponent<PaintCanvas>();

        mainCam = Camera.main;

        if (cameraController == null && mainCam != null)
            cameraController = mainCam.GetComponent<CameraController>();

        if (paintMenuUI != null)
            paintMenuUI.SetActive(false);

        if (interactPromptUI != null)
            interactPromptUI.SetActive(false);

        if (SceneFlowManager.startDrawingOnLoad)
        {
            SceneFlowManager.startDrawingOnLoad = false;
            StartCoroutine(EnterDrawingModeDelayed());
        }
    }

    System.Collections.IEnumerator EnterDrawingModeDelayed()
    {
        yield return null; // Asteapta 1 frame ca CameraController sa termine initializarea
        ToggleDrawingMode(true);
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        if (mainCam == null) mainCam = Camera.main;
        if (mainCam == null) return;

        // Daca desenam deja pe Quad, F sau Escape ies din modul de desenat
        if (isDrawingMode)
        {
            float distance = Vector3.Distance(mainCam.transform.position, transform.position);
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

        // Cand nu desenam si suntem langa Quad, apasarea tastei F deschide scena cu instructiuni
        float dist = Vector3.Distance(mainCam.transform.position, transform.position);
        bool isNear = dist <= interactDistance;

        if (interactPromptUI != null)
            interactPromptUI.SetActive(isNear);

        if (isNear && Keyboard.current.fKey.wasPressedThisFrame)
        {
            SceneFlowManager.OpenLessonScene(lessonSceneName);
        }
    }

    public void ToggleDrawingMode(bool active)
    {
        if (!active && isDrawingMode && paintCanvas != null)
            paintCanvas.SaveDrawing();

        isDrawingMode = active;

        if (active)
            activePaintCanvas = paintCanvas;
        else if (activePaintCanvas == paintCanvas)
            activePaintCanvas = null;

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
            AlignCameraToQuad();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void AlignCameraToQuad()
    {
        if (mainCam == null) return;

        Vector3 targetPosition = transform.position - (transform.forward * viewDistance);
        Quaternion targetRotation = Quaternion.LookRotation(transform.forward, Vector3.up);

        mainCam.transform.position = targetPosition;
        mainCam.transform.rotation = targetRotation;

        if (cameraController != null)
            cameraController.SyncRotationFromTransform();
    }
}
