// 플레이어 데이터를 메모리에 캐싱해 두고 재화와 업그레이드 레벨을 저장하고 불러오는 저장소

using System;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // 캐싱하고 있는 플레이어 데이터
    private PlayerData _data = new PlayerData();

    private string _token;

    public PlayerDataRepository(string token)
    {
        _token = token;
    }
    
    // 서버 로드/저장
    public async UniTask LoadAsync()
    {
        ServerRespons respons = await ServerApi.GetAsync("/player", _token);

        if (respons.IsSuccess)
        {
            _data = JsonConvert.DeserializeObject<PlayerData>(respons.Body);
        }
        else
        {
            // 실패 한다면
            throw new Exception("서버 데이터 로드에 실패했습니다.");
        }
    }

    public async UniTask SaveAsync()
    {
        string json = JsonConvert.SerializeObject(_data, Formatting.Indented);
        ServerRespons respons = await ServerApi.PostAsync("/player", json, _token);
        if (respons.IsSuccess)
        {
            Debug.Log("서버 저장 완료!");
        }
        else
        {
            Debug.Log("서버 저장 실패!");
        }
    }

    void ICurrencyRepository.Save(Currency balance)
    {
        Debug.Log("저장");
        
        // 재화 종류를 키로 잔액을 덮어쓴다
        _data.currencies[balance.Type] = balance.Amount;

        SaveAsync().Forget();
    }

    double ICurrencyRepository.Load(CurrencyType type)
    {
        // 저장된 잔액이 있으면 돌려주고, 없으면 0으로 시작한다
        if (_data.currencies.TryGetValue(type, out double balance))
        {
            return balance;
        }

        return 0;
    }

    void IUpgradeRepository.Save(UpgradeType type, int level)
    {
        Debug.Log("저장");
        // 업그레이드 종류를 키로 레벨을 덮어쓴다
        _data.upgrades[type] = level;

        SaveAsync().Forget();
    }

    int IUpgradeRepository.Load(UpgradeType type)
    {
        // 저장된 레벨이 있으면 정수로 돌려주고, 없으면 레벨 0으로 시작한다
        if (_data.upgrades.TryGetValue(type, out double level))
        {
            return (int)level;
        }

        return 0;
    }
}
