using System.Collections.Generic;

// 업그레이드 기획 값(UpgradeSpec) 목록을 불러오는 저장소 약속
public interface IUpgradeSpecRepository
{
    // 불러 둔 기획 값 목록을 돌려준다
    IReadOnlyList<UpgradeSpec> LoadAll();
}
