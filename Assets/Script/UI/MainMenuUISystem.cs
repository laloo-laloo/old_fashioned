using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using static Rank;

public class MainMenuUISystem : MonoBehaviour
{
    [SerializeField] private GameObject PlayPanel;
    [SerializeField] private GameObject RePlayOffPanel;

    private bool canRePlay = false;

    void Start()
    {
        SaveSystem.Exists();
        Rank.Exists();
        if (SaveSystem.Load().stage > 0) canRePlay = true;
        PlayPanel.SetActive(true);
        RePlayOffPanel.SetActive(!canRePlay);
    }

    public void ClickStartButton()
    {
        SaveSystem.Init();
        StageManager.Instance.LoadScene("Intro");
    }

    public void ClickRePlayButton()
    {
        StageManager.Instance.CurrentStageScene();
    }

    public void ClickEixtButton()
    {
        Application.Quit();
    }
}
