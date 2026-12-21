using System.Collections.Generic;

// 읽은 공지 id를 저장하고 불러오는 약속. 저장값이 깨졌으면 불러올 때 null을 돌려준다.
public interface INoticeReadRepository
{
    IReadOnlyList<long> LoadReadIds();
    void SaveReadIds(IEnumerable<long> readIds);
}
