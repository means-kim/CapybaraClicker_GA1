// 공지 종류. DB의 type 문자열과 같은 이름을 쓴다
public enum NoticeType
{
    Notice,
    Event,
    Update,
}

// 공지 종류와 문자열·태그 문구 사이를 바꾸는 변환
public static class NoticeTypeConverter
{
    // DB의 type 문자열을 종류로 바꾼다. 정확히 같을 때만 바꾸고 그 밖은 Notice다
    public static NoticeType Parse(string text)
    {
        switch (text)
        {
            case "Event":
                return NoticeType.Event;
            case "Update":
                return NoticeType.Update;
            default:
                return NoticeType.Notice;
        }
    }

    // 종류를 태그에 적는 문구로 바꾼다
    public static string ToTagText(this NoticeType type)
    {
        switch (type)
        {
            case NoticeType.Event:
                return "이벤트";
            case NoticeType.Update:
                return "업데이트";
            default:
                return "공지";
        }
    }
}
