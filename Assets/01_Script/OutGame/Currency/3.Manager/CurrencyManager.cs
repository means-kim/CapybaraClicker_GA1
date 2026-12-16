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
    // B: Browse
    // R: Read
    // E: Edit
    // A: Add
    // D: Delete

    private readonly Currency[] _balances = new Currency[(int)CurrencyType.Count];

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
        // _repository = new PlayerPrefsCurrencyRepository();
        
        // 통합 저장소를 쓴다.
        _repository = PlayerDataManager.Instance.CurrencyRepository;
        
        for (int i = 0; i < (int)CurrencyType.Count; i++)
        {
            CurrencyType type = (CurrencyType)i;
            double saved = _repository.Load(type);

            // 저장된 값이 음수·NaN·무한대처럼 재화가 될 수 없으면 0으로 시작한다
            bool isValid = saved >= 0 && !double.IsInfinity(saved);
            _balances[i] = new Currency(type, isValid ? saved : 0);
        }
    }

    public Currency Get(CurrencyType type) => _balances[(int)type];

    // 골드나 젬이 바뀌면 알린다. 받는 쪽은 Get으로 값을 읽는다
    public event Action OnCurrencyChanged;

    public void Add(Currency amount)
    {
        // 0은 무시한다
        if (amount.IsZero)
        {
            return;
        }

        // 같은 종류의 잔액에 더한다
        int index = (int)amount.Type;
        _balances[index] += amount;

        // 바뀐 잔액을 저장한다
        _repository.Save(_balances[index]);

        // 재화가 바뀌었음을 알린다
        OnCurrencyChanged?.Invoke();
    }

    public bool TrySpend(Currency cost)
    {
        // 0이거나 잔액이 모자라면 쓰지 않는다
        int index = (int)cost.Type;
        if (cost.IsZero || _balances[index] < cost)
        {
            return false;
        }

        // 같은 종류의 잔액에서 뺀다
        _balances[index] -= cost;

        // 바뀐 잔액을 저장한다
        _repository.Save(_balances[index]);

        // 재화가 바뀌었음을 알린다
        OnCurrencyChanged?.Invoke();
        return true;
    }
}
