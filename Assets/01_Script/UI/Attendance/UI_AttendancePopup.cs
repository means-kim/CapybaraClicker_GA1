using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 창을 켜고 끄고, 7칸 상태와 받기 버튼·안내 문구를 표시하는 UI
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private Button _closeButton;
    [SerializeField] private Button _claimButton;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Sprite _goldSprite;
    [SerializeField] private Sprite _gemSprite;

    // 받을 수 있을 때와 받을 수 없을 때의 안내 문구
    [SerializeField] private string _claimableMessage = "오늘 출석 보상을 받으세요.";
    [SerializeField] private string _claimedMessage = "오늘은 이미 받았어요.";

    // 출석 받기 유스케이스. OnEnable이 Start보다 먼저 돌므로 필드에서 만든다
    private readonly ClaimAttendanceUseCase _claimAttendanceUseCase = new ClaimAttendanceUseCase();

    private void Start()
    {
        // 닫기 버튼을 누르면 창을 끈다
        _closeButton.onClick.AddListener(Close);

        // 받기 버튼을 누르면 출석을 받는다
        _claimButton.onClick.AddListener(OnClaimButtonClicked);

        // 출석 기록이 바뀌면 다시 그린다
        AttendanceManager.Instance.OnAttendanceChanged += Refresh;
    }

    private void OnEnable()
    {
        // 창이 켜질 때마다 꺼져 있는 동안 놓친 변경까지 다시 그린다
        Refresh();
    }

    private void OnDestroy()
    {
        // 버튼 구독을 끊는다
        _closeButton.onClick.RemoveListener(Close);
        _claimButton.onClick.RemoveListener(OnClaimButtonClicked);

        // 매니저가 남아 있으면 출석 변경 구독을 끊는다
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= Refresh;
        }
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

    private void OnClaimButtonClicked()
    {
        // 출석을 받는다. 성공하면 매니저 이벤트로 다시 그려진다
        if (!_claimAttendanceUseCase.Execute())
        {
            // 화면이 늦게 바뀌어 받지 못했으면 지금 상태로 다시 그린다
            Refresh();
        }
    }

    private void Refresh()
    {
        // 칸마다 매니저에서 보상과 상태를 읽어 일차·아이콘·양·상태를 그린다
        for (int i = 0; i < _slots.Length; i++)
        {
            Currency reward = AttendanceManager.Instance.GetReward(i);
            Sprite icon = reward.Type == CurrencyType.Gold ? _goldSprite : _gemSprite;
            _slots[i].Refresh(i + 1, reward, icon, AttendanceManager.Instance.GetSlotState(i));
        }

        // 받을 수 있을 때만 받기 버튼을 켜고 안내 문구를 고른다
        bool canClaim = _claimAttendanceUseCase.CanExecute();
        _claimButton.interactable = canClaim;
        _messageText.text = canClaim ? _claimableMessage : _claimedMessage;
    }
}
