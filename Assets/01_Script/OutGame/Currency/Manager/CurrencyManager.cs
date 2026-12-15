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

        // 재화가 바뀌었음을 알린다
        OnCurrencyChanged?.Invoke();
        return true;
    }
}
