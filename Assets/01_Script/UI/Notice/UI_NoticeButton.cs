using UnityEngine;
using UnityEngine.UI;

// HUD의 공지 버튼: 누르면 공지 목록 창을 열고, 안 읽은 공지가 있으면 RedDot을 켜는 UI
public class UI_NoticeButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_NoticePopup _popup;
    [SerializeField] private GameObject _redDot;

    private void Start()
    {
        // 공지 버튼을 누르면 목록 창을 연다
        _button.onClick.AddListener(OnButtonClicked);

        // 공지판이 바뀌면 RedDot을 다시 정하고, 지금 상태도 한 번 그린다
        NoticeManager.Instance.OnNoticeChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        // 공지 버튼 구독을 끊는다
        _button.onClick.RemoveListener(OnButtonClicked);

        // 매니저가 남아 있으면 공지판 변경 구독을 끊는다
        if (NoticeManager.Instance != null)
        {
            NoticeManager.Instance.OnNoticeChanged -= Refresh;
        }
    }

    private void OnButtonClicked()
    {
        // 꺼져 있는 목록 창을 켠다
        _popup.Open();
    }

    private void Refresh()
    {
        // 안 읽은 공지가 있을 때만 RedDot을 켠다
        _redDot.SetActive(NoticeManager.Instance.Get().HasUnread);
    }
}
