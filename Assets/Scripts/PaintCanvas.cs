using UnityEngine;
using UnityEngine.InputSystem;
using System.IO;

[RequireComponent(typeof(Renderer))]
public class PaintCanvas : MonoBehaviour
{
    [Header("Stare Activare & Sloturi")]
    public bool canDraw = false;
    [Min(1)]
    public int currentSlot = 1;
    [Min(1)]
    public int totalSlots = 5;

    [Header("Setări Pânză (Rezoluție)")]
    public int textureWidth = 1024;
    public int textureHeight = 1024;
    public Color backgroundColor = Color.white;

    [Header("Paletă de Culori (Tastele 1-5 sau UI)")]
    public Color[] colorPalette = new Color[]
    {
        Color.black,
        Color.red,
        Color.blue,
        Color.green,
        Color.yellow
    };

    [Header("Setări Pensulă")]
    public Color brushColor = Color.black;
    [Range(1, 50)]
    public int brushSize = 8;

    private Texture2D texture;
    private Camera mainCamera;
    private Vector2? lastUV = null;
    private bool isErasing = false;

    private MeshRenderer meshRenderer;
    private Collider meshCollider;

    void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        meshCollider = GetComponent<Collider>();
    }

    void Start()
    {
        mainCamera = Camera.main;

        // Detectam automat daca exista deja mai multe sloturi salvate pe disc
        int existingCount = GetSavedSlotsCount();
        if (existingCount > totalSlots)
            totalSlots = existingCount;

        texture = new Texture2D(textureWidth, textureHeight, TextureFormat.RGB24, false);
        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;

        Material mat = meshRenderer.material;
        mat.mainTexture = texture;
        if (mat.HasProperty("_BaseMap"))
            mat.SetTexture("_BaseMap", texture);

        mat.color = Color.white;
        if (mat.HasProperty("_BaseColor"))
            mat.SetColor("_BaseColor", Color.white);

        ClearCanvas();
        SetBoardVisible(false);
    }

    void Update()
    {
        if (!canDraw || Mouse.current == null) return;

        HandleShortcuts();

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            SaveDrawing();
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            lastUV = null;
        }

        if (Mouse.current.leftButton.isPressed)
        {
            TryDrawAtMousePosition();
        }
        else if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            lastUV = null;
        }
    }

    void HandleShortcuts()
    {
        if (Keyboard.current == null) return;

        // Culori (1-5)
        if (Keyboard.current.digit1Key.wasPressedThisFrame) SelectColorByIndex(0);
        if (Keyboard.current.digit2Key.wasPressedThisFrame) SelectColorByIndex(1);
        if (Keyboard.current.digit3Key.wasPressedThisFrame) SelectColorByIndex(2);
        if (Keyboard.current.digit4Key.wasPressedThisFrame) SelectColorByIndex(3);
        if (Keyboard.current.digit5Key.wasPressedThisFrame) SelectColorByIndex(4);

        // Guma & Stergere
        if (Keyboard.current.rKey.wasPressedThisFrame) EnableEraser();
        if (Keyboard.current.cKey.wasPressedThisFrame) ClearCanvas();

        // Navigare prin sloturi (Sageti Sus/Jos sau N pentru slot nou)
        if (Keyboard.current.upArrowKey.wasPressedThisFrame) NextSlot();
        if (Keyboard.current.downArrowKey.wasPressedThisFrame) PreviousSlot();
        if (Keyboard.current.nKey.wasPressedThisFrame) CreateNewSlot();
    }

    public void SetBoardVisible(bool visible)
    {
        if (meshRenderer != null) meshRenderer.enabled = visible;
        if (meshCollider != null) meshCollider.enabled = visible;
    }

    void TryDrawAtMousePosition()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        if (mainCamera == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = mainCamera.ScreenPointToRay(mousePos);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.collider.gameObject == gameObject)
            {
                Vector2 currentUV = hit.textureCoord;

                if (lastUV.HasValue)
                    DrawLine(lastUV.Value, currentUV);
                else
                    DrawCircle((int)(currentUV.x * textureWidth), (int)(currentUV.y * textureHeight));

                texture.Apply();
                lastUV = currentUV;
            }
            else
            {
                lastUV = null;
            }
        }
        else
        {
            lastUV = null;
        }
    }

    void DrawLine(Vector2 uvStart, Vector2 uvEnd)
    {
        int x0 = (int)(uvStart.x * textureWidth);
        int y0 = (int)(uvStart.y * textureHeight);
        int x1 = (int)(uvEnd.x * textureWidth);
        int y1 = (int)(uvEnd.y * textureHeight);

        float distance = Vector2.Distance(new Vector2(x0, y0), new Vector2(x1, y1));
        int steps = Mathf.Max(1, Mathf.CeilToInt(distance));

        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps;
            int x = Mathf.RoundToInt(Mathf.Lerp(x0, x1, t));
            int y = Mathf.RoundToInt(Mathf.Lerp(y0, y1, t));
            DrawCircle(x, y);
        }
    }

    void DrawCircle(int centerX, int centerY)
    {
        Color activeColor = isErasing ? backgroundColor : brushColor;
        int rSquared = brushSize * brushSize;

        for (int x = centerX - brushSize; x <= centerX + brushSize; x++)
        {
            if (x < 0 || x >= textureWidth) continue;

            for (int y = centerY - brushSize; y <= centerY + brushSize; y++)
            {
                if (y < 0 || y >= textureHeight) continue;

                int dx = x - centerX;
                int dy = y - centerY;
                if (dx * dx + dy * dy <= rSquared)
                {
                    texture.SetPixel(x, y, activeColor);
                }
            }
        }
    }

    // --- Metode publice pentru UI & Gestionare Sloturi Dinamice ---

    public void SelectSlot(int slot)
    {
        if (slot < 1) slot = 1;
        if (slot > totalSlots) totalSlots = slot;

        currentSlot = slot;
        Debug.Log($"Slot activ: {currentSlot} / {totalSlots}");
    }

    public void NextSlot()
    {
        int next = currentSlot + 1;
        if (next > totalSlots) next = 1;
        SelectSlot(next);
    }

    public void PreviousSlot()
    {
        int prev = currentSlot - 1;
        if (prev < 1) prev = totalSlots;
        SelectSlot(prev);
    }

    // Adauga un slot nou (poti lega aceasta metoda la un buton "+" din UI)
    public void CreateNewSlot()
    {
        totalSlots++;
        currentSlot = totalSlots;
        ClearCanvas();
        Debug.Log($"Slot nou creat! Esti acum pe Slotul {currentSlot} (Total: {totalSlots})");
    }

    public void LoadSlotIntoCanvas(int slot)
    {
        SelectSlot(slot);
        string path = GetSlotPath(currentSlot);

        if (!File.Exists(path))
        {
            ClearCanvas();
            Debug.Log($"Slotul {currentSlot} este gol (panza curatata).");
            return;
        }

        byte[] pngBytes = File.ReadAllBytes(path);
        texture.LoadImage(pngBytes);
        texture.Apply();
        Debug.Log($"Incarcat Slot {currentSlot} pe panza!");
    }

    public static string GetSlotPath(int slot)
    {
        int safeSlot = Mathf.Max(1, slot);
        return Path.Combine(Application.persistentDataPath, $"desen_slot_{safeSlot}.png");
    }

    public static int GetSavedSlotsCount()
    {
        if (!Directory.Exists(Application.persistentDataPath))
            return 0;

        string[] files = Directory.GetFiles(Application.persistentDataPath, "desen_slot_*.png");
        int maxIndex = 0;

        foreach (string file in files)
        {
            string fileName = Path.GetFileNameWithoutExtension(file); // ex: desen_slot_4
            string numberPart = fileName.Replace("desen_slot_", "");
            if (int.TryParse(numberPart, out int idx) && idx > maxIndex)
                maxIndex = idx;
        }

        return maxIndex;
    }

    // --- Metode publice pentru pensula ---

    public void SelectColorByIndex(int index)
    {
        if (colorPalette != null && index >= 0 && index < colorPalette.Length)
        {
            isErasing = false;
            brushColor = colorPalette[index];
        }
    }

    public void SetBrushColor(Color newColor)
    {
        isErasing = false;
        brushColor = newColor;
    }

    public void EnableEraser()
    {
        isErasing = true;
    }

    public void SetBrushSize(float newSize)
    {
        brushSize = Mathf.RoundToInt(newSize);
    }

    public void ClearCanvas()
    {
        if (texture == null) return;

        Color[] pixels = new Color[textureWidth * textureHeight];
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = backgroundColor;
        }
        texture.SetPixels(pixels);
        texture.Apply();
    }

    public void SaveDrawing()
    {
        if (texture == null) return;

        Texture2D saved = new Texture2D(textureWidth, textureHeight, TextureFormat.RGB24, false);
        saved.SetPixels(texture.GetPixels());
        saved.Apply();

        byte[] imageBytes = saved.EncodeToPNG();
        Destroy(saved);

        string path = GetSlotPath(currentSlot);
        File.WriteAllBytes(path, imageBytes);

        Debug.Log($"Desen salvat in SLOT {currentSlot} la: {path}");
    }
}