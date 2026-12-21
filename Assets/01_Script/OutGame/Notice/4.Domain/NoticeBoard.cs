using System;
using System.Collections.Generic;

// 공지 목록(id 내림차순), 읽은 id, 불러오기 상태를 들고 안 읽음과 ErrorText를 계산하는 공지판 엔티티
public class NoticeBoard : IReadOnlyNoticeBoard
{
    private readonly List<Notice> _notices = new List<Notice>();

    // 읽은 공지 id 집합. 겹친 id는 하나로 합쳐진다
    private readonly HashSet<long> _readIds;

    // 읽은 id 목록으로 만든다. 목록이 null(깨진 저장값)이면 빈 집합으로 본다
    public NoticeBoard(IEnumerable<long> readIds = null)
    {
        _readIds = readIds == null ? new HashSet<long>() : new HashSet<long>(readIds);
    }

    public IReadOnlyList<Notice> Notices => _notices;

    // 저장용으로 읽은 id를 돌려준다
    public IReadOnlyCollection<long> ReadIds => _readIds;

    // 한 번이라도 읽기에 성공했는지
    public bool HasLoaded { get; private set; }

    // 가장 최근 읽기가 실패했는지
    public bool LastLoadFailed { get; private set; }

    // 받은 적이 없고 마지막 읽기가 실패했을 때만 오류 문구를 켠다
    public bool ShowsError => !HasLoaded && LastLoadFailed;

    // 안 읽은 공지가 하나라도 있는지
    public bool HasUnread
    {
        get
        {
            foreach (Notice notice in _notices)
            {
                if (!_readIds.Contains(notice.Id))
                {
                    return true;
                }
            }

            return false;
        }
    }

    public bool IsUnread(long id)
    {
        // 지금 목록에 있고 읽지 않은 공지만 안 읽음이다
        foreach (Notice notice in _notices)
        {
            if (notice.Id == id)
            {
                return !_readIds.Contains(id);
            }
        }

        return false;
    }

    public bool TryMarkAsRead(long id)
    {
        // 새로 읽음에 넣었을 때만 true다
        return _readIds.Add(id);
    }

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
