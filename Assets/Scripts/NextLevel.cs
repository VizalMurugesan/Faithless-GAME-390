using System.Reflection;
using FMODUnity;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NextLevel : MonoBehaviour
{
    public Button button;
    private void Start()
    {
        if(SceneManager.GetActiveScene().name == "Main Menu" || SceneManager.GetActiveScene().name == "Game Over" || SceneManager.GetActiveScene().name == "Win Screen")
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            if(HellModeInfo.Instance.availableLevels.Count != 4)
            {
                FindFirstObjectByType<Director>().ResetDirector();
                //Debug.LogWarning("Available levels list was not full at the start of a level. Resetting director to prevent potential issues.");
            }

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if(button != null)
            button.Select();
    }


    public void LoadNextLevel()
    {
        RuntimeManager.CoreSystem.release();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void LoadLevelByIndex(int index)
    {
        RuntimeManager.CoreSystem.release();
        SceneManager.LoadScene(index);
    }

    public void Quit()
    {
        RuntimeManager.CoreSystem.release();
        Application.Quit();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if(HellModeInfo.Instance.availableLevels.Count > 1)
            {
                int targetScene = HellModeInfo.Instance.availableLevels[Random.Range(0, HellModeInfo.Instance.availableLevels.Count)];
                HellModeInfo.Instance.availableLevels.Remove(targetScene);
                SceneManager.LoadScene(targetScene);
            }
            else
            {
                SceneManager.LoadScene("Win Screen");
            }
                
        }
    }
}
