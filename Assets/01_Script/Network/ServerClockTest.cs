using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class ServerClockTest : MonoBehaviour
{
    private async void Start()
    {
        DateTime now = DateTime.Now;
        
        Debug.Log($"기기: {now}");

        // ServerRespons res = await ServerApi.GetAsync("/time");
        // Debug.Log($"서버 : {res.Body}");
        
        await ServerClock.SyncAsync(); // 매번 서버와 동기화 해야한다.
        DateTime serverNow = ServerClock.Now;
        Debug.Log($"서버: {serverNow}");
        
        await UniTask.Delay(2154);  // 약 2초가량 쉰다.
        DateTime serverNow2 = ServerClock.Now;
        Debug.Log($"서버: {serverNow2}");
    }
}
