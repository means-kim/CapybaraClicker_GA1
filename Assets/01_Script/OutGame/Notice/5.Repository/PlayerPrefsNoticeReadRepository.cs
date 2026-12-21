using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// 읽은 공지 id를 계정(이메일)마다 PlayerPrefs에 쉼표로 이어 저장하고 불러오는 저장소
public class PlayerPrefsNoticeReadRepository : INoticeReadRepository
{
    private const string ReadIdsKeySuffix = "_Notice_ReadIds";

    private readonly string _readIdsKey;

    public PlayerPrefsNoticeReadRepository(string email)
    {
        // 이메일을 앞에 붙여 계정마다 다른 키를 쓴다
        _readIdsKey = email + ReadIdsKeySuffix;
    }

    public IReadOnlyList<long> LoadReadIds()
    {
        // 키가 없거나 빈 문자열이면 빈 목록이다
        string text = PlayerPrefs.GetString(_readIdsKey, string.Empty);
        List<long> ids = new List<long>();
        if (string.IsNullOrEmpty(text))
        {
            return ids;
        }

        // 쉼표로 나눠 long으로 바꾸고, 한 조각이라도 못 바꾸면 깨진 값이므로 null을 돌려준다
        foreach (string part in text.Split(','))
        {
            if (!long.TryParse(part, NumberStyles.Integer, CultureInfo.InvariantCulture, out long id))
            {
                return null;
            }

            ids.Add(id);
        }

        return ids;
    }

    public void SaveReadIds(IEnumerable<long> readIds)
    {
        // id를 쉼표로 이어 문자열로 쓴다
        List<string> parts = new List<string>();
        foreach (long id in readIds)
        {
            parts.Add(id.ToString(CultureInfo.InvariantCulture));
        }

        PlayerPrefs.SetString(_readIdsKey, string.Join(",", parts));

        // 디스크에 한 번 기록한다
        PlayerPrefs.Save();
    }
}
