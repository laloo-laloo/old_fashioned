using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static SaveSystem;

public class GameManager : MonoBehaviour
{
    static public GameManager Instance;
    [HideInInspector] public float PlayTime = 0;
    [SerializeField] private GameObject _gameOverPanel;

    private SaveData _saveData;
    [SerializeField] Text _scoreText, _timeText;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        Time.timeScale = 1;
        GameDataLoad();
        _scoreText.text = $"{_saveData.score}";
        int minutes = Mathf.FloorToInt(_saveData.times / 60f);
        int seconds = Mathf.FloorToInt(_saveData.times % 60f);
        _timeText.text = $"{minutes:00}:{seconds:00}";
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.U))
        {
            GameClear();
        }

        _saveData.times += Time.deltaTime;
        int minutes = Mathf.FloorToInt(_saveData.times / 60f);
        int seconds = Mathf.FloorToInt(_saveData.times % 60f);
        _timeText.text = $"{minutes:00}:{seconds:00}";
    }

    private void GameDataLoad()
    {
        _saveData = SaveSystem.Load();
    }

    public void GameClear()
    {
        Save(_saveData);
        if (_saveData.stage < 3)
        {
            StageManager.Instance.LoadNextScene();
        }
        else
        {
            StageManager.Instance.LoadScene("Clear");
        }
    }

    public void GameOver()
    {
        Time.timeScale = 0;
        _gameOverPanel.SetActive(true);
        
    }
}
