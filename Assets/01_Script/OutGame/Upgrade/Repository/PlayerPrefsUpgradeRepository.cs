using UnityEngine;

// 업그레이드 레벨을 PlayerPrefs에 저장하고 불러오는 저장소
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    private const string KeyPrefix = "Upgrade_";

    public void Save(UpgradeType type, int level)
    {
        // 업그레이드 종류별 키에 레벨을 저장하고 디스크에 기록한다
        PlayerPrefs.SetInt(KeyPrefix + type, level);
        PlayerPrefs.Save();
    }

    public int Load(UpgradeType type)
    {
        // 저장된 값이 없으면 레벨 0으로 시작한다
        return PlayerPrefs.GetInt(KeyPrefix + type, 0);
    }
}
