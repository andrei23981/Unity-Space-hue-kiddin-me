using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[RequireComponent(typeof(RawImage))]
public class ColorWheelUI : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    [Header("Referințe")]
    [Tooltip("Trage aici obiectul Quad care are scriptul PaintCanvas")]
    public PaintCanvas paintCanvas;

    [Tooltip("Opțional: O imagine mică UI care arată culoarea selectată curent")]
    public Image colorPreviewImage;

    [Header("Setări Roata de Culori")]
    public int resolution = 256;
    [Range(0.1f, 1f)]
    public float brightness = 1f; // Luminozitatea (Value din HSV)

    private RawImage wheelImage;
    private Texture2D wheelTexture;
    private RectTransform rectTransform;

    void Awake()
    {
        wheelImage = GetComponent<RawImage>();
        rectTransform = GetComponent<RectTransform>();
        GenerateColorWheel();
    }

    // Generează matematic textura rotundă cu spectrul complet de culori
    public void GenerateColorWheel()
    {
        wheelTexture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
        wheelTexture.wrapMode = TextureWrapMode.Clamp;

        float radius = resolution / 2f;
        Vector2 center = new Vector2(radius, radius);

        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                Vector2 pos = new Vector2(x, y) - center;
                float distance = pos.magnitude;

                if (distance <= radius)
                {
                    // Unghiul determină nuanța (Hue: 0..1)
                    float angle = Mathf.Atan2(pos.y, pos.x);
                    float hue = (angle + Mathf.PI) / (2f * Mathf.PI);

                    // Distanța față de centru determină saturația (0 în centru = alb, 1 pe margine = culoare pură)
                    float saturation = distance / radius;

                    Color color = Color.HSVToRGB(hue, saturation, brightness);
                    wheelTexture.SetPixel(x, y, color);
                }
                else
                {
                    // Face colțurile din afara cercului complet transparente
                    wheelTexture.SetPixel(x, y, Color.clear);
                }
            }
        }

        wheelTexture.Apply();
        wheelImage.texture = wheelTexture;
    }

    // Se declanșează când dai click pe roată
    public void OnPointerDown(PointerEventData eventData)
    {
        PickColorAtCursor(eventData);
    }

    // Se declanșează când ții apăsat și tragi mouse-ul pe roată
    public void OnDrag(PointerEventData eventData)
    {
        PickColorAtCursor(eventData);
    }

    void PickColorAtCursor(PointerEventData eventData)
    {
        // Transformă poziția mouse-ului pe ecran în coordonate locale în interiorul RawImage
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rectTransform, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
        {
            // Convertește din coordonate locale (-width/2 .. +width/2) în coordonate UV (0 .. 1)
            float u = (localPoint.x / rectTransform.rect.width) + rectTransform.pivot.x;
            float v = (localPoint.y / rectTransform.rect.height) + rectTransform.pivot.y;

            int texX = Mathf.Clamp(Mathf.RoundToInt(u * resolution), 0, resolution - 1);
            int texY = Mathf.Clamp(Mathf.RoundToInt(v * resolution), 0, resolution - 1);

            Color pickedColor = wheelTexture.GetPixel(texX, texY);

            // Ignoră click-urile pe zona transparentă din afara cercului
            if (pickedColor.a > 0.1f)
            {
                pickedColor.a = 1f;

                if (paintCanvas != null)
                    paintCanvas.SetBrushColor(pickedColor);

                if (colorPreviewImage != null)
                    colorPreviewImage.color = pickedColor;
            }
        }
    }

    // Opțional: Poți lega această metodă la un Slider UI pentru a regla luminozitatea (negru -> culori aprinse)
    public void SetBrightness(float value)
    {
        brightness = value;
        GenerateColorWheel();
    }
}