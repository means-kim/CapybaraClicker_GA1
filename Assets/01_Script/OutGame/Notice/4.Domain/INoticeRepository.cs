using System.Collections.Generic;
using Cysharp.Threading.Tasks;

// 공지 목록을 읽어 오는 약속. 실패하면 예외를 올린다.
public interface INoticeRepository
{
    UniTask<IReadOnlyList<Notice>> LoadAllAsync();
}
