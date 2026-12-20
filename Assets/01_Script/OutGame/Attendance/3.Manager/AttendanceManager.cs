using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 출석 보상 테이블을 검사해 출석 엔티티를 만들고, 칸 보상 조회를 맡는 싱글톤 매니저
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    private const string LoginSceneName = "LoginScene";

    // 출석 보상 7줄 테이블
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    private Attendance _attendance;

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

        // 테이블을 검사하며 출석 엔티티를 만든다. 잘못된 테이블이면 예외가 난다
        _attendance = new Attendance(_rewardTable.Rewards);

        // 로그인하지 않았으면 LoginScene으로 돌아간다
        if (AccountManager.Instance == null || !AccountManager.Instance.IsSignedIn)
        {
            SceneManager.LoadScene(LoginSceneName);
        }
    }

    // index번 칸(0부터, 0이 1일차)의 보상을 돌려준다
    public Currency GetReward(int index) => _attendance.GetReward(index);
}
