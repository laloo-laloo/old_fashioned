using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameIntroUISystem : MonoBehaviour
{
    [SerializeField] private GameObject _skipButton;
    private SaveSystem.SaveData _saveData;

    private void Start()
    {
        _skipButton.SetActive(true);
        _saveData = SaveSystem.Load();
    }

    public void SkipButton()
    {
        SaveSystem.Init();
        StageManager.Instance.LoadScene("Stage1");
    }
}
