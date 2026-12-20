using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 출석 엔티티와 오늘 날짜를 들고, 출석 받기와 저장, 변경 알림을 맡는 싱글톤 매니저
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    private const string LoginSceneName = "LoginScene";

    // 출석 보상 7줄 테이블
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    private Attendance _attendance;

    // 출석 기록을 저장하고 불러오는 저장소
    private IAttendanceRepository _repository;

    // 오늘 날짜(날짜만). 시계는 이 매니저만 읽는다
    private DateTime _today;

    // 출석 기록이 바뀌면 알린다. 받는 쪽은 매니저에서 값을 다시 읽는다
    public event Action OnAttendanceChanged;

    protected override void Awake()
    {
        base.Awake();

        // 중복 인스턴스로 제거될 때는 만들지 않는다
        if (Instance != this)
        {
            return;
        }

        // 테이블이 연결되지 않았으면 시작할 수 없다
        if (_rewardTable == null)
        {
            throw new InvalidOperationException("출석 보상 테이블이 연결되지 않았습니다.");
        }

        // 테이블을 검사하며 처음 상태의 출석 엔티티를 만든다. 잘못된 테이블이면 예외가 난다
        _attendance = new Attendance(_rewardTable.Rewards);

        // 오늘 날짜를 읽어 둔다
        _today = DateTime.Now.Date;

        // 로그인하지 않았으면 LoginScene으로 돌아간다
        if (AccountManager.Instance == null || !AccountManager.Instance.IsSignedIn)
        {
            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        // 로그인한 이메일의 PlayerPrefs 저장소를 만든다
        _repository = new PlayerPrefsAttendanceRepository(AccountManager.Instance.Email);

        // 저장된 출석 기록을 불러와 출석 엔티티를 복원한다. 값이 없거나 깨졌으면 처음 상태다
        _attendance = Attendance.Restore(_rewardTable.Rewards, _repository.LoadClaimedCount(), _repository.LoadLastClaimDate());
    }

    private void Update()
    {
        // 들고 있는 날짜와 지금 날짜가 같으면 할 일이 없다
        DateTime now = DateTime.Now.Date;
        if (now == _today)
        {
            return;
        }

        // 자정이 지났거나 시계가 바뀌었으면(앞이든 뒤든) 날짜를 바꾸고 알린다
        _today = now;
        OnAttendanceChanged?.Invoke();
    }

    // 출석을 읽기 전용으로 넘긴다. 기록은 TryClaim으로만 바꾼다
    public IReadOnlyAttendance Get() => _attendance;

    // 오늘 받을 수 있는지 돌려준다
    public bool CanClaim() => _attendance.CanClaim(_today);

    // index번 칸(0부터)의 오늘 기준 상태를 돌려준다
    public AttendanceSlotState GetSlotState(int index) => _attendance.GetSlotState(index, _today);

    // index번 칸(0부터, 0이 1일차)의 보상을 돌려준다
    public Currency GetReward(int index) => _attendance.GetReward(index);

    public bool TryClaim(out Currency reward)
    {
        // 오늘 받을 수 없으면 바꾸지 않는다
        if (!_attendance.TryClaim(_today, out reward))
        {
            return false;
        }

        // 바뀐 출석 기록을 저장한다
        _repository.Save(_attendance.ClaimedCount, _attendance.LastClaimDate);

        // 출석 기록이 바뀌었음을 알린다
        OnAttendanceChanged?.Invoke();
        return true;
    }
}
