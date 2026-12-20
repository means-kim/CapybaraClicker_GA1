using System;
using System.Collections.Generic;

// 출석 보상 7줄을 검사해 들고 있고, 칸마다 받을 보상을 돌려주는 출석 엔티티
public class Attendance
{
    // 한 판의 칸 수
    public const int SlotCount = 7;

    // 기획 데이터. 만든 뒤에는 바뀌지 않도록 복사해 둔다
    private readonly AttendanceRewardSpec[] _rewards;

    public Attendance(IReadOnlyList<AttendanceRewardSpec> rewards)
    {
        // 보상 테이블이 없으면 만들 수 없다
        if (rewards == null)
        {
            throw new ArgumentNullException(nameof(rewards), "출석 보상 테이블이 없습니다.");
        }

        // 정확히 7줄이어야 한다
        if (rewards.Count != SlotCount)
        {
            throw new ArgumentException($"출석 보상 테이블은 {SlotCount}줄이어야 합니다. 지금 {rewards.Count}줄입니다.", nameof(rewards));
        }

        // 줄마다 재화 종류와 양을 검사한다
        for (int i = 0; i < rewards.Count; i++)
        {
            AttendanceRewardSpec reward = rewards[i];
            int day = i + 1;

            // 빈 줄은 쓸 수 없다
            if (reward == null)
            {
                throw new ArgumentException($"{day}일차 출석 보상이 비어 있습니다.", nameof(rewards));
            }

            // Count나 정의되지 않은 재화 종류는 쓸 수 없다
            if (reward.CurrencyType < 0 || reward.CurrencyType >= CurrencyType.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(rewards), reward.CurrencyType, $"{day}일차 출석 보상의 재화 종류가 정의되지 않았습니다.");
            }

            // 양은 0보다 큰 유한한 값이어야 한다
            if (!(reward.Amount > 0) || double.IsInfinity(reward.Amount))
            {
                throw new ArgumentOutOfRangeException(nameof(rewards), reward.Amount, $"{day}일차 출석 보상의 양은 0보다 큰 유한한 값이어야 합니다.");
            }
        }

        // 검사를 통과한 목록을 복사해 둔다
        _rewards = new AttendanceRewardSpec[rewards.Count];
        for (int i = 0; i < rewards.Count; i++)
        {
            _rewards[i] = rewards[i];
        }
    }

    // index번 칸(0부터, 0이 1일차)의 보상을 재화 값으로 돌려준다
    public Currency GetReward(int index)
    {
        // 칸 번호는 0부터 6까지다
        if (index < 0 || index >= SlotCount)
        {
            throw new ArgumentOutOfRangeException(nameof(index), index, $"칸 번호는 0부터 {SlotCount - 1}까지여야 합니다.");
        }

        // 그 칸의 기획 값을 재화로 바꾼다
        AttendanceRewardSpec reward = _rewards[index];
        return new Currency(reward.CurrencyType, reward.Amount);
    }
}
