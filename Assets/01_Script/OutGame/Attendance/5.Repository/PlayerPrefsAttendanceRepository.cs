using System;
using System.Globalization;
using UnityEngine;

// 출석 기록을 계정(이메일)마다 PlayerPrefs에 저장하고 불러오는 저장소
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    private const string ClaimedCountKeySuffix = "_Attendance_ClaimedCount";
    private const string LastClaimDateKeySuffix = "_Attendance_LastClaimDate";
    private const string DateFormat = "yyyy-MM-dd";

    private readonly string _claimedCountKey;
    private readonly string _lastClaimDateKey;

    public PlayerPrefsAttendanceRepository(string email)
    {
        // 이메일을 앞에 붙여 계정마다 다른 키를 쓴다
        _claimedCountKey = email + ClaimedCountKeySuffix;
        _lastClaimDateKey = email + LastClaimDateKeySuffix;
    }

    public void Save(int claimedCount, DateTime? lastClaimDate)
    {
        // 받은 칸 수는 정수로, 수령일은 yyyy-MM-dd 문자열로 쓴다. 받은 적이 없으면 빈 문자열이다
        PlayerPrefs.SetInt(_claimedCountKey, claimedCount);
        PlayerPrefs.SetString(_lastClaimDateKey, lastClaimDate.HasValue ? lastClaimDate.Value.ToString(DateFormat, CultureInfo.InvariantCulture) : string.Empty);

        // 두 값을 쓴 뒤 디스크에 한 번 기록한다
        PlayerPrefs.Save();
    }

    public int? LoadClaimedCount()
    {
        // 저장된 값이 없으면 null을 돌려준다
        if (!PlayerPrefs.HasKey(_claimedCountKey))
        {
            return null;
        }

        // 문자열로 들어 있으면 기본값을 달리해 읽어도 같은 값이 나온다. 그때는 정수로 바꿔 보고, 못 바꾸면 null을 돌려준다
        string text = PlayerPrefs.GetString(_claimedCountKey, "a");
        if (text == PlayerPrefs.GetString(_claimedCountKey, "b"))
        {
            return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed) ? parsed : null;
        }

        // 정수로 들어 있으면 그대로 돌려준다
        return PlayerPrefs.GetInt(_claimedCountKey);
    }

    public DateTime? LoadLastClaimDate()
    {
        // 저장된 문자열을 읽는다. 없으면 빈 문자열이다
        string value = PlayerPrefs.GetString(_lastClaimDateKey, string.Empty);

        // yyyy-MM-dd 날짜로 되돌리고, 읽을 수 없으면 null을 돌려준다
        if (DateTime.TryParseExact(value, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
        {
            return date;
        }

        return null;
    }
}
