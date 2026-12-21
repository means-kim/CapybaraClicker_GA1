using System.Collections.Generic;
using NUnit.Framework;

// 공지판의 정렬과 ErrorText 표시 규칙을 확인하는 EditMode 테스트
public class NoticeBoardTests
{
    private static Notice CreateNotice(long id)
    {
        return new Notice(id, "제목" + id, "Notice", "내용" + id);
    }

    [Test]
    public void 교체하면_id_큰_것부터_정렬된다()
    {
        // 준비: 빈 공지판, id 2, 5, 1인 공지
        NoticeBoard board = new NoticeBoard();
        List<Notice> notices = new List<Notice> { CreateNotice(2), CreateNotice(5), CreateNotice(1) };

        // 실행: 교체한다
        board.Replace(notices);

        // 확인: 5, 2, 1 순서다
        Assert.AreEqual(3, board.Notices.Count);
        Assert.AreEqual(5, board.Notices[0].Id);
        Assert.AreEqual(2, board.Notices[1].Id);
        Assert.AreEqual(1, board.Notices[2].Id);
    }

    [Test]
    public void 새_공지판은_오류를_보이지_않는다()
    {
        // 준비: 새 공지판
        NoticeBoard board = new NoticeBoard();

        // 실행: 아무것도 하지 않는다

        // 확인: 첫 읽기 전이라 오류를 켜지 않는다
        Assert.IsFalse(board.ShowsError);
    }

    [Test]
    public void 처음_읽기가_실패하면_오류를_보이고_목록은_비어_있다()
    {
        // 준비: 새 공지판
        NoticeBoard board = new NoticeBoard();

        // 실행: 읽기 실패를 적는다
        board.MarkLoadFailed();

        // 확인: 오류가 켜지고 목록은 0개다
        Assert.IsTrue(board.ShowsError);
        Assert.AreEqual(0, board.Notices.Count);
    }

    [Test]
    public void 받은_뒤_읽기가_실패하면_오류는_꺼진_채_목록이_유지된다()
    {
        // 준비: 공지 3개로 교체한 공지판
        NoticeBoard board = new NoticeBoard();
        board.Replace(new List<Notice> { CreateNotice(1), CreateNotice(2), CreateNotice(3) });

        // 실행: 읽기 실패를 적는다
        board.MarkLoadFailed();

        // 확인: 오류는 꺼져 있고 목록 3개가 그대로다
        Assert.IsFalse(board.ShowsError);
        Assert.AreEqual(3, board.Notices.Count);
    }

    [Test]
    public void 공지_0개로_교체해도_오류는_꺼진다()
    {
        // 준비: 새 공지판
        NoticeBoard board = new NoticeBoard();

        // 실행: 공지 0개로 교체한다
        board.Replace(new List<Notice>());

        // 확인: 오류는 꺼져 있고 목록은 0개다
        Assert.IsFalse(board.ShowsError);
        Assert.AreEqual(0, board.Notices.Count);
    }

    [Test]
    public void 처음_실패한_뒤_교체하면_오류가_꺼진다()
    {
        // 준비: 첫 읽기가 실패한 공지판
        NoticeBoard board = new NoticeBoard();
        board.MarkLoadFailed();

        // 실행: 공지 2개로 교체한다
        board.Replace(new List<Notice> { CreateNotice(1), CreateNotice(2) });

        // 확인: 오류가 꺼진다
        Assert.IsFalse(board.ShowsError);
    }
}
