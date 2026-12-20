using System;
using System.Collections.Generic;
using System.Globalization;
using NUnit.Framework;

// 저장값으로 출석을 복원할 때 깨진 값을 처음 상태로 바꾸는지 확인하는 EditMode 테스트
public class AttendanceRestoreTests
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

    [TestCase(null, null)]
    [TestCase(-1, null)]
    [TestCase(8, "2026-12-20")]
    public void 값이_없거나_받은_칸이_0에서_7_밖이면_처음_상태다(int? claimedCount, string lastClaimDate)
    {
        // 준비: 저장값이 없음 / 받은 칸 -1 / 받은 칸 8
        DateTime? date = lastClaimDate == null ? null : DateTime.ParseExact(lastClaimDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);

        // 실행: 복원한다
        Attendance attendance = Attendance.Restore(CreateStartTable(), claimedCount, date);

        // 확인: 받은 칸 0, 수령일 없음이다
        Assert.AreEqual(0, attendance.ClaimedCount);
        Assert.IsNull(attendance.LastClaimDate);
    }

    [TestCase(3, null)]
    [TestCase(0, "2026-12-20")]
    public void 받은_칸_수와_수령일이_서로_맞지_않으면_처음_상태다(int? claimedCount, string lastClaimDate)
    {
        // 준비: 받은 칸 3 + 수령일 없음 / 받은 칸 0 + 수령일 2026-12-20
        DateTime? date = lastClaimDate == null ? null : DateTime.ParseExact(lastClaimDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);

        // 실행: 복원한다
        Attendance attendance = Attendance.Restore(CreateStartTable(), claimedCount, date);

        // 확인: 받은 칸 0, 수령일 없음이다
        Assert.AreEqual(0, attendance.ClaimedCount);
        Assert.IsNull(attendance.LastClaimDate);
    }

    [Test]
    public void 올바른_저장값은_수령일이_오늘보다_미래여도_그대로_유지된다()
    {
        // 준비: 받은 칸 3 + 수령일 2026-12-20
        DateTime lastClaimDate = new DateTime(2026, 12, 20);

        // 실행: 복원하고, 수령일보다 앞인 2026-12-19를 오늘로 받을 수 있는지 묻는다
        Attendance attendance = Attendance.Restore(CreateStartTable(), 3, lastClaimDate);
        bool canClaimBefore = attendance.CanClaim(new DateTime(2026, 12, 19));

        // 확인: 값이 그대로이고, 미래 수령일이어도 처음 상태로 바뀌지 않고 받을 수 없는 상태다
        Assert.AreEqual(3, attendance.ClaimedCount);
        Assert.AreEqual(new DateTime(2026, 12, 20), attendance.LastClaimDate);
        Assert.IsFalse(canClaimBefore);
    }
}
