using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LessonUIManager : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI introText;
    public TextMeshProUGUI tipsText;
    public Image diagramImage;

    public void OpenLesson(LessonData data)
    {
        if (titleText != null)
            titleText.text = data.lessonTitle;

        if (introText != null)
            introText.text = data.introText;

        if (tipsText != null)
            tipsText.text = data.bulletPoints;

        if (diagramImage != null)
        {
            if (data.diagramImage != null)
            {
                diagramImage.sprite = data.diagramImage;
                diagramImage.gameObject.SetActive(true);
            }
            else
            {
                diagramImage.gameObject.SetActive(false); // Ascunde poza dacă lecția nu are diagramă
            }
        }

        gameObject.SetActive(true);
    }

    public void CloseLesson()
    {
        gameObject.SetActive(false);
    }
}