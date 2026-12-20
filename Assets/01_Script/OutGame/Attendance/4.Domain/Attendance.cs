using System;
using System.Collections.Generic;

// 출석 보상 7줄과 받은 칸 수·마지막 수령일을 들고, 오늘 받을 수 있는지와 칸 상태를 계산하는 출석 엔티티
public class Attendance : IReadOnlyAttendance
{
    // 한 판의 칸 수
    public const int SlotCount = 7;

    // 기획 데이터. 만든 뒤에는 바뀌지 않도록 복사해 둔다
    private readonly AttendanceRewardSpec[] _rewards;

    // 이번 판에서 받은 칸 수(0~7)
    public int ClaimedCount { get; private set; }

    // 마지막 수령일(날짜만). 받은 적이 없으면 null이다
    public DateTime? LastClaimDate { get; private set; }

    // 받은 적 없는 처음 상태로 만든다
    public Attendance(IReadOnlyList<AttendanceRewardSpec> rewards)
        : this(rewards, 0, null)
    {
    }

    public Attendance(IReadOnlyList<AttendanceRewardSpec> rewards, int claimedCount, DateTime? lastClaimDate)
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

        // 받은 칸 수는 0부터 7까지다
        if (claimedCount < 0 || claimedCount > SlotCount)
        {
            throw new ArgumentOutOfRangeException(nameof(claimedCount), claimedCount, $"받은 칸 수는 0부터 {SlotCount}까지여야 합니다.");
        }

        // 받은 칸이 있으면 수령일이 있고, 받은 칸이 없으면 수령일도 없어야 한다
        if ((claimedCount > 0) != lastClaimDate.HasValue)
        {
            throw new ArgumentException($"받은 칸 수({claimedCount})와 마지막 수령일({lastClaimDate})이 서로 맞지 않습니다.", nameof(lastClaimDate));
        }

        // 검사를 통과한 목록을 복사해 둔다
        _rewards = new AttendanceRewardSpec[rewards.Count];
        for (int i = 0; i < rewards.Count; i++)
        {
            _rewards[i] = rewards[i];
        }

        // 출석 기록을 담는다. 수령일은 날짜만 남긴다
        ClaimedCount = claimedCount;
        LastClaimDate = lastClaimDate?.Date;
    }

    // 저장값으로 출석을 복원한다. 값이 없거나, 받은 칸이 0~7 밖이거나, 두 값이 서로 맞지 않으면 처음 상태로 만든다
    public static Attendance Restore(IReadOnlyList<AttendanceRewardSpec> rewards, int? claimedCount, DateTime? lastClaimDate)
    {
        // 받은 칸 수가 없거나 0~7 밖이면 처음 상태다
        if (!claimedCount.HasValue || claimedCount.Value < 0 || claimedCount.Value > SlotCount)
        {
            return new Attendance(rewards);
        }

        // 받은 칸이 있는데 수령일이 없거나, 받은 칸이 없는데 수령일이 있으면 처음 상태다
        if ((claimedCount.Value > 0) != lastClaimDate.HasValue)
        {
            return new Attendance(rewards);
        }

        // 수령일이 오늘보다 미래여도 깨진 값으로 보지 않고 그대로 담는다
        return new Attendance(rewards, claimedCount.Value, lastClaimDate);
    }

    // 받은 적이 없거나 오늘이 마지막 수령일보다 뒤면 받을 수 있다
    public bool CanClaim(DateTime today)
    {
        // 받은 적이 없으면 받을 수 있다
        if (!LastClaimDate.HasValue)
        {
            return true;
        }

        // 날짜만 비교해 오늘이 마지막 수령일보다 뒤인지 본다. 시계가 거꾸로 가 오늘이 앞이면 받을 수 없다
        return today.Date > LastClaimDate.Value;
    }

    // index번 칸(0부터)이 받은 칸인지, 오늘 받을 칸인지, 아직 오지 않은 칸인지 돌려준다
    public AttendanceSlotState GetSlotState(int index, DateTime today)
    {
        // 칸 번호는 0부터 6까지다
        if (index < 0 || index >= SlotCount)
        {
            throw new ArgumentOutOfRangeException(nameof(index), index, $"칸 번호는 0부터 {SlotCount - 1}까지여야 합니다.");
        }

        // 7일차 다음 날이면 판을 비운 받은 칸 수로 본다
        int boardClaimedCount = GetBoardClaimedCount(today);

        // 받은 칸 수보다 앞 칸은 받은 칸이다
        if (index < boardClaimedCount)
        {
            return AttendanceSlotState.Claimed;
        }

        // 받은 칸 바로 다음 칸은 오늘 받을 수 있을 때만 오늘 칸이다
        if (index == boardClaimedCount && CanClaim(today))
        {
            return AttendanceSlotState.Ready;
        }

        // 나머지는 아직 오지 않은 칸이다
        return AttendanceSlotState.Waiting;
    }

    // 오늘 받을 수 있으면 다음 칸을 받은 칸으로 바꾸고 그 칸의 보상을 돌려준다
    public bool TryClaim(DateTime today, out Currency reward)
    {
        // 받을 수 없으면 아무것도 바꾸지 않는다
        if (!CanClaim(today))
        {
            reward = default;
            return false;
        }

        // 7일차 다음 날이면 판을 비운 뒤 다음 칸 하나의 보상을 고른다. 빠진 날이 있어도 한 칸만 받는다
        int boardClaimedCount = GetBoardClaimedCount(today);
        reward = GetReward(boardClaimedCount);

        // 받은 칸을 하나 늘리고 오늘을 마지막 수령일로 적는다
        ClaimedCount = boardClaimedCount + 1;
        LastClaimDate = today.Date;
        return true;
    }

    // 오늘 기준 이번 판의 받은 칸 수. 7칸을 다 받았고 오늘 받을 수 있으면(7일차 다음 날 이후) 판을 비워 0으로 본다
    private int GetBoardClaimedCount(DateTime today)
    {
        // 7칸을 모두 받았고 날짜가 지났으면 새 판이다
        if (ClaimedCount == SlotCount && CanClaim(today))
        {
            return 0;
        }

        // 그 밖에는 저장된 받은 칸 수 그대로다
        return ClaimedCount;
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
