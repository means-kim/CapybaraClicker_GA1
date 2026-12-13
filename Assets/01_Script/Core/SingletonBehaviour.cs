using UnityEngine;

// 상속한 MonoBehaviour를 씬에 하나만 남기는 싱글톤 기반 클래스
public abstract class SingletonBehaviour<T> : MonoBehaviour where T : SingletonBehaviour<T>
{
    private static T _instance;
    public static T Instance => _instance;

    protected virtual void Awake()
    {
        // 이미 다른 인스턴스가 있으면 자신을 제거한다
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        // 자신을 유일한 인스턴스로 등록한다
        _instance = (T)this;
    }

    protected virtual void OnDestroy()
    {
        // 등록된 인스턴스가 자신이면 참조를 비운다
        if (_instance == this)
        {
            _instance = null;
        }
    }
}
