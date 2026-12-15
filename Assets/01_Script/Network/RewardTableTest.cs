using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

[System.Serializable]
public class AttendanceReward
{
    public int day;
    public string type;
    public int amount;
}

[System.Serializable]
public class AttendanceRewardTableDTO
{
    public List<AttendanceReward> rewards;
}

public class RewardTableTest : MonoBehaviour
{
    private async void Start()
    {
        // using UnityWebRequest request = UnityWebRequest.Get("http://localhost:8000/tables/attendance_reward");
        // await request.SendWebRequest();
        //
        // string jsonText = request.downloadHandler.text;
        // Debug.Log(jsonText);

        
        // AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(jsonText);
        
        ServerRespons responses = await ServerApi.GetAsync("/tables/attendance_reward");

        if (responses.IsSuccess)
        {
            Debug.Log("성공!");
        }
        else
        {
            Debug.Log("실패");
            return;
        }
        
        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(responses.Body);

        foreach (AttendanceReward reward in table.rewards)
        {
            Debug.Log("-----------------------------------------");
            Debug.Log($"{reward.type}: {reward.amount}");
        }
    }
}
