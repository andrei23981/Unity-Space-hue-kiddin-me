using UnityEngine;
using UnityEngine.InputSystem;
using System.IO;

[RequireComponent(typeof(MeshRenderer))]
public class FrameDisplay : MonoBehaviour
{
    [Header("Setari Slot & Distanta")]
    [Min(1)]
    public int slotIndex = 1;
    public float interactDistance = 5.0f;
    public bool loadOnStart = true;

    [Header("Referinte UI")]
    public GameObject interactPromptUI;

    private MeshRenderer meshRenderer;
    private Camera mainCam;

    void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    void Start()
    {
        mainCam = Camera.main;
        if (interactPromptUI != null)
            interactPromptUI.SetActive(false);

        if (loadOnStart && File.Exists(PaintCanvas.GetSlotPath(slotIndex)))
        {
            ApplyDrawingFromSlot(slotIndex);
        }
    }

    void Update()
    {
        if (PaintInteractable.activePaintCanvas != null)
        {
            if (interactPromptUI != null)
                interactPromptUI.SetActive(false);
            return;
        }

        if (mainCam == null)
            mainCam = Camera.main;

        if (mainCam == null || Keyboard.current == null)
            return;

        float dist = Vector3.Distance(mainCam.transform.position, transform.position);
        bool isNear = dist <= interactDistance;

        if (interactPromptUI != null)
            interactPromptUI.SetActive(isNear);

        if (!isNear) return;

        // Apasa E ca sa afisezi slotul asignat acestui tablou
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            ApplyDrawingFromSlot(slotIndex);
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
        slotIndex = Mathf.Max(1, slot);
        string path = PaintCanvas.GetSlotPath(slotIndex);

        if (!File.Exists(path))
        {
            Debug.LogWarning($"Nu exista niciun desen salvat in Slotul {slotIndex}!");
            return;
        }

        byte[] pngBytes = File.ReadAllBytes(path);
        Texture2D tex = new Texture2D(2, 2);
        tex.LoadImage(pngBytes);

        Material mat = meshRenderer.material;
        mat.SetTexture("_BaseMap", tex);
        mat.SetColor("_BaseColor", Color.white);
        mat.mainTexture = tex;
        mat.color = Color.white;

        Debug.Log($"Tabloul {gameObject.name} afiseaza acum Slotul {slotIndex}!");
    }
}