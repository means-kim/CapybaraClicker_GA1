using System.Collections.Generic;
using Cysharp.Threading.Tasks;

// Supabase notices 테이블을 읽어 Notice 목록으로 바꾸는 저장소
public class SupabaseNoticeRepository : INoticeRepository
{
    public async UniTask<IReadOnlyList<Notice>> LoadAllAsync()
    {
        // 서버에서 행을 모두 읽는다. 실패하면 예외가 그대로 올라간다
        List<NoticeDto> dtos = await SupabaseApi.GetAllAsync<NoticeDto>();

        // 행마다 값 객체로 바꾼다
        List<Notice> notices = new List<Notice>(dtos.Count);
        foreach (NoticeDto dto in dtos)
        {
            notices.Add(new Notice(dto.Id, dto.Title, dto.Type, dto.Description));
        }

        return notices;
    }
}
