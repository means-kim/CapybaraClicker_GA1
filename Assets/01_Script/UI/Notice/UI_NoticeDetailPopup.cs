using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지 하나의 태그·제목·본문을 보여 주는 상세 창 UI
public class UI_NoticeDetailPopup : MonoBehaviour
{
    [SerializeField] private Image _tag;
    [SerializeField] private TextMeshProUGUI _tagLabel;
    [SerializeField] private TextMeshProUGUI _subject;
    [SerializeField] private TextMeshProUGUI _body;
    [SerializeField] private ScrollRect _bodyScroll;
    [SerializeField] private Button _listButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private UI_NoticePopup _listPopup;

    // 종류별 태그 그림
    [SerializeField] private Sprite _noticeTagSprite;
    [SerializeField] private Sprite _eventTagSprite;
    [SerializeField] private Sprite _updateTagSprite;

    private void Start()
    {
        // 버튼 동작을 연결한다
        _listButton.onClick.AddListener(OnListButtonClicked);
        _closeButton.onClick.AddListener(Close);
    }

    private void OnDestroy()
    {
        // 버튼 구독을 끊는다
        _listButton.onClick.RemoveListener(OnListButtonClicked);
        _closeButton.onClick.RemoveListener(Close);
    }

    public void Open(Notice notice)
    {
        // 종류에 맞는 태그 그림을 고른다
        Sprite sprite;
        switch (notice.Type)
        {
            case NoticeType.Event:
                sprite = _eventTagSprite;
                break;
            case NoticeType.Update:
                sprite = _updateTagSprite;
                break;
            default:
                sprite = _noticeTagSprite;
                break;
        }

        // 받은 공지를 그대로 들고 그린다
        _tag.sprite = sprite;
        _tagLabel.text = notice.Type.ToTagText();
        _subject.text = notice.Title;
        _body.text = notice.Description;

        // 창을 켜고 본문을 맨 위로 둔다
        gameObject.SetActive(true);
        Canvas.ForceUpdateCanvases();
        _bodyScroll.verticalNormalizedPosition = 1f;

        // 이 공지를 읽음으로 바꾼다
        NoticeManager.Instance.MarkAsRead(notice.Id);
    }

    private void OnListButtonClicked()
    {
        // 상세를 끄고 목록 창을 다시 켠다
        Close();
        _listPopup.Open();
    }

    private void Close()
    {
        // 상세 창을 끈다
        gameObject.SetActive(false);
    }
}
