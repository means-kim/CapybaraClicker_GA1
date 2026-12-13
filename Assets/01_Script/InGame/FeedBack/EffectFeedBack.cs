using UnityEngine;

// 타격 위치에 지정한 파티클 이펙트 프리팹을 만들어 재생하고 일정 시간 뒤 지우는 피드백
public class EffectFeedBack : MonoBehaviour, IFeedBack
{
    [Header("참조")]
    [SerializeField] private ParticleSystem _effectPrefab;
    [SerializeField] private Transform _effectParent;

    [Header("이펙트")]
    [SerializeField] private float _lifetime = 2f;
    [SerializeField] private bool _manualOnly;

    private void Awake()
    {
        // 필수 칸이 비어 있으면 바로 알린다
        if (_effectPrefab == null)
        {
            Debug.LogError($"{nameof(EffectFeedBack)}: _effectPrefab 칸이 비어 있다.", this);
        }
    }

    public void Play(ClickInfo clickInfo)
    {
        // 프리팹이 없으면 Awake에서 에러를 남겼으니 여기서는 예외만 막는다
        if (_effectPrefab == null)
        {
            return;
        }

        // 수동 클릭에만 쓰도록 정했다면 오리 공격은 건너뛴다
        if (_manualOnly && clickInfo.ClickType != ClickType.Manual)
        {
            return;
        }

        // 타격 위치에 이펙트를 만들고 재생한다 (z는 프리팹 값을 유지)
        Vector3 position = new Vector3(clickInfo.HitPosition.x, clickInfo.HitPosition.y, _effectPrefab.transform.position.z);
        ParticleSystem effect = Instantiate(_effectPrefab, position, _effectPrefab.transform.rotation, _effectParent);
        effect.Play();

        // 재생이 끝날 즈음 이펙트를 지운다
        Destroy(effect.gameObject, _lifetime);
    }
}
