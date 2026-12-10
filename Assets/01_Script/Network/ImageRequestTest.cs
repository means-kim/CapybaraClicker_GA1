using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ImageRequestTest : MonoBehaviour
{
    // 0. ur: 특정 데이터가 있는 "주소"
    [SerializeField] private string _url = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQu6zm7VgD-rPRe1tebVK_5DyglTWChW2pTRxHUnXtrag&s=10";
    [SerializeField] private RawImage _rawImage;
    
    private void Start()
    {
        StartCoroutine(GetTexture());
    }

    private IEnumerator GetTexture()
    {
        // HTTP(하이퍼 문자열 전송 약속) 웹 서버는
        // 요청(Request)를 보내면
        // 응답(Response)를 주는 약속을 가지고 있다.
        
        // 1. 주소로 보낼 요청 객체를 만든다.
        UnityWebRequest request = UnityWebRequestTexture.GetTexture(_url);
        
        // 2. 요청을 보낸다. 응답을 비동기로 기다린다. (함수를 실행한다.)
        yield return request.SendWebRequest();
        
        // 3. 요청이 실패한다면 이유를 확인한다.
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"이미지를 받지 못했습니다: {request.result}, {request.error}");
            yield break;
        }
        
        // 응답에 데이터를 확인한다.
        Debug.Log(request.downloadHandler.text);
        _rawImage.texture = DownloadHandlerTexture.GetContent(request);
        _rawImage.SetNativeSize();
    }
}
