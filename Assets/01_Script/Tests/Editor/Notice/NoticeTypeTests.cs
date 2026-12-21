using NUnit.Framework;

// 공지 종류 문자열과 태그 문구 변환을 확인하는 EditMode 테스트
public class NoticeTypeTests
{
    [TestCase("Notice", NoticeType.Notice)]
    [TestCase("Event", NoticeType.Event)]
    [TestCase("Update", NoticeType.Update)]
    public void 정확한_종류_문자열은_그_종류로_바뀐다(string text, NoticeType expected)
    {
        // 준비: 정확한 종류 문자열

        // 실행: 종류로 바꾼다
        NoticeType actual = NoticeTypeConverter.Parse(text);

        // 확인: 각각 같은 종류다
        Assert.AreEqual(expected, actual);
    }

    [TestCase("notice")]
    [TestCase("EVENT")]
    [TestCase("Foo")]
    [TestCase("")]
    [TestCase(null)]
    public void 알_수_없는_종류_문자열은_Notice가_된다(string text)
    {
        // 준비: 대소문자가 다르거나 모르는 값, 빈 값, null

        // 실행: 종류로 바꾼다
        NoticeType actual = NoticeTypeConverter.Parse(text);

        // 확인: 모두 Notice다
        Assert.AreEqual(NoticeType.Notice, actual);
    }

    [TestCase(NoticeType.Notice, "공지")]
    [TestCase(NoticeType.Event, "이벤트")]
    [TestCase(NoticeType.Update, "업데이트")]
    public void 종류마다_태그_문구가_정해져_있다(NoticeType type, string expected)
    {
        // 준비: 세 종류

        // 실행: 태그 문구를 묻는다
        string actual = type.ToTagText();

        // 확인: 각각 정해진 문구다
        Assert.AreEqual(expected, actual);
    }
}
