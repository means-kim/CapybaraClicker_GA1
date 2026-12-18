using System;
using System.Collections.Generic;
using UnityEngine;

// 업그레이드 테이블로 종류별 Upgrade를 만들고 레벨업을 관리하는 싱글톤 매니저
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    private readonly Dictionary<UpgradeType, Upgrade> _upgrades = new Dictionary<UpgradeType, Upgrade>();

    // 업그레이드 레벨을 저장하고 불러오는 저장소
    private IUpgradeRepository _repository;

    // 업그레이드 기획 값(UpgradeSpec) 목록을 불러오는 저장소
    private IUpgradeSpecRepository _specRepository;

    // 업그레이드 레벨이 오르면 오른 업그레이드를 읽기 전용으로 넘겨 알린다
    public event Action<IReadOnlyUpgrade> OnUpgradeChanged;

    // 클릭 파워: (1 + 귤 간식) × (1 + 온천 힐링 / 100) × (1 + 황금 카피바라 / 100). 읽을 때마다 계산한다
    public double ClickPower =>
        (1 + _upgrades[UpgradeType.ClickFlat].Effect)
        * (1 + _upgrades[UpgradeType.ClickPercent].Effect / 100)
        * (1 + _upgrades[UpgradeType.AllPercent].Effect / 100);

    // 자동 파워: (1 + 오리 친구) × (1 + 카피바라 모자 / 100) × (1 + 황금 카피바라 / 100). 읽을 때마다 계산한다
    public double AutoPower =>
        (1 + _upgrades[UpgradeType.AutoFlat].Effect)
        * (1 + _upgrades[UpgradeType.AutoPercent].Effect / 100)
        * (1 + _upgrades[UpgradeType.AllPercent].Effect / 100);

    protected override void Awake()
    {
        base.Awake();

        // 중복 인스턴스로 제거될 때는 만들지 않는다
        if (Instance != this)
        {
            return;
        }

        // PlayerPrefs 저장소를 만든다
        // _repository = new PlayerPrefsUpgradeRepository();
        
        // 통합 저장소를 쓴다.
        _repository = PlayerDataManager.Instance.UpgradeRepository;

        // 로그인 뒤 서버에서 불러 둔 기획 값 저장소를 쓴다. 없으면 만들 수 없다
        _specRepository = PlayerDataManager.Instance.UpgradeSpecRepository;
        if (_specRepository == null)
        {
            throw new InvalidOperationException("업그레이드 기획 값을 아직 불러오지 않았습니다.");
        }

        // 테이블 줄마다 저장된 레벨의 Upgrade를 만들고 겹친 종류를 모은다
        List<UpgradeType> duplicated = new List<UpgradeType>();
        foreach (UpgradeSpec spec in _specRepository.LoadAll())
        {
            // 저장된 레벨이 범위를 벗어났으면 0부터 최대 레벨 안으로 맞춘다
            int savedLevel = Math.Clamp(_repository.Load(spec.Type), 0, Math.Max(0, spec.MaxLevel));
            Upgrade upgrade = new Upgrade(spec, savedLevel);
            if (!_upgrades.TryAdd(upgrade.Type, upgrade))
            {
                duplicated.Add(upgrade.Type);
            }
        }

        // 빠진 종류를 모은다
        List<UpgradeType> missing = new List<UpgradeType>();
        foreach (UpgradeType type in Enum.GetValues(typeof(UpgradeType)))
        {
            if (!_upgrades.ContainsKey(type))
            {
                missing.Add(type);
            }
        }

        // 다섯 종류가 한 번씩이 아니면 무엇이 빠졌거나 겹쳤는지 적어 예외를 던진다
        if (missing.Count > 0 || duplicated.Count > 0)
        {
            throw new InvalidOperationException(
                $"업그레이드 테이블에는 모든 종류가 한 번씩 있어야 합니다. 빠진 종류: [{string.Join(", ", missing)}], 겹친 종류: [{string.Join(", ", duplicated)}]");
        }
    }

    // 업그레이드를 읽기 전용으로 넘긴다. 레벨은 TryLevelUp으로만 올린다
    public IReadOnlyUpgrade Get(UpgradeType type) => _upgrades[type];

    public bool TryLevelUp(UpgradeType type)
    {
        // 최대 레벨이면 올리지 않는다
        if (!_upgrades[type].TryLevelUp())
        {
            return false;
        }

        // 오른 레벨을 저장한다
        _repository.Save(type, _upgrades[type].Level);

        // 레벨이 올랐음을 알린다
        OnUpgradeChanged?.Invoke(_upgrades[type]);
        return true;
    }
}
