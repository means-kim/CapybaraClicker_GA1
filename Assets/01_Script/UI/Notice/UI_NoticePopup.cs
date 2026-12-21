using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지 목록 창을 켜고 끄고, 공지 줄과 ErrorText를 표시하는 UI
public class UI_NoticePopup : MonoBehaviour
{
    [SerializeField] private Button _closeButton;
    [SerializeField] private TextMeshProUGUI _errorText;
    [SerializeField] private RectTransform _content;
    [SerializeField] private UI_NoticeItem _itemPrefab;
    [SerializeField] private UI_NoticeDetailPopup _detailPopup;

    // 줄을 풀에서 만들고 돌려보내는 팩토리
    private PoolFactory<UI_NoticeItem> _itemFactory;

    // 지금 Content 아래에 붙어 있는 줄
    private readonly List<UI_NoticeItem> _items = new List<UI_NoticeItem>();

    private void Awake()
    {
        // OnEnable이 Start보다 먼저 돌므로 팩토리는 Awake에서 만든다
        _itemFactory = new PoolFactory<UI_NoticeItem>(_itemPrefab);
    }

    private void Start()
    {
        // 닫기 버튼을 누르면 창을 끈다
        _closeButton.onClick.AddListener(Close);

        // 공지판이 바뀌면 다시 그린다
        NoticeManager.Instance.OnNoticeChanged += Refresh;
    }

    private void OnEnable()
    {
        // 창이 켜질 때마다 꺼져 있는 동안 놓친 변경까지 다시 그린다
        Refresh();
    }

    private void OnDestroy()
    {
        // 닫기 버튼 구독을 끊는다
        _closeButton.onClick.RemoveListener(Close);

        // 매니저가 남아 있으면 공지판 변경 구독을 끊는다
        if (NoticeManager.Instance != null)
        {
            NoticeManager.Instance.OnNoticeChanged -= Refresh;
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

    private void OnItemClicked(Notice notice)
    {
        // 상세 창에 공지를 열고 목록 창을 끈다
        _detailPopup.Open(notice);
        Close();
    }

    private void Refresh()
    {
        // 들고 있던 줄을 모두 풀로 돌려보낸다
        foreach (UI_NoticeItem item in _items)
        {
            _itemFactory.Release(item);
        }

        _items.Clear();

        // 공지 수만큼 줄을 만들어 Content 아래에 순서대로 붙인다
        IReadOnlyNoticeBoard board = NoticeManager.Instance.Get();
        foreach (Notice notice in board.Notices)
        {
            UI_NoticeItem item = _itemFactory.Create(Vector3.zero, Quaternion.identity);
            item.transform.SetParent(_content, false);
            item.transform.localScale = Vector3.one;
            item.transform.SetAsLastSibling();
            item.Bind(notice, board.IsUnread(notice.Id), OnItemClicked);
            _items.Add(item);
        }

        // 읽기에 한 번도 성공하지 못하고 실패했을 때만 ErrorText를 켠다
        _errorText.gameObject.SetActive(board.ShowsError);
    }
}
