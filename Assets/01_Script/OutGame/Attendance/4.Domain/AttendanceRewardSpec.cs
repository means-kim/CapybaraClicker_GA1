using System;
using UnityEngine;

// 출석 보상 한 줄의 기획 값(재화 종류, 양). Inspector로 넣고 코드에서는 읽기만 한다.
[Serializable]
public class AttendanceRewardSpec
{
    [SerializeField] private CurrencyType _currencyType = CurrencyType.Gem;
    [SerializeField] private double _amount;

    // Inspector(SO 직렬화)가 기본값으로 만들 때 쓰는 생성자
    public AttendanceRewardSpec()
    {
    }

    // 코드에서 값을 정해 만들 때 쓰는 생성자. 값이 올바른지는 Attendance 생성자가 검사한다.
    public AttendanceRewardSpec(CurrencyType currencyType, double amount)
    {
        // 받은 값을 그대로 담는다
        _currencyType = currencyType;
        _amount = amount;
    }

    public CurrencyType CurrencyType => _currencyType;

    public double Amount => _amount;
}
