using System;
using System.Collections.Generic;
using NUnit.Framework;

// 출석 보상 테이블 검사와 칸 보상 조회를 확인하는 EditMode 테스트
public class AttendanceRewardTests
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
    public void 스펙의_7줄_테이블은_검사를_통과한다()
    {
        // 준비: 스펙 2장의 7줄 테이블
        List<AttendanceRewardSpec> table = CreateStartTable();

        // 실행·확인: 검사하면 예외가 나지 않는다
        Assert.DoesNotThrow(() => new Attendance(table));
    }

    [TestCase(6)]
    [TestCase(8)]
    public void 줄_수가_7이_아니면_줄_수를_적은_예외가_난다(int count)
    {
        // 준비: 시작 값 테이블을 count줄로 줄이거나 늘린다
        List<AttendanceRewardSpec> table = CreateStartTable();
        while (table.Count > count)
        {
            table.RemoveAt(table.Count - 1);
        }

        while (table.Count < count)
        {
            table.Add(new AttendanceRewardSpec(CurrencyType.Gem, 10));
        }

        // 실행: 검사한다
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new Attendance(table));

        // 확인: 메시지에 지금 줄 수가 적혀 있다
        StringAssert.Contains($"{count}줄", exception.Message);
    }

    [TestCase(0)]
    [TestCase(-10)]
    public void 양이_0_이하인_줄이_있으면_예외가_난다(double amount)
    {
        // 준비: 2일차 양을 0 이하로 바꾼 테이블
        List<AttendanceRewardSpec> table = CreateStartTable();
        table[1] = new AttendanceRewardSpec(CurrencyType.Gem, amount);

        // 실행·확인: 검사하면 예외가 난다
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(table));
    }

    [Test]
    public void 시작_값_테이블의_3일차_보상은_골드_100000이다()
    {
        // 준비: 시작 값 테이블
        Attendance attendance = new Attendance(CreateStartTable());

        // 실행: 3일차(2번 칸) 보상을 묻는다
        Currency reward = attendance.GetReward(2);

        // 확인: 골드 100,000이다
        Assert.AreEqual(new Currency(CurrencyType.Gold, 100000), reward);
    }

    [Test]
    public void 시작_값_테이블의_7일차_보상은_젬_1000이다()
    {
        // 준비: 시작 값 테이블
        Attendance attendance = new Attendance(CreateStartTable());

        // 실행: 7일차(6번 칸) 보상을 묻는다
        Currency reward = attendance.GetReward(6);

        // 확인: 젬 1,000이다
        Assert.AreEqual(new Currency(CurrencyType.Gem, 1000), reward);
    }
}
