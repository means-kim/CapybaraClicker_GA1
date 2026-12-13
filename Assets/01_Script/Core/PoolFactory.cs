using Lean.Pool;
using UnityEngine;

// 프리팹 하나의 인스턴스를 LeanPool로 만들고 돌려받는 팩토리
public class PoolFactory<T> where T : Component
{
    private readonly T _prefab;
    private readonly Transform _parent;

    public PoolFactory(T prefab, Transform parent)
    {
        _prefab = prefab;
        _parent = parent;
    }

    public T Create(Vector3 position, Quaternion rotation)
    {
        // 풀에서 인스턴스를 꺼낸다 (풀이 비어 있으면 LeanPool이 새로 만든다)
        return LeanPool.Spawn(_prefab, position, rotation, _parent);
    }

    public void Release(T instance, float delay = 0f)
    {
        // 인스턴스를 풀로 돌려보낸다 (delay 뒤에 반환된다)
        LeanPool.Despawn(instance, delay);
    }
}
