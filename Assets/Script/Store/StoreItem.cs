using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum StoreItemType
{
    BasicUpgradeModule,
    SpecialUpgradeModule
}

public enum StoreItemList
{
    BlackHole,
    Reflecter,
    AutoGuidance,
    TimeStop,
    SlowField,
    HpUp,
    RotationSpeedUp,
    MoveSpeedUp,
    None
}

public class StoreItem : MonoBehaviour
{
    public GameObject SoldOut;

    [SerializeField] private StoreItemList _storeItemList;

    public int ItemPrice;
    public int ItemMaxAmount;

    [SerializeField] private StoreItemType _storeItemType;

    [SerializeField] private GameObject InteractionButton;

    private void Start()
    {
        SoldOut.SetActive(false);
    }

    public void OnClickPurchase()
    {
        if (StoreUISystem.Instance.IsMaxAmount(_storeItemList))
        {
            MessageUISystem.Instance.ShowMessage("매진된 물품입니다.");
            return;
        }

        bool result = StoreUISystem.Instance.PurchaseItem(_storeItemList);

        if (result)
        {
            SoldOutUI();
        }
    }

    public void SoldOutUI()
    {
        if (StoreUISystem.Instance.IsMaxAmount(_storeItemList))
        {
            SoldOut.SetActive(true);
        }
    }
}
