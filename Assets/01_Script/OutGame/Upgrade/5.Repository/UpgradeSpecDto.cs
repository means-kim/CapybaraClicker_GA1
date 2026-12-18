using Newtonsoft.Json;

// 서버가 보내는 업그레이드 기획 값 한 줄을 담는 DTO
public class UpgradeSpecDto
{
    [JsonProperty("number")]
    public int Number { get; private set; }

    [JsonProperty("type")]
    public UpgradeType Type { get; private set; }

    [JsonProperty("display_name")]
    public string DisplayName { get; private set; }

    [JsonProperty("description_format")]
    public string DescriptionFormat { get; private set; }

    [JsonProperty("cost_currency_type")]
    public CurrencyType CostCurrencyType { get; private set; }

    [JsonProperty("base_cost")]
    public double BaseCost { get; private set; }

    [JsonProperty("cost_growth_rate")]
    public double CostGrowthRate { get; private set; }

    [JsonProperty("effect_per_level")]
    public double EffectPerLevel { get; private set; }

    [JsonProperty("max_level")]
    public int MaxLevel { get; private set; }
}
