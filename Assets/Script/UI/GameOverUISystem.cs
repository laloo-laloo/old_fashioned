using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameOverUISystem : MonoBehaviour
{
    public void RePlayButton()
    {
        StageManager.Instance.CurrentStageScene();
    }

    public void MainMenuButton()
    {
        StageManager.Instance.LoadScene("MainMenu");
    }
}
