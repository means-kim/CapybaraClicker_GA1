using UnityEngine;

// 공지 갱신 주기 같은 공지 설정을 담는 에셋
[CreateAssetMenu(fileName = "NoticeSettings", menuName = "CapybaraClicker/Notice Settings")]
public class NoticeSettingsSO : ScriptableObject
{
    [SerializeField] private float _refreshIntervalSeconds = 300f;

    // 공지를 다시 읽는 간격(초)
    public float RefreshIntervalSeconds => _refreshIntervalSeconds;
}
