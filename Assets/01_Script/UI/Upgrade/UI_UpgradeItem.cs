using System.Diagnostics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Debug = UnityEngine.Debug;

public class UI_UpgradeItem : MonoBehaviour
{
    [SerializeField] private UpgradeType _upgradeType;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private TextMeshProUGUI _costText;
    [SerializeField] private Button _buyButton;
    
    private PurchaseUpgradeUseCase _purchaseUpgradeUseCase;


    private void Start()
    {
        _purchaseUpgradeUseCase = new PurchaseUpgradeUseCase();

        _buyButton.onClick.AddListener(OnBuyButtonClicked);

        Refresh(UpgradeManager.Instance.Get(_upgradeType));

        CurrencyManager.Instance.OnCurrencyChanged += () =>
        {
            Refresh(UpgradeManager.Instance.Get(_upgradeType));
        };

        UpgradeManager.Instance.OnUpgradeChanged += Refresh;
    }

    private void Refresh(IReadOnlyUpgrade upgrade)
    {
        if (upgrade.Type != _upgradeType) return;

        // 레벨을 "Lv.3" 형식으로 적는다.
        _levelText.text = $"Lv.{upgrade.Level}";

        // 이름은 기획 값의 이름을 적는다.
        _nameText.text = upgrade.Spec.DisplayName;

        // 설명 형식의 {0}에 지금 효과를 넣어 적는다.
        _descriptionText.text = string.Format(upgrade.Spec.DescriptionFormat, upgrade.Effect.ToFormattedString());

        // 최대 레벨이면 MAX, 아니면 비용을 줄임 형식으로 적는다.
        _costText.text = upgrade.IsMaxLevel ? "MAX" : upgrade.Cost.ToFormattedString();

        _buyButton.interactable = _purchaseUpgradeUseCase.CanExecute(_upgradeType);
    }

    private void OnBuyButtonClicked()
    {
        Debug.Log("구매 버튼");

        _purchaseUpgradeUseCase.Execute(_upgradeType);
    }
}
