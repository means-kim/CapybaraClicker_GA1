using System.Globalization;
using UnityEngine;

// 재화 잔액을 PlayerPrefs에 저장하고 불러오는 저장소
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    private const string KeyPrefix = "Currency_";

    public void Save(CurrencyType type, double balance)
    {
        // PlayerPrefs는 double을 지원하지 않으니 정밀도를 잃지 않게 문자열로 바꾼다
        string value = balance.ToString("R", CultureInfo.InvariantCulture);

        // 재화 종류별 키에 저장하고 디스크에 기록한다
        PlayerPrefs.SetString(KeyPrefix + type, value);
        PlayerPrefs.Save();
    }

    public double Load(CurrencyType type)
    {
        // 저장된 값이 없으면 0으로 시작한다
        string value = PlayerPrefs.GetString(KeyPrefix + type, string.Empty);

        // 문자열을 double로 되돌리고, 읽을 수 없으면 0을 돌려준다
        if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out double balance))
        {
            return balance;
        }

        return 0;
    }
}
