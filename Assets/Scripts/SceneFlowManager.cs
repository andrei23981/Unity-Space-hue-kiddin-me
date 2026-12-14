using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneFlowManager
{
    public static string mainSceneName = "SampleScene";
    public static bool startDrawingOnLoad = false;

    public static void OpenLessonScene(string lessonSceneName)
    {
        mainSceneName = SceneManager.GetActiveScene().name;
        startDrawingOnLoad = false;
        SceneManager.LoadScene(lessonSceneName);
    }

    public static void ReturnAndDraw()
    {
        startDrawingOnLoad = true;
        SceneManager.LoadScene(mainSceneName);
    }

    public static void ReturnAndExit()
    {
        startDrawingOnLoad = false;
        SceneManager.LoadScene(mainSceneName);
    }
}