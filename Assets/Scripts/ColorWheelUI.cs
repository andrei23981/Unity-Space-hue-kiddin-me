
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(RawImage))]
public class ColorWheelUI : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    [Header("Referinte")]
    public Image colorPreviewImage;

    [Header("Setari Roata de Culori")]
    public int resolution = 256;

    [Range(0.1f, 1f)]
    public float brightness = 1f;

    private RawImage wheelImage;
    private Texture2D wheelTexture;
    private RectTransform rectTransform;

    void Awake()
    {
        wheelImage = GetComponent<RawImage>();
        rectTransform = GetComponent<RectTransform>();
        GenerateColorWheel();
    }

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
                    float angle = Mathf.Atan2(pos.y, pos.x);
                    float hue = (angle + Mathf.PI) / (2f * Mathf.PI);
                    float saturation = distance / radius;

                    wheelTexture.SetPixel(
                        x, y,
                        Color.HSVToRGB(hue, saturation, brightness)
                    );
                }
                else
                {
                    wheelTexture.SetPixel(x, y, Color.clear);
                }
            }
        }

        wheelTexture.Apply();
        wheelImage.texture = wheelTexture;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        PickColorAtCursor(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        PickColorAtCursor(eventData);
    }

    void PickColorAtCursor(PointerEventData eventData)
    {
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rectTransform,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPoint))
        {
            float u = (localPoint.x / rectTransform.rect.width) + rectTransform.pivot.x;
            float v = (localPoint.y / rectTransform.rect.height) + rectTransform.pivot.y;

            int texX = Mathf.Clamp(Mathf.RoundToInt(u * resolution), 0, resolution - 1);
            int texY = Mathf.Clamp(Mathf.RoundToInt(v * resolution), 0, resolution - 1);

            Color pickedColor = wheelTexture.GetPixel(texX, texY);

            if (pickedColor.a > 0.1f)
            {
                pickedColor.a = 1f;

                PaintCanvas targetCanvas = PaintInteractable.activePaintCanvas;

                if (targetCanvas != null)
                    targetCanvas.SetBrushColor(pickedColor);

                if (colorPreviewImage != null)
                    colorPreviewImage.color = pickedColor;
            }
        }
    }

    public void SetBrightness(float value)
    {
        brightness = value;
        GenerateColorWheel();
    }
}
