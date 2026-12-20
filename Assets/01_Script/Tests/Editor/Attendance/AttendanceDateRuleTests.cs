using System;
using System.Collections.Generic;
using NUnit.Framework;

// 다음 날·며칠 뒤 받기, 7일 주기와 판 비우기, 시계 역행 규칙을 확인하는 EditMode 테스트
public class AttendanceDateRuleTests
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
    public void 다음_날에는_2번_칸이_Ready이고_받으면_젬_20이다()
    {
        // 준비: 2026-12-20에 1일차를 받았다
        Attendance attendance = new Attendance(CreateStartTable(), 1, new DateTime(2026, 12, 20));
        DateTime today = new DateTime(2026, 12, 21);

        // 실행: 2026-12-21에 받을 수 있는지와 2번 칸 상태를 묻고 받는다
        bool canClaim = attendance.CanClaim(today);
        AttendanceSlotState secondSlot = attendance.GetSlotState(1, today);
        bool claimed = attendance.TryClaim(today, out Currency reward);

        // 확인: 받을 수 있고 2번 칸이 Ready이며, 받은 보상은 젬 20이다
        Assert.IsTrue(canClaim);
        Assert.AreEqual(AttendanceSlotState.Ready, secondSlot);
        Assert.IsTrue(claimed);
        Assert.AreEqual(new Currency(CurrencyType.Gem, 20), reward);
    }

    [Test]
    public void 며칠_뒤에도_다음_칸_하나만_받는다()
    {
        // 준비: 2026-12-20에 2일차를 받았다
        Attendance attendance = new Attendance(CreateStartTable(), 2, new DateTime(2026, 12, 20));

        // 실행: 2026-12-25에 받는다
        bool claimed = attendance.TryClaim(new DateTime(2026, 12, 25), out Currency reward);

        // 확인: 3일차 골드 100,000을 받고, 받은 칸은 3이다
        Assert.IsTrue(claimed);
        Assert.AreEqual(new Currency(CurrencyType.Gold, 100000), reward);
        Assert.AreEqual(3, attendance.ClaimedCount);
    }

    [Test]
    public void 마지막_7일차를_받은_날에는_7칸_모두_Claimed이고_받을_수_없다()
    {
        // 준비: 2026-12-20에 7일차를 받았다(받은 칸 7)
        Attendance attendance = new Attendance(CreateStartTable(), 7, new DateTime(2026, 12, 20));
        DateTime today = new DateTime(2026, 12, 20);

        // 실행: 같은 날 칸 상태와 받을 수 있는지 묻는다
        AttendanceSlotState[] states = new AttendanceSlotState[Attendance.SlotCount];
        for (int i = 0; i < states.Length; i++)
        {
            states[i] = attendance.GetSlotState(i, today);
        }

        bool canClaim = attendance.CanClaim(today);

        // 확인: 7칸 모두 Claimed이고 받을 수 없다
        CollectionAssert.AreEqual(
            new[]
            {
                AttendanceSlotState.Claimed,
                AttendanceSlotState.Claimed,
                AttendanceSlotState.Claimed,
                AttendanceSlotState.Claimed,
                AttendanceSlotState.Claimed,
                AttendanceSlotState.Claimed,
                AttendanceSlotState.Claimed,
            },
            states);
        Assert.IsFalse(canClaim);
    }

    [Test]
    public void 마지막_7일차_다음_날에는_판이_비고_받으면_1일차_젬_10이다()
    {
        // 준비: 2026-12-20에 7일차를 받았다
        Attendance attendance = new Attendance(CreateStartTable(), 7, new DateTime(2026, 12, 20));
        DateTime today = new DateTime(2026, 12, 21);

        // 실행: 2026-12-21에 칸 상태를 묻고 받는다
        AttendanceSlotState[] states = new AttendanceSlotState[Attendance.SlotCount];
        for (int i = 0; i < states.Length; i++)
        {
            states[i] = attendance.GetSlotState(i, today);
        }

        bool claimed = attendance.TryClaim(today, out Currency reward);

        // 확인: 7칸이 비고 1번 칸이 Ready이며, 받으면 받은 칸 1, 보상 젬 10이다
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
        Assert.IsTrue(claimed);
        Assert.AreEqual(1, attendance.ClaimedCount);
        Assert.AreEqual(new Currency(CurrencyType.Gem, 10), reward);
    }

    [Test]
    public void 시계가_마지막_수령일보다_앞이면_받을_수_없고_Ready인_칸이_없다()
    {
        // 준비: 마지막 수령일 2026-12-20
        Attendance attendance = new Attendance(CreateStartTable(), 1, new DateTime(2026, 12, 20));
        DateTime today = new DateTime(2026, 12, 19);

        // 실행: 2026-12-19에 받을 수 있는지와 칸 상태를 묻는다
        bool canClaim = attendance.CanClaim(today);
        AttendanceSlotState[] states = new AttendanceSlotState[Attendance.SlotCount];
        for (int i = 0; i < states.Length; i++)
        {
            states[i] = attendance.GetSlotState(i, today);
        }

        // 확인: 받을 수 없고 Ready인 칸이 없다
        Assert.IsFalse(canClaim);
        CollectionAssert.DoesNotContain(states, AttendanceSlotState.Ready);
    }

    [Test]
    public void 시계가_거꾸로_갔다가_수령일_다음_날이_되면_받을_수_있다()
    {
        // 준비: 마지막 수령일 2026-12-20, 시계가 2026-12-19로 갔었다
        Attendance attendance = new Attendance(CreateStartTable(), 1, new DateTime(2026, 12, 20));
        attendance.CanClaim(new DateTime(2026, 12, 19));

        // 실행: 2026-12-21에 묻는다
        bool canClaim = attendance.CanClaim(new DateTime(2026, 12, 21));

        // 확인: 받을 수 있다
        Assert.IsTrue(canClaim);
    }
}
