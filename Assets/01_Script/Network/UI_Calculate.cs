using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.Collections;

public class UI_Calculate : MonoBehaviour
{
    public enum OperationType
    {
        add,
        sub,
        mul,
        div,
    }
    
    [SerializeField] private string _url = "http://127.0.0.1:8000/calculate";
    
    [SerializeField] private TMP_InputField _number1InputField;
    [SerializeField] private TMP_InputField _number2InputField;
    [SerializeField] private Button _addButton;
    [SerializeField] private Button _subtractButton;
    [SerializeField] private Button _multiplyButton;
    [SerializeField] private Button _divideButton;
    [SerializeField] private TMP_Text _resultText;

    private void Start()
    {
        _addButton.onClick.AddListener(() => OnOperation(OperationType.add));
        _subtractButton.onClick.AddListener(() => OnOperation(OperationType.sub));
        _multiplyButton.onClick.AddListener(() => OnOperation(OperationType.mul));
        _divideButton.onClick.AddListener(() => OnOperation(OperationType.div));
    }

    private void OnOperation(OperationType type)
    {
        int number1 = int.Parse(_number1InputField.text);
        int number2 = int.Parse(_number2InputField.text);
        
        StartCoroutine(GetCalculate(number1, number2, type));
    }
    
    private IEnumerator GetCalculate(int number1, int number2, OperationType type)
    {
        // HTTP(하이퍼 문자열 전송 약속) 웹 서버는
        // 요청(Request)를 보내면
        // 응답(Response)를 주는 약속을 가지고 있다.
        
        string finalUrl = $"{_url}/{type.ToString().ToLower()}?number1={number1}&number2={number2}";
        
        // 1. 주소로 보낼 요청 객체를 만든다.
        UnityWebRequest request = UnityWebRequest.Get(finalUrl);
        
        // 2. 요청을 보낸다. 응답을 비동기로 기다린다. (함수를 실행한다.)
        yield return request.SendWebRequest();
        
        // 3. 요청이 실패한다면 이유를 확인한다.
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"텍스트를 받지 못했습니다: {request.result}, {request.error}");
            yield break;
        }
        
        // 응답에 데이터를 확인한다.
        Debug.Log(request.downloadHandler.text);
        _resultText.text = request.downloadHandler.text;
    }
}
