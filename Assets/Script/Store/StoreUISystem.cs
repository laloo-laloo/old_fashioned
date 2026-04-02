using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;
using static SaveSystem;

public class StoreUISystem : MonoBehaviour
{
    public static StoreUISystem Instance;

    [SerializeField]
    private Text _moneyText;

    private SaveData _saveData;

    private StoreItem _storeItem;

    [SerializeField] private GameObject PartEquipPanel;

    [SerializeField] private Image _part1;
    [SerializeField] private Image _part2;
    [SerializeField] private Image _part3;
    [SerializeField] private Image _part4;
    [SerializeField] private Image _part5;
    [SerializeField] private Sprite[] _parts;

    [SerializeField] private GameObject _itemSlotPrefab;
    [SerializeField] private Transform _inventoryParent;

    private void Awake()
    {

        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        _saveData = SaveSystem.Load();
        SetMoneyText();
        PartEquipPanel.SetActive(false);
        UpdateEquippedPartUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F4))
        {
            _saveData.money += 100;
            MessageUISystem.Instance.ShowMessage("__오류__고철 추가 치트를 사용했습니다.");
            SetMoneyText();
        }
    }

    private void UpdateEquippedPartUI()
    {
        _part1.sprite = _parts[(int)_saveData.EquippedPart[0]];
        _part2.sprite = _parts[(int)_saveData.EquippedPart[1]];
        _part3.sprite = _parts[(int)_saveData.EquippedPart[2]];
        _part4.sprite = _parts[(int)_saveData.EquippedPart[3]];
        _part5.sprite = _parts[(int)_saveData.EquippedPart[4]];
    }

    private StoreItemList _currentReadyPart;

    public bool PurchaseItem(StoreItemList storeItem)
    {
        int itemIndax = (int)storeItem;
        int currentAmount = _saveData.itemAmount[itemIndax];
        int maxAmount = _storeItem.ItemMaxAmount;
        
        if (currentAmount >= maxAmount)
        {
            MessageUISystem.Instance.ShowMessage("매진된 물품입니다.");
            return false;
        }

        int price = _storeItem.ItemPrice;

        if (_saveData.money >= price)
        {
            _saveData.money -= price;
            _saveData.itemAmount[itemIndax]++;
            SaveSystem.Save(_saveData);
            SetMoneyText();
            ItemInventory(_saveData.itemAmount[itemIndax]);
            return true;
        }
        else
        {
            MessageUISystem.Instance.ShowMessage("고철이 부족합니다.");
            return false;
        }
    }

    public void ItemInventory(int purchaseItem)
    {
        GameObject slot = Instantiate(_itemSlotPrefab, _inventoryParent);

        Image img = slot.GetComponent<Image>();
        img.sprite = _parts[purchaseItem];
    }

    public bool IsMaxAmount(StoreItemList item)
    {
        return _saveData.itemAmount[(int)item] >= _storeItem.ItemMaxAmount;
    }

    public void CloseEquippedPartPanel(int partEauipNumber)
    {
        PartEquipPanel.SetActive(false);
        switch(partEauipNumber)
        {
            case 0:
                _saveData.EquippedPart[0] = _currentReadyPart;
                break;
            case 1:
                _saveData.EquippedPart[1] = _currentReadyPart;
                break;
            case 2:
                _saveData.EquippedPart[2] = _currentReadyPart;
                break;
            case 3:
                _saveData.EquippedPart[3] = _currentReadyPart;
                break;
            case 4:
                _saveData.EquippedPart[4] = _currentReadyPart;
                break;
        }
        SaveSystem.Save(_saveData);
    }

    private void SetMoneyText()
    {
        _moneyText.text = $"Scrap : {_saveData.money}";
    }
}
