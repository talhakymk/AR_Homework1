using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
    public void NextScene()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;

        // Eðer son sahneyse baþa dönmek için
        if (nextIndex >= SceneManager.sceneCountInBuildSettings)
            nextIndex = 0;

        SceneManager.LoadScene(nextIndex);
    }

    public void PreviousScene()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int prevIndex = currentIndex - 1;

        // Eðer ilk sahnedeyse sona gitmek için
        if (prevIndex < 0)
            prevIndex = SceneManager.sceneCountInBuildSettings - 1;

        SceneManager.LoadScene(prevIndex);
    }
}
