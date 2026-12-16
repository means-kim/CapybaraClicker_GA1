// 플레이어 데이터를 메모리에 캐싱해 두고 재화와 업그레이드 레벨을 저장하고 불러오는 저장소

using UnityEngine;

public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // 캐싱하고 있는 플레이어 데이터
    private readonly PlayerData _data = new PlayerData();

    public void Save(Currency balance)
    {
        Debug.Log("저장");
        
        // 재화 종류를 키로 잔액을 덮어쓴다
        _data.currencies[balance.Type] = balance.Amount;
    }

    public double Load(CurrencyType type)
    {
        // 저장된 잔액이 있으면 돌려주고, 없으면 0으로 시작한다
        if (_data.currencies.TryGetValue(type, out double balance))
        {
            return balance;
        }

        return 0;
    }

    public void Save(UpgradeType type, int level)
    {
        Debug.Log("저장");
        // 업그레이드 종류를 키로 레벨을 덮어쓴다
        _data.upgrades[type] = level;
    }

    public int Load(UpgradeType type)
    {
        // 저장된 레벨이 있으면 정수로 돌려주고, 없으면 레벨 0으로 시작한다
        if (_data.upgrades.TryGetValue(type, out double level))
        {
            return (int)level;
        }

        return 0;
    }
}
