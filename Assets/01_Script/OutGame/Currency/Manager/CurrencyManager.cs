using UnityEngine;
using System;

public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{ 
    private double _gold;
    private double _gem;
    
    public double Gold => _gold;
    public double Gem => _gem;
    
    // 골드나 젬이 바뀌면 알린다. 받는 쪽은 Gold·Gem 프로퍼티로 값을 읽는다
    public event Action OnCurrencyChanged;
    
    public void AddGold(double amount)
    {
        // 0 이하의 값은 무시한다
        if (amount <= 0)
        {
            return;
        }

        // 골드를 더한다
        _gold += amount;
        Debug.Log($"Gold: {_gold}");

        // 재화가 바뀌었음을 알린다
        OnCurrencyChanged?.Invoke();
    }

    public bool TrySpendGold(double amount)
    {
        // 0 이하이거나 골드가 모자라면 쓰지 않는다
        if (amount <= 0 || _gold < amount)
        {
            return false;
        }

        // 골드를 뺀다
        _gold -= amount;

        // 재화가 바뀌었음을 알린다
        OnCurrencyChanged?.Invoke();
        return true;
    }

    public void AddGem(double amount)
    {
        // 0 이하의 값은 무시한다
        if (amount <= 0)
        {
            return;
        }

        // 젬을 더한다
        _gem += amount;

        // 재화가 바뀌었음을 알린다
        OnCurrencyChanged?.Invoke();
    }

    public bool TrySpendGem(double amount)
    {
        // 0 이하이거나 젬이 모자라면 쓰지 않는다
        if (amount <= 0 || _gem < amount)
        {
            return false;
        }

        // 젬을 뺀다
        _gem -= amount;

        // 재화가 바뀌었음을 알린다
        OnCurrencyChanged?.Invoke();
        return true;
    }
}
