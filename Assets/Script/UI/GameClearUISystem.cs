using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static SaveSystem;

public class GameClearUISystem : MonoBehaviour
{
    [SerializeField] private GameObject _mainMenuButton;
    private SaveSystem.SaveData _saveData;

    private void Start()
    {
        _mainMenuButton.SetActive(true);
        _saveData = SaveSystem.Load();
    }

    public void MainMenuButton()
    {
        SaveSystem.Init();
        StageManager.Instance.LoadScene("MainMenu");
    }
}
