using UnityEngine;
using UnityEngine.UI;

// 출석 창을 켜고 끄는 UI
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private Button _closeButton;

    private void Start()
    {
        // 닫기 버튼을 누르면 창을 끈다
        _closeButton.onClick.AddListener(Close);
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
}
