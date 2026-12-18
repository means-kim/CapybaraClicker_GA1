using System.Collections.Generic;
using Newtonsoft.Json;

// 서버가 보내는 업그레이드 기획 값 목록 전체를 감싸는 DTO
public class UpgradeSpecTableDto
{
    [JsonProperty("upgrade_specs")]
    public List<UpgradeSpecDto> UpgradeSpecs { get; private set; }
}
