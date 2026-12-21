using Cysharp.Threading.Tasks;
using Supabase;
using Supabase.Postgrest.Models;
using System.Collections.Generic;
using UnityEngine;

public static class SupabaseApi
{
    // 수파베이스 프로젝트의 주소와 공개 키
    private const string SUPABASE_URL = "https://tglridauijjiwsqomupn.supabase.co";
    private const string SUPABASE_PUBLISHABLE_KEY = "sb_publishable_unwrJsfB8KzGxdnLlpmuyw_n2vOzy7U";

    public static async UniTask<List<T>> GetAllAsync<T>() where T : BaseModel, new()
    {
        // 1. 수파베이스 연결
        var supabase = new Client(SUPABASE_URL, SUPABASE_PUBLISHABLE_KEY);
        
        // 2. 데이터 베이스로부터 T 데이터 행들 읽어오기
        var datas = await supabase.From<T>().Get();

        return datas.Models;
    }
}
