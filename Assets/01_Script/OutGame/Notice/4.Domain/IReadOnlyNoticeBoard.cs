using System.Collections.Generic;

// 공지판을 읽기만 하는 약속. UI는 목록을 직접 바꾸지 못한다.
public interface IReadOnlyNoticeBoard
{
    // id 큰 것부터 정렬된 공지 목록
    IReadOnlyList<Notice> Notices { get; }

    // ErrorText를 켜야 하는지
    bool ShowsError { get; }

    // 안 읽은 공지가 있는지(RedDot)
    bool HasUnread { get; }

    // 지금 목록에 있는 공지가 안 읽음인지
    bool IsUnread(long id);
}
