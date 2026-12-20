using System;
using System.Collections.Generic;
using NUnit.Framework;

// 처음 출석 받기와 같은 날 다시 받기, 칸 상태를 확인하는 EditMode 테스트
public class AttendanceClaimTests
{
    // 스펙 2장의 시작 값 7줄(젬 10, 젬 20, 골드 100,000, 젬 50, 젬 100, 젬 500, 젬 1,000)
    private static List<AttendanceRewardSpec> CreateStartTable()
    {
        return new List<AttendanceRewardSpec>
        {
            new AttendanceRewardSpec(CurrencyType.Gem, 10),
            new AttendanceRewardSpec(CurrencyType.Gem, 20),
            new AttendanceRewardSpec(CurrencyType.Gold, 100000),
            new AttendanceRewardSpec(CurrencyType.Gem, 50),
            new AttendanceRewardSpec(CurrencyType.Gem, 100),
            new AttendanceRewardSpec(CurrencyType.Gem, 500),
            new AttendanceRewardSpec(CurrencyType.Gem, 1000),
        };
    }

    [Test]
    public void 받은_적_없는_출석은_받을_수_있고_1번_칸만_Ready다()
    {
        // 준비: 받은 칸 0, 수령일 없음
        Attendance attendance = new Attendance(CreateStartTable(), 0, null);
        DateTime today = new DateTime(2026, 12, 20);

        // 실행: 오늘 받을 수 있는지와 칸 상태를 묻는다
        bool canClaim = attendance.CanClaim(today);
        AttendanceSlotState[] states = new AttendanceSlotState[Attendance.SlotCount];
        for (int i = 0; i < states.Length; i++)
        {
            states[i] = attendance.GetSlotState(i, today);
        }

        // 확인: 받을 수 있고, 1번 칸이 Ready, 나머지는 Waiting이다
        Assert.IsTrue(canClaim);
        CollectionAssert.AreEqual(
            new[]
            {
                AttendanceSlotState.Ready,
                AttendanceSlotState.Waiting,
                AttendanceSlotState.Waiting,
                AttendanceSlotState.Waiting,
                AttendanceSlotState.Waiting,
                AttendanceSlotState.Waiting,
                AttendanceSlotState.Waiting,
            },
            states);
    }

    [Test]
    public void 받은_적_없는_출석을_받으면_1일차_젬_10을_받고_기록이_바뀐다()
    {
        // 준비: 받은 적 없는 출석
        Attendance attendance = new Attendance(CreateStartTable(), 0, null);

        // 실행: 2026-12-20에 받는다
        bool claimed = attendance.TryClaim(new DateTime(2026, 12, 20), out Currency reward);

        // 확인: 성공하고, 받은 칸 1, 마지막 수령일 2026-12-20, 보상 젬 10이다
        Assert.IsTrue(claimed);
        Assert.AreEqual(1, attendance.ClaimedCount);
        Assert.AreEqual(new DateTime(2026, 12, 20), attendance.LastClaimDate);
        Assert.AreEqual(new Currency(CurrencyType.Gem, 10), reward);
    }

    [Test]
    public void 같은_날_다시_받으면_실패하고_값이_바뀌지_않는다()
    {
        // 준비: 2026-12-20에 1일차를 받았다
        Attendance attendance = new Attendance(CreateStartTable(), 0, null);
        attendance.TryClaim(new DateTime(2026, 12, 20), out _);

        // 실행: 같은 날 다시 받는다
        bool claimed = attendance.TryClaim(new DateTime(2026, 12, 20), out _);

        // 확인: 실패하고 받은 칸 1, 마지막 수령일 2026-12-20 그대로다
        Assert.IsFalse(claimed);
        Assert.AreEqual(1, attendance.ClaimedCount);
        Assert.AreEqual(new DateTime(2026, 12, 20), attendance.LastClaimDate);
    }

    [Test]
    public void 받은_날_칸_상태는_1번_칸만_Claimed이고_Ready인_칸이_없다()
    {
        // 준비: 2026-12-20에 1일차를 받았다
        Attendance attendance = new Attendance(CreateStartTable(), 0, null);
        DateTime today = new DateTime(2026, 12, 20);
        attendance.TryClaim(today, out _);

        // 실행: 같은 날 칸 상태를 묻는다
        AttendanceSlotState[] states = new AttendanceSlotState[Attendance.SlotCount];
        for (int i = 0; i < states.Length; i++)
        {
            states[i] = attendance.GetSlotState(i, today);
        }

        // 확인: 1번 칸 Claimed, 나머지 Waiting이고 Ready인 칸이 없다
        CollectionAssert.AreEqual(
            new[]
            {
                AttendanceSlotState.Claimed,
                AttendanceSlotState.Waiting,
                AttendanceSlotState.Waiting,
                AttendanceSlotState.Waiting,
                AttendanceSlotState.Waiting,
                AttendanceSlotState.Waiting,
                AttendanceSlotState.Waiting,
            },
            states);
        CollectionAssert.DoesNotContain(states, AttendanceSlotState.Ready);
    }
}
