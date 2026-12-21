using System.Collections.Generic;
using NUnit.Framework;

// 공지판의 안 읽음 계산과 읽음 처리 규칙을 확인하는 EditMode 테스트
public class NoticeReadTests
{
    private static NoticeBoard CreateBoard(long[] readIds, params long[] noticeIds)
    {
        NoticeBoard board = new NoticeBoard(readIds);
        List<Notice> notices = new List<Notice>();
        foreach (long id in noticeIds)
        {
            notices.Add(new Notice(id, "제목" + id, "Notice", "내용" + id));
        }

        board.Replace(notices);
        return board;
    }

    [Test]
    public void 모두_읽었으면_안_읽은_공지가_없다()
    {
        // 준비: 읽은 id 1, 2, 3과 공지 1, 2, 3
        NoticeBoard board = CreateBoard(new long[] { 1, 2, 3 }, 1, 2, 3);

        // 실행: 안 읽은 공지 여부를 묻는다

        // 확인: false다
        Assert.IsFalse(board.HasUnread);
    }

    [Test]
    public void 일부만_읽었으면_읽은_공지만_안_읽음이_아니다()
    {
        // 준비: 읽은 id 2와 공지 1, 2, 3
        NoticeBoard board = CreateBoard(new long[] { 2 }, 1, 2, 3);

        // 실행: 묻는다

        // 확인: 2만 읽음이다
        Assert.IsTrue(board.HasUnread);
        Assert.IsFalse(board.IsUnread(2));
        Assert.IsTrue(board.IsUnread(1));
        Assert.IsTrue(board.IsUnread(3));
    }

    [Test]
    public void 공지가_없으면_안_읽은_공지가_없다()
    {
        // 준비: 읽은 id 없음, 공지 0개
        NoticeBoard board = CreateBoard(new long[0]);

        // 확인: false다
        Assert.IsFalse(board.HasUnread);
    }

    [Test]
    public void 삭제된_공지의_읽음은_무시한다()
    {
        // 준비: 읽은 id 9(삭제됨)와 공지 1, 2
        NoticeBoard board = CreateBoard(new long[] { 9 }, 1, 2);

        // 확인: 남은 공지는 모두 안 읽음이다
        Assert.IsTrue(board.HasUnread);
        Assert.IsTrue(board.IsUnread(1));
        Assert.IsTrue(board.IsUnread(2));
    }

    [Test]
    public void 처음_읽으면_true이고_안_읽음이_사라진다()
    {
        // 준비: 읽은 id 없음, 공지 1
        NoticeBoard board = CreateBoard(new long[0], 1);

        // 실행: 읽음 처리한다
        bool changed = board.TryMarkAsRead(1);

        // 확인: true이고 더는 안 읽음이 아니다
        Assert.IsTrue(changed);
        Assert.IsFalse(board.IsUnread(1));
    }

    [Test]
    public void 이미_읽은_공지를_다시_읽으면_false다()
    {
        // 준비: 1을 읽은 공지판
        NoticeBoard board = CreateBoard(new long[0], 1);
        board.TryMarkAsRead(1);

        // 실행: 다시 읽음 처리한다
        bool changed = board.TryMarkAsRead(1);

        // 확인: false다
        Assert.IsFalse(changed);
    }

    [Test]
    public void 내용이_바뀐_목록으로_교체해도_읽음이_유지된다()
    {
        // 준비: 1을 읽은 공지판
        NoticeBoard board = CreateBoard(new long[0], 1);
        board.TryMarkAsRead(1);

        // 실행: id 1의 제목·내용을 바꾼 목록으로 교체한다
        board.Replace(new List<Notice> { new Notice(1, "새 제목", "Notice", "새 내용") });

        // 확인: 여전히 읽음이다
        Assert.IsFalse(board.IsUnread(1));
    }

    [Test]
    public void 겹친_읽은_id로_만들어도_예외가_없다()
    {
        // 준비 및 실행: 읽은 id {1, 1, 2}로 만든다
        NoticeBoard board = CreateBoard(new long[] { 1, 1, 2 }, 1, 2);

        // 확인: 1, 2가 읽음이다
        Assert.IsFalse(board.IsUnread(1));
        Assert.IsFalse(board.IsUnread(2));
    }

    [Test]
    public void 읽은_id_목록이_null이면_모두_안_읽음이다()
    {
        // 준비 및 실행: 깨진 저장값(null)으로 만든다
        NoticeBoard board = CreateBoard(null, 1, 2);

        // 확인: 모두 안 읽음이다
        Assert.IsTrue(board.IsUnread(1));
        Assert.IsTrue(board.IsUnread(2));
    }
}
