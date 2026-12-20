using System.Collections.Generic;
using UnityEngine;

// 출석 보상 7줄(AttendanceRewardSpec)을 담는 테이블 에셋. 목록 순서가 곧 일차다.
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    [SerializeField] private List<AttendanceRewardSpec> _rewards = new List<AttendanceRewardSpec>();

    // 코드에서는 목록을 읽기만 한다
    public IReadOnlyList<AttendanceRewardSpec> Rewards => _rewards;
}
