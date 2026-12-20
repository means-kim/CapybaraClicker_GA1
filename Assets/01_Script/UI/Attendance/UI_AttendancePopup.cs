using UnityEngine;
using UnityEngine.UI;

// 출석 창을 켜고 끄고, 7칸에 보상 데이터를 표시하는 UI
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private Button _closeButton;
    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Sprite _goldSprite;
    [SerializeField] private Sprite _gemSprite;

    private void Start()
    {
        // 닫기 버튼을 누르면 창을 끈다
        _closeButton.onClick.AddListener(Close);
    }

    private void OnEnable()
    {
        // 창이 켜질 때마다 7칸을 다시 그린다
        Refresh();
    }

    private void OnDestroy()
    {
        // 닫기 버튼 구독을 끊는다
        _closeButton.onClick.RemoveListener(Close);
    }

    public void Open()
    {
        // 창을 켠다
        gameObject.SetActive(true);
    }

    public void Close()
    {
        // 창을 끈다
        gameObject.SetActive(false);
    }

    private void Refresh()
    {
        // 칸마다 매니저에서 보상을 읽어 일차·아이콘·양을 적는다
        for (int i = 0; i < _slots.Length; i++)
        {
            Currency reward = AttendanceManager.Instance.GetReward(i);
            Sprite icon = reward.Type == CurrencyType.Gold ? _goldSprite : _gemSprite;
            _slots[i].Refresh(i + 1, reward, icon);
        }
    }
}
