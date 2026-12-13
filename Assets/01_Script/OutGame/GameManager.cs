using UnityEngine;

// 골드·젬과 클릭 파워·자동 파워 같은 게임 전역 값을 관리하는 클래스
public class GameManager : SingletonBehaviour<GameManager>
{
    [SerializeField] private double _clickPower = 1f;
    [SerializeField] private double _autoPower = 1f;

    [SerializeField] private double _gold;
    [SerializeField] private double _gem;

    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;

    public double Gold => _gold;
    public double Gem => _gem;

    public void AddGold(double amount)
    {
        // 0 이하의 값은 무시한다
        if (amount <= 0)
        {
            return;
        }

        // 골드를 더한다
        _gold += amount;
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
        return true;
    }
}
