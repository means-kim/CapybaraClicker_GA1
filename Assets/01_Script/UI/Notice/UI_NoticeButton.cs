using UnityEngine;
using UnityEngine.UI;

// HUD의 공지 버튼: 누르면 공지 목록 창을 여는 UI
public class UI_NoticeButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_NoticePopup _popup;

    private void Start()
    {
        // 공지 버튼을 누르면 목록 창을 연다
        _button.onClick.AddListener(OnButtonClicked);
    }

    private void OnDestroy()
    {
        // 공지 버튼 구독을 끊는다
        _button.onClick.RemoveListener(OnButtonClicked);
    }

    private void OnButtonClicked()
    {
        // 꺼져 있는 목록 창을 켠다
        _popup.Open();
    }
}
