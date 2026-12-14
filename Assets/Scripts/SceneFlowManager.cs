using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneFlowManager
{
    public static string mainSceneName = "SampleScene";
    public static string targetQuadID = "";
    public static bool startDrawingOnLoad = false;

    public static void OpenLessonScene(string lessonSceneName, string quadID)
    {
        mainSceneName = SceneManager.GetActiveScene().name;
        targetQuadID = quadID;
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
        targetQuadID = "";
        SceneManager.LoadScene(mainSceneName);
    }
}