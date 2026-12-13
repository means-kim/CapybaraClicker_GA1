using System;
using UnityEngine;

// 타격 위치에 랜덤한 오프셋을 더해 대미지 숫자(DamageFloater)를 띄우는 피드백
public class DamageFloaterFeedBack : MonoBehaviour, IFeedBack
{
    [Header("참조")]
    [SerializeField] private DamageFloater _floaterPrefab;
    [SerializeField] private Transform _floaterParent;

    [Header("랜덤 오프셋 (월드 단위)")]
    [SerializeField] private float _offsetRangeX = 0.4f;
    [SerializeField] private float _offsetRangeY = 0.2f;

    private PoolFactory<DamageFloater> _factory;
    private Action<DamageFloater> _onFinished;

    private void Awake()
    {
        // 필수 칸이 비어 있으면 바로 알린다
        if (_floaterPrefab == null)
        {
            Debug.LogError($"{nameof(DamageFloaterFeedBack)}: _floaterPrefab 칸이 비어 있다.", this);
            return;
        }

        // 숫자를 만들고 돌려받을 팩토리를 준비한다
        _factory = new PoolFactory<DamageFloater>(_floaterPrefab, _floaterParent);

        // 연출이 끝난 숫자를 돌려보낼 콜백을 한 번만 만들어 재사용한다
        _onFinished = floater => _factory.Release(floater);
    }

    public void Play(ClickInfo clickInfo)
    {
        // 프리팹이 없으면 Awake에서 에러를 남겼으니 여기서는 예외만 막는다
        if (_floaterPrefab == null)
        {
            return;
        }

        // 타격 위치에 랜덤 오프셋을 더한다
        Vector2 offset = new Vector2(
            Random.Range(-_offsetRangeX, _offsetRangeX),
            Random.Range(-_offsetRangeY, _offsetRangeY));
        ClickInfo shifted = new ClickInfo(clickInfo.Damage, clickInfo.HitPosition + offset, clickInfo.ClickType);

        // 숫자를 풀에서 꺼내 띄운다 (끝나면 팩토리로 돌려보낸다)
        Transform prefabTransform = _floaterPrefab.transform;
        Vector3 position = new Vector3(shifted.HitPosition.x, shifted.HitPosition.y, prefabTransform.position.z);
        DamageFloater floater = _factory.Create(position, prefabTransform.rotation);
        floater.Show(shifted, _onFinished);
    }
}
