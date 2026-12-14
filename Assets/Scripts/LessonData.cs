using UnityEngine;

[CreateAssetMenu(fileName = "NewLesson", menuName = "Game/Lesson Data")]
public class LessonData : ScriptableObject
{
    public string lessonTitle;
    [TextArea(2, 4)] public string introText;
    [TextArea(4, 8)] public string bulletPoints;
    public Sprite diagramImage; // Poza cu liniile, formele, umbrele etc.
}