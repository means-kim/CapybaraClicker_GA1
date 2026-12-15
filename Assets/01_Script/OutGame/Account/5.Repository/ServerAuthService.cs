using Cysharp.Threading.Tasks;
using UnityEngine;

[System.Serializable]
public class ServerAccountRequest
{
    public string email;
    public string password;

    public ServerAccountRequest(string email, string password)
    {
        this.email = email;
        this.password = password;
    }
}

public class ServerAuthService : IAuthService
{
    public async UniTask<AuthResult> LogIn(Account account)
    {   
        // Todo. 내 서버를 이용한 로그인
        ServerAccountRequest request = new ServerAccountRequest(account.Email, account.Password);
        
        string data = JsonUtility.ToJson(request);

        ServerRespons response = await ServerApi.PostAsync("/auth/login", data);
        
        ServerRespons result = JsonUtility.FromJson<ServerRespons>(response.Body);

        if (!response.IsSuccess)
        {
            Debug.LogError($"로그인 실패. {response.StatusCode}");
            return new AuthResult(false, AuthFailReason.EmailAlreadyExists);
        }

        return new AuthResult(true, null);
    }

    public async UniTask<AuthResult> Register(Account account)
    {
        // Todo. 내 서버를 이용한 회원가입
        ServerAccountRequest request = new ServerAccountRequest(account.Email, account.Password);
        
        string data = JsonUtility.ToJson(request);
        
        ServerRespons response = await ServerApi.PostAsync("/auth/register", data);
        
        ServerRespons result = JsonUtility.FromJson<ServerRespons>(response.Body);

        if (!response.IsSuccess)
        {
            Debug.LogError($"이미 있는 회원 정보 입니다. {response.StatusCode}");
            return new AuthResult(false, AuthFailReason.EmailAlreadyExists);
        }
        
        return new AuthResult(true, null);
    }

    public void LogOut()
    {
        return;
    }
}
