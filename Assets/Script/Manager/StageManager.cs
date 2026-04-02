using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using static SaveSystem;

public class StageManager : MonoBehaviour
{
    public static StageManager Instance;
    public int currentStage = 1;
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void LoadNextScene()
    {
        SaveData Save = SaveSystem.Load();
        Save.stage++;
        SaveSystem.Save(Save);
        CurrentStageScene();
    }
    public void CurrentStageScene()
    {
        SceneManager.LoadScene("Stage" + SaveSystem.Load().stage);
    }
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
