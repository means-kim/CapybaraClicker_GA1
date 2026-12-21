using System;
using System.Collections.Generic;

// 공지 목록(id 내림차순)과 불러오기 상태를 들고, ErrorText를 켜야 하는지 계산하는 공지판 엔티티
public class NoticeBoard : IReadOnlyNoticeBoard
{
    private readonly List<Notice> _notices = new List<Notice>();

    public IReadOnlyList<Notice> Notices => _notices;

    // 한 번이라도 읽기에 성공했는지
    public bool HasLoaded { get; private set; }

    // 가장 최근 읽기가 실패했는지
    public bool LastLoadFailed { get; private set; }

    // 받은 적이 없고 마지막 읽기가 실패했을 때만 오류 문구를 켠다
    public bool ShowsError => !HasLoaded && LastLoadFailed;

    public void Replace(IReadOnlyList<Notice> notices)
    {
        // 목록이 없으면 바꿀 수 없다
        if (notices == null)
        {
            throw new ArgumentNullException(nameof(notices), "공지 목록이 없습니다.");
        }

        // 받은 목록으로 갈아 끼우고 id 큰 것부터 정렬한다
        _notices.Clear();
        _notices.AddRange(notices);
        _notices.Sort((a, b) => b.Id.CompareTo(a.Id));

        // 읽기에 성공했음을 적는다
        HasLoaded = true;
        LastLoadFailed = false;
    }

    public void MarkLoadFailed()
    {
        // 목록은 그대로 두고 실패만 적는다
        LastLoadFailed = true;
    }
}
