using Cysharp.Threading.Tasks;
using UnityEngine;

public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private PlayerDataRepository _repository;

    // 서버에서 불러온 업그레이드 기획 값 저장소
    private ServerUpgradeSpecRepository _upgradeSpecRepository;

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;
    public IUpgradeSpecRepository UpgradeSpecRepository => _upgradeSpecRepository;

    protected override void Awake()
    {
        base.Awake();
        
        DontDestroyOnLoad(gameObject);
    }

    public async UniTask LoadAsync()
    {
        string token = AccountManager.Instance.AccessToken;
        _repository = new PlayerDataRepository(token);
        await _repository.LoadAsync();

        // 업그레이드 기획 값을 서버에서 불러온다
        ServerUpgradeSpecRepository upgradeSpecRepository = new ServerUpgradeSpecRepository();
        await upgradeSpecRepository.LoadAsync();
        _upgradeSpecRepository = upgradeSpecRepository;
    }
}
