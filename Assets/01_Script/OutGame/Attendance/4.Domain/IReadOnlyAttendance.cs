using System;

// 출석을 읽기만 하는 약속. UI와 UseCase는 기록을 직접 바꾸지 못하고 AttendanceManager.TryClaim으로만 받는다.
public interface IReadOnlyAttendance
{
    int ClaimedCount { get; }
    DateTime? LastClaimDate { get; }
    bool CanClaim(DateTime today);
    AttendanceSlotState GetSlotState(int index, DateTime today);
    Currency GetReward(int index);
}
