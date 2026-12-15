using UnityEngine;
using System;

public enum CurrencyType
{
    Gold,
    Gem,
    
    Count
}

public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{ 
    // 매니저의 역할은 재화 데이터들을 관리(BREAD)

    private readonly double[] _balances = new double[(int)CurrencyType.Count];

    // 재화를 저장하고 불러오는 저장소
    private ICurrencyRepository _repository;

    protected override void Awake()
    {
        base.Awake();

        // 중복 인스턴스로 제거될 때는 불러오지 않는다
        if (Instance != this)
        {
            return;
        }

        // PlayerPrefs 저장소를 만들고 재화마다 저장된 잔액을 불러온다
        _repository = new PlayerPrefsCurrencyRepository();
        for (int i = 0; i < (int)CurrencyType.Count; i++)
        {
            _balances[i] = _repository.Load((CurrencyType)i);
        }
    }

    public double Get(CurrencyType type) => _balances[(int)type];
    
    // 골드나 젬이 바뀌면 알린다. 받는 쪽은 Gold·Gem 프로퍼티로 값을 읽는다
    public event Action OnCurrencyChanged;
    
    public void Add(CurrencyType type, double amount)
    {
        // 0 이하의 값은 무시한다
        if (amount <= 0)
        {
            return;
        }

        // 골드를 더한다
        _balances[(int)type] += amount;

        // 바뀐 잔액을 저장한다
        _repository.Save(type, _balances[(int)type]);

        // 재화가 바뀌었음을 알린다
        OnCurrencyChanged?.Invoke();
    }

    public bool TrySpend(CurrencyType type, double amount)
    {
        // 0 이하이거나 골드가 모자라면 쓰지 않는다
        if (amount <= 0 || Get(type) < amount)
        {
            return false;
        }

        // 골드를 뺀다
        _balances[(int)type] -= amount;

        // 바뀐 잔액을 저장한다
        _repository.Save(type, _balances[(int)type]);

        // 재화가 바뀌었음을 알린다
        OnCurrencyChanged?.Invoke();
        return true;
    }
}
