using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
   
   public void OnStartClick()
    {
         SceneManager.LoadScene("Game");
    }

public void OnExitClick()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif

        Application.Quit();
    }
    

    public void OnRealisticClick()
    {
        SceneManager.LoadScene("Realistic");
    }


}
