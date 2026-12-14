using UnityEngine;

public class LessonMenuController : MonoBehaviour
{
    void Start()
    {
        // Deblocam cursorul ca sa poti da click pe butoanele Draw si Exit
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void OnDrawButtonClicked()
    {
        SceneFlowManager.ReturnAndDraw();
    }

    public void OnExitButtonClicked()
    {
        SceneFlowManager.ReturnAndExit();
    }
}