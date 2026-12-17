using Cysharp.Threading.Tasks;
using UnityEngine;

public class ServerAuthService : IAuthService
{
    public async UniTask<AuthResult> LogIn(Account account)
    {   
        // 내 서버를 이용한 로그인
        AccountRequest request = new AccountRequest(account.Email, account.Password);
        
        string data = JsonUtility.ToJson(request);

        ServerRespons response = await ServerApi.PostAsync("/auth/login", data);

        if (response.StatusCode == 401)
        {
            Debug.LogError($"로그인 실패. {response.StatusCode}");
            return new AuthResult(false, AuthFailReason.AccountNotFound);
        }
        else if (!response.IsSuccess)
        {
            return new AuthResult(false, null);
        }
        
        LoginResponse loginResponse = JsonUtility.FromJson<LoginResponse>(response.Body);

        return new AuthResult(true, null, loginResponse.email, loginResponse.access_token);
    }

    public async UniTask<AuthResult> Register(Account account)
    {
        // 내 서버를 이용한 회원가입
        AccountRequest request = new AccountRequest(account.Email, account.Password);
        
        string data = JsonUtility.ToJson(request);
        
        ServerRespons response = await ServerApi.PostAsync("/auth/register", data);

        if (response.StatusCode == 400)
        {
            Debug.LogError($"이미 있는 회원 정보 입니다. {response.StatusCode}");
            return new AuthResult(false, AuthFailReason.EmailAlreadyExists);
        }
        else if (!response.IsSuccess)
        {
            return new AuthResult(false, null);
        }
        
        LoginResponse loginResponse = JsonUtility.FromJson<LoginResponse>(response.Body);
        
        
        return new AuthResult(true, null, loginResponse.email, loginResponse.access_token);

    }

    public void LogOut()
    {
        return;
    }
}
