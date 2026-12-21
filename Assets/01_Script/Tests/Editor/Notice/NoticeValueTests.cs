using NUnit.Framework;

// 공지 값 객체가 빈 값을 정리하고 한 줄 요약을 만드는지 확인하는 EditMode 테스트
public class NoticeValueTests
{
    [Test]
    public void 제목과_내용이_null이어도_빈_문자열이_된다()
    {
        // 준비: 제목 null, 내용 null

        // 실행: 공지를 만든다
        Notice notice = new Notice(1, null, "Notice", null);

        // 확인: 예외 없이 모두 빈 문자열이다
        Assert.AreEqual(string.Empty, notice.Title);
        Assert.AreEqual(string.Empty, notice.Description);
        Assert.AreEqual(string.Empty, notice.Summary);
    }

    [Test]
    public void 요약은_줄바꿈을_공백으로_바꾼다()
    {
        // 준비: 줄바꿈이 섞인 내용
        Notice notice = new Notice(1, "제목", "Notice", "a\nb\r\nc");

        // 실행: 요약을 읽는다
        string summary = notice.Summary;

        // 확인: 줄바꿈마다 공백 하나다
        Assert.AreEqual("a b c", summary);
    }
}
