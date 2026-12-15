using UnityEngine;
using UnityEngine.InputSystem;
using System.IO;
using System.Globalization;
using TMPro;

[RequireComponent(typeof(MeshRenderer))]
public class FrameDisplay : MonoBehaviour
{
    private const string ApplyPrompt = "Press E to apply";

    [Header("Setari Slot & Distanta")]
    [Min(1)]
    public int slotIndex = 1;
    public float interactDistance = 5.0f;
    public bool loadOnStart = true;
    public Sprite evaluationReference;
    [SerializeField, TextArea] private string evaluationExercise;

    [Header("Referinte UI")]
    public GameObject interactPromptUI;

    private MeshRenderer meshRenderer;
    private Transform playerTransform;
    private EvaluationFlowController evaluationFlow;
    private TextMeshPro scoreText;
    private int evaluationSlot;

    void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        evaluationSlot = slotIndex;

        if (evaluationReference == null)
        {
            string lessonPath = evaluationSlot switch
            {
                1 => "Lessons/Lesson01Lines",
                2 => "Lessons/Lesson02Ellipses",
                3 => "Lessons/Lesson03boxes",
                _ => null
            };
            if (lessonPath != null)
                evaluationReference = Resources.Load<LessonData>(lessonPath)?.diagramImage;
        }
    }

    void OnEnable()
    {
        if (evaluationReference == null)
            return;

        evaluationFlow = GetComponent<EvaluationFlowController>();
        if (evaluationFlow == null)
            evaluationFlow = gameObject.AddComponent<EvaluationFlowController>();

        if (scoreText == null)
        {
            // Text fix in lume, fara scalarea ramei.
            scoreText = new GameObject("EvaluationScore").AddComponent<TextMeshPro>();
            scoreText.transform.rotation = transform.rotation;
            Bounds bounds = meshRenderer.bounds;
            scoreText.transform.position = new Vector3(bounds.center.x, bounds.min.y - 0.3f, bounds.center.z)
                - transform.forward * 0.02f;
            scoreText.transform.SetParent(transform, true);
            scoreText.rectTransform.sizeDelta = new Vector2(4f, 0.5f);
            scoreText.fontSize = 3f;
            scoreText.fontStyle = FontStyles.Bold;
            scoreText.alignment = TextAlignmentOptions.Center;
            scoreText.color = Color.white;
        }

        scoreText.text = evaluationFlow.IsEvaluating ? "Se evalueaza..." : "";
        evaluationFlow.EvaluationCompleted += OnEvaluationCompleted;
        evaluationFlow.EvaluationFailed += OnEvaluationFailed;
    }

    void OnDisable()
    {
        if (evaluationFlow == null)
            return;

        evaluationFlow.EvaluationCompleted -= OnEvaluationCompleted;
        evaluationFlow.EvaluationFailed -= OnEvaluationFailed;
        if (scoreText != null)
            scoreText.text = "";
    }

    void Start()
    {
        playerTransform = FindAnyObjectByType<PlayerMovement>()?.transform;
        if (interactPromptUI != null)
            interactPromptUI.SetActive(false);

        if (loadOnStart && File.Exists(PaintCanvas.GetSlotPath(slotIndex)))
        {
            ApplyDrawingFromSlot(slotIndex);
        }
    }

    void Update()
    {
        bool canInteract = PaintInteractable.activePaintCanvas == null &&
            playerTransform != null && Keyboard.current != null &&
            Vector3.Distance(playerTransform.position, transform.position) <= interactDistance;

        if (interactPromptUI != null)
            interactPromptUI.SetActive(canInteract);

        if (scoreText != null && (string.IsNullOrEmpty(scoreText.text) || scoreText.text == ApplyPrompt))
            scoreText.text = canInteract ? ApplyPrompt : "";

        if (!canInteract || (evaluationFlow != null && evaluationFlow.IsEvaluating)) return;

        // Apasa E ca sa afisezi slotul asignat acestui tablou
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            PlaceDrawing();
            return;
        }

        // Rasfoieste prin toate sloturile salvate cu Sagetile Stanga / Dreapta
        if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            int maxSlot = Mathf.Max(1, PaintCanvas.GetSavedSlotsCount());
            slotIndex = (slotIndex % maxSlot) + 1;
            ApplyDrawingFromSlot(slotIndex);
        }
        if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            int maxSlot = Mathf.Max(1, PaintCanvas.GetSavedSlotsCount());
            slotIndex = (slotIndex - 2 + maxSlot) % maxSlot + 1;
            ApplyDrawingFromSlot(slotIndex);
        }
    }

    public void ApplyDrawingFromSlot(int slot)
    {
        LoadDrawingFromSlot(slot);
    }

    // Evaluam doar plasarea cu E a slotului acestei lectii.
    private void PlaceDrawing()
    {
        if (evaluationFlow != null && evaluationFlow.IsEvaluating)
            return;

        Texture2D drawing = LoadDrawingFromSlot(slotIndex);
        if (drawing == null || evaluationReference == null || slotIndex != evaluationSlot)
        {
            Debug.LogWarning($"[Evaluare] {name}: evaluare omisa. Desen incarcat: {drawing != null}; referinta: {evaluationReference != null}; slot: {slotIndex}; slot asteptat: {evaluationSlot}.", this);
            return;
        }

        scoreText.text = "Se evalueaza...";
        // PNG-ul incarcat este ARGB32; evaluatorul cere RGB24.
        var evaluationDrawing = new Texture2D(drawing.width, drawing.height, TextureFormat.RGB24, false);
        evaluationDrawing.SetPixels(drawing.GetPixels());
        evaluationDrawing.Apply();
        evaluationFlow.Evaluate(evaluationReference.texture, evaluationDrawing, evaluationExercise);
        Destroy(evaluationDrawing);
    }

    private Texture2D LoadDrawingFromSlot(int slot)
    {
        if (evaluationFlow != null && evaluationFlow.IsEvaluating)
            return null;

        if (scoreText != null)
            scoreText.text = "";
        slotIndex = Mathf.Max(1, slot);
        string path = PaintCanvas.GetSlotPath(slotIndex);

        if (!File.Exists(path))
        {
            Debug.LogWarning($"Nu exista niciun desen salvat in Slotul {slotIndex}!");
            if (scoreText != null)
                scoreText.text = "Desen indisponibil";
            return null;
        }

        Texture2D tex = null;
        try
        {
            byte[] pngBytes = File.ReadAllBytes(path);
            tex = new Texture2D(2, 2);
            if (!tex.LoadImage(pngBytes))
                throw new InvalidDataException();
        }
        catch (System.Exception)
        {
            if (tex != null)
                Destroy(tex);
            if (scoreText != null)
                scoreText.text = "Desen invalid";
            Debug.LogWarning($"Desenul din Slotul {slotIndex} nu poate fi incarcat.");
            return null;
        }

        Material mat = meshRenderer.material;
        mat.SetTexture("_BaseMap", tex);
        mat.SetColor("_BaseColor", Color.white);
        mat.mainTexture = tex;
        mat.color = Color.white;

        Debug.Log($"Tabloul {gameObject.name} afiseaza acum Slotul {slotIndex}!");
        return tex;
    }

    private void OnEvaluationCompleted(ClefEvaluator.EvaluationResult result)
    {
        scoreText.text = result.MainError switch
        {
            "inappropriate_content" => "Desen respins",
            "blank" => "Desen gol",
            "unassessable" => "Evaluare neconcludenta",
            _ => result.Score.ToString("0.0", CultureInfo.InvariantCulture) + " / 10"
        };
    }

    private void OnEvaluationFailed(string error)
    {
        // Nu afisam detalii despre configurare sau credentiale.
        scoreText.text = "Evaluarea a esuat";
    }
}
