// 출석 받기 시나리오: 출석 기록을 먼저 저장한 뒤 오늘 칸의 보상을 재화에 더한다
public class ClaimAttendanceUseCase
{
    // 오늘 출석을 받을 수 있는지 돌려준다
    public bool CanExecute()
    {
        // 출석 규칙이 받을 수 있다고 하는지 묻는다
        return AttendanceManager.Instance.CanClaim();
    }

    public bool Execute()
    {
        // 누르는 순간 다시 확인한다
        if (!CanExecute())
        {
            return false;
        }

        // 출석 기록을 바꾸고 저장한다. 실패하면 보상을 주지 않는다
        if (!AttendanceManager.Instance.TryClaim(out Currency reward))
        {
            return false;
        }

        // 저장이 끝난 뒤 받은 보상을 재화에 더한다
        CurrencyManager.Instance.Add(reward);
        return true;
    }
}
