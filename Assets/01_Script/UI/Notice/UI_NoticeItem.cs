using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지 목록의 한 줄에 태그·제목·한 줄 내용을 표시하는 UI
public class UI_NoticeItem : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private Image _tag;
    [SerializeField] private TextMeshProUGUI _typeText;
    [SerializeField] private TextMeshProUGUI _titleText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private GameObject _unreadDot;

    // 종류별 태그 그림
    [SerializeField] private Sprite _noticeTagSprite;
    [SerializeField] private Sprite _eventTagSprite;
    [SerializeField] private Sprite _updateTagSprite;

    public void Bind(Notice notice)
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

        // 태그 그림과 문구, 제목, 한 줄 내용을 넣는다
        _tag.sprite = sprite;
        _typeText.text = notice.Type.ToTagText();
        _titleText.text = notice.Title;
        _descriptionText.text = notice.Summary;

        // 읽음 표시는 아직 없으므로 UnreadDot을 끈다
        _unreadDot.SetActive(false);
    }
}
