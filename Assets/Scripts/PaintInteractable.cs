using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PaintInteractable : MonoBehaviour
{
    [Header("Setări Scenă Lecție & Quad")]
    public string lessonSceneName = "LessonScene"; // Numele exact al scenei cu lecția
    public string quadID = "Quad1";                // Pune un ID unic pe fiecare Quad (ex: Quad1, Quad2, Quad3)

    [Header("Setări Interacțiune")]
    public float interactDistance = 3.5f;
    public float viewDistance = 2.0f;

    [Header("Referințe (Trage Canvas-ul acestui Quad)")]
    public Canvas assignedCanvas;                  // Trage Canvas, Canvas (1) sau Canvas (2)
    public PaintCanvas paintCanvas;                // Se ia automat de pe acest Quad
    public CameraController cameraController;

    [Header("Numele Copiilor din Canvas")]
    public string colorWheelChildName = "ColorWheel";
    public string pressFChildName = "Start Painting";

    private GameObject colorWheelUI;
    private GameObject pressFTextUI;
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

        // Cautam automat ColorWheel si Start Painting in interiorul Canvas-ului asignat
        if (assignedCanvas != null)
        {
            Transform cw = assignedCanvas.transform.Find(colorWheelChildName);
            if (cw != null) colorWheelUI = cw.gameObject;

            Transform pf = assignedCanvas.transform.Find(pressFChildName);
            if (pf != null) pressFTextUI = pf.gameObject;
        }

        if (colorWheelUI != null)
            colorWheelUI.SetActive(false);

        if (pressFTextUI != null)
            pressFTextUI.SetActive(false);

        // Daca ne-am intors din scena de lectie apasand "Draw" pentru ACEST Quad, intram direct in desenat
        if (SceneFlowManager.startDrawingOnLoad && SceneFlowManager.targetQuadID == quadID)
        {
            SceneFlowManager.startDrawingOnLoad = false;
            StartCoroutine(EnterDrawingModeDelayed());
        }
    }

    IEnumerator EnterDrawingModeDelayed()
    {
        yield return null; // Asteapta 1 frame ca CameraController sa termine initializarea
        ToggleDrawingMode(true);
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        if (mainCam == null) mainCam = Camera.main;
        if (mainCam == null) return;

        // Daca suntem deja in modul de desenat pe acest Quad, F sau Escape ies din desenat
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

        // Cand ne plimbam: afisam "Start Painting" cand suntem langa acest Quad
        float dist = Vector3.Distance(mainCam.transform.position, transform.position);
        bool isNear = dist <= interactDistance;

        if (pressFTextUI != null)
            pressFTextUI.SetActive(isNear);

        // La apasarea tastei F deschidem scena de lectie pentru acest Quad
        if (isNear && Keyboard.current.fKey.wasPressedThisFrame)
        {
            SceneFlowManager.OpenLessonScene(lessonSceneName, quadID);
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

        if (colorWheelUI != null)
            colorWheelUI.SetActive(isDrawingMode);

        if (pressFTextUI != null)
            pressFTextUI.SetActive(false);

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
