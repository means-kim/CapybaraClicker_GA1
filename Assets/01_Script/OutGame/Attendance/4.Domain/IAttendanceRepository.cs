using System;

// 출석 기록(받은 칸 수, 마지막 수령일)을 저장하고 불러오는 저장소 약속. 값이 없거나 읽을 수 없으면 null을 돌려준다.
public interface IAttendanceRepository
{
    void Save(int claimedCount, DateTime? lastClaimDate);
    int? LoadClaimedCount();
    DateTime? LoadLastClaimDate();
}
