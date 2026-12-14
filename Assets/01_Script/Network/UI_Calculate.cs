using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.Collections;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

// Calculate/Add가 반환해주는 JSON <-> Class 직렬화 객체
[System.Serializable]
public class CalculateResult
{
    public float result;
}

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

    private async void OnOperation(OperationType type)
    {
        int number1 = int.Parse(_number1InputField.text);
        int number2 = int.Parse(_number2InputField.text);
        
        // StartCoroutine(GetCalculate(number1, number2, type));
        // 1. 결과값을 네트워크로 받아오고
        // 호출과 결과값을 기다릴 수 있고 UI와 분리할 수도 있다.
        string result = await GetCalculateAsync(number1, number2, type);

        // 2. 그 결과값을 UI에 적용하고싶다.
        // result = "{result: 68}"
        
        /*
         이 방식은 빠르게 테스트 할 때만 좋지만 결국 오타를 내고 가독성이 낮아진다.
         *  JObject json = JObject.Parse(result);

            _resultText.text = json["result"].ToString();
         */
        
        CalculateResult calculateResult = JsonUtility.FromJson<CalculateResult>(result);
        
        _resultText.text = calculateResult.result.ToString();
        
    }
    
    private async Task<string> GetCalculateAsync(int number1, int number2, OperationType type)
    {
        // HTTP(하이퍼 문자열 전송 약속) 웹 서버는
        // 요청(Request)를 보내면
        // 응답(Response)를 주는 약속을 가지고 있다.
        
        string finalUrl = $"{_url}/{type.ToString().ToLower()}?number1={number1}&number2={number2}";
        
        // 1. 주소로 보낼 요청 객체를 만든다.
        UnityWebRequest request = UnityWebRequest.Get(finalUrl);
        
        // 2. 요청을 보낸다. 응답을 비동기로 기다린다. (함수를 실행한다.)
        await request.SendWebRequest();
        
        // 3. 요청이 실패한다면 이유를 확인한다.
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"텍스트를 받지 못했습니다: {request.result}, {request.error}");
            return null;
        }

        return request.downloadHandler.text;

        // _resultText.text = request.downloadHandler.text;
    }
}
