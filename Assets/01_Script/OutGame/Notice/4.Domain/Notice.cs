// 공지 하나의 id·제목·종류·내용을 들고, 한 줄 요약을 계산하는 값 객체
public sealed class Notice
{
    public long Id { get; }
    public string Title { get; }
    public NoticeType Type { get; }
    public string Description { get; }

    // 내용의 줄바꿈을 공백으로 바꾼 한 줄
    public string Summary { get; }

    public Notice(long id, string title, string type, string description)
    {
        Id = id;

        // null 제목과 내용은 빈 문자열로 바꾼다
        Title = title ?? string.Empty;
        Description = description ?? string.Empty;

        // 종류 문자열은 알 수 없으면 Notice로 바꾼다
        Type = NoticeTypeConverter.Parse(type);

        // 줄바꿈(\r\n, \n, \r)을 공백 하나로 바꿔 한 줄 요약을 만든다
        Summary = Description.Replace("\r\n", " ").Replace('\n', ' ').Replace('\r', ' ');
    }
}
