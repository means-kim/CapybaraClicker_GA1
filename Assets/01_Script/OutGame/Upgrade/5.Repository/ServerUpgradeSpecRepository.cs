using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;

// 게임 서버에서 업그레이드 기획 값 목록을 받아 UpgradeSpec으로 바꿔 들고 있는 저장소
public class ServerUpgradeSpecRepository : IUpgradeSpecRepository
{
    private const string TablePath = "/tables/upgrade_spec";

    // 서버에서 받아 UpgradeSpec으로 바꾼 목록
    private readonly List<UpgradeSpec> _specs = new List<UpgradeSpec>();

    public async UniTask LoadAsync()
    {
        // 서버에 업그레이드 기획 값 목록을 요청한다
        ServerRespons respons = await ServerApi.GetAsync(TablePath);
        if (!respons.IsSuccess)
        {
            throw new Exception($"업그레이드 기획 값을 불러오지 못했습니다. (상태 코드: {respons.StatusCode})");
        }

        // 응답 본문을 DTO로 바꾼다
        UpgradeSpecTableDto table = JsonConvert.DeserializeObject<UpgradeSpecTableDto>(respons.Body);
        if (table?.UpgradeSpecs == null)
        {
            throw new Exception("업그레이드 기획 값 응답에 upgrade_specs가 없습니다.");
        }

        // DTO 한 줄씩 UpgradeSpec으로 바꿔 서버가 보낸 순서(number 순)대로 담는다
        _specs.Clear();
        foreach (UpgradeSpecDto dto in table.UpgradeSpecs)
        {
            _specs.Add(new UpgradeSpec(
                dto.Type,
                dto.DisplayName,
                dto.DescriptionFormat,
                dto.CostCurrencyType,
                dto.BaseCost,
                dto.CostGrowthRate,
                dto.EffectPerLevel,
                dto.MaxLevel));
        }
    }

    public IReadOnlyList<UpgradeSpec> LoadAll() => _specs;
}
