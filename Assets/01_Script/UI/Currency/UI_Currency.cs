using TMPro;
using UnityEngine;

// GameManager의 재화 변경 이벤트를 구독해 골드·젬 텍스트를 갱신하는 UI
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    private void Start()
    {
        // 모든 Awake가 끝난 뒤라 GameManager.Instance가 준비되어 있다
        CurrencyManager.Instance.OnCurrencyChanged += Refresh;

        // 시작 값을 한 번 그린다
        Refresh();
    }

    private void OnDestroy()
    {
        // 매니저가 먼저 사라졌을 수 있으니 확인하고 구독을 끊는다
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnCurrencyChanged -= Refresh;
        }
    }

    private void Refresh()
    {
        // 골드와 젬을 K·M 단위로 줄여 표시한다
        _goldText.text = CurrencyManager.Instance.Get(CurrencyType.Gold).ToFormattedString();
        _gemText.text = CurrencyManager.Instance.Get(CurrencyType.Gem).ToFormattedString();
        
        Currency gold = CurrencyManager.Instance.Get(CurrencyType.Gold);
    }
}
