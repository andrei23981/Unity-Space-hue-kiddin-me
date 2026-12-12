using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Renderer))]
public class PaintCanvas : MonoBehaviour
{
    [Header("Stare Activare")]
    public bool canDraw = false;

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

        texture = new Texture2D(textureWidth, textureHeight, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Bilinear;

        meshRenderer.material.mainTexture = texture;
        ClearCanvas();

        // Ascunde Quad-ul la începutul jocului până apeși F
        SetBoardVisible(false);
    }

    void Update()
    {
        if (!canDraw || Mouse.current == null) return;

        // Scurtături rapide din taste (1-5 pentru culori, E pentru gumă, C pentru ștergere tot)
        HandleColorShortcuts();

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

    void HandleColorShortcuts()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame) SelectColorByIndex(0);
        if (Keyboard.current.digit2Key.wasPressedThisFrame) SelectColorByIndex(1);
        if (Keyboard.current.digit3Key.wasPressedThisFrame) SelectColorByIndex(2);
        if (Keyboard.current.digit4Key.wasPressedThisFrame) SelectColorByIndex(3);
        if (Keyboard.current.digit5Key.wasPressedThisFrame) SelectColorByIndex(4);
        if (Keyboard.current.eKey.wasPressedThisFrame) EnableEraser();
        if (Keyboard.current.cKey.wasPressedThisFrame) ClearCanvas();
    }

    public void SetBoardVisible(bool visible)
    {
        if (meshRenderer != null) meshRenderer.enabled = visible;
        if (meshCollider != null) meshCollider.enabled = visible;
    }

    void TryDrawAtMousePosition()
    {
        if (mainCamera == null) mainCamera = Camera.main;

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

    // --- Metode publice pentru butoanele UI sau taste ---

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
}