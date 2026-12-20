using UnityEngine;
using UnityEngine.UI;

// HUD의 출석 버튼: 누르면 출석 창을 열고, 받을 보상이 있으면 RedDot을 켜고, 처음 들어올 때 창을 자동으로 여는 UI
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;
    [SerializeField] private GameObject _redDot;

    private void Start()
    {
        // 출석 버튼을 누르면 창을 연다
        _button.onClick.AddListener(OnButtonClicked);

        // 출석 기록이나 날짜가 바뀌면 RedDot을 다시 그린다
        AttendanceManager.Instance.OnAttendanceChanged += RefreshRedDot;
        RefreshRedDot();

        // GameScene에 들어올 때 받을 수 있으면 창을 연다. 자정 이벤트로는 열지 않는다
        if (AttendanceManager.Instance.CanClaim())
        {
            _popup.Open();
        }
    }

    private void OnDestroy()
    {
        // 출석 버튼 구독을 끊는다
        _button.onClick.RemoveListener(OnButtonClicked);

        // 매니저가 남아 있으면 출석 변경 구독을 끊는다
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= RefreshRedDot;
        }
    }

    private void OnButtonClicked()
    {
        // 꺼져 있는 출석 창을 켠다
        _popup.Open();
    }

    private void RefreshRedDot()
    {
        // 오늘 받을 수 있을 때만 RedDot을 켠다
        _redDot.SetActive(AttendanceManager.Instance.CanClaim());
    }
}
