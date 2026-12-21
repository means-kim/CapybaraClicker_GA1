using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

// 공지판을 들고 Supabase에서 공지를 읽고, 변경 알림을 맡는 싱글톤 매니저
public class NoticeManager : SingletonBehaviour<NoticeManager>
{
    private const string LoginSceneName = "LoginScene";

    // 갱신 주기를 담은 설정
    [SerializeField] private NoticeSettingsSO _settings;

    private NoticeBoard _board;

    // 공지 목록을 읽어 오는 저장소
    private INoticeRepository _repository;

    // 읽은 공지 id를 저장하는 저장소
    private INoticeReadRepository _readRepository;

    // 다음 읽기를 시작할 실제 시각(Time.realtimeSinceStartup 기준)
    private float _nextLoadTime;

    // 지금 읽는 중인지
    private bool _isLoading;

    // 공지판이 바뀌면 알린다. 받는 쪽은 매니저에서 값을 다시 읽는다
    public event Action OnNoticeChanged;

    protected override void Awake()
    {
        base.Awake();

        // 중복 인스턴스로 제거될 때는 만들지 않는다
        if (Instance != this)
        {
            return;
        }

        // 설정이 없거나 주기가 잘못되었으면 예외로 알린다
        if (_settings == null)
        {
            throw new InvalidOperationException("NoticeManager: NoticeSettingsSO가 연결되지 않았습니다.");
        }

        if (_settings.RefreshIntervalSeconds <= 0f)
        {
            throw new InvalidOperationException(
                $"NoticeManager: 갱신 주기는 0보다 커야 합니다(현재 {_settings.RefreshIntervalSeconds}).");
        }

        // 첫 Update에서 바로 읽도록 0으로 둔다
        _nextLoadTime = 0f;

        // 빈 공지판을 만든다
        _board = new NoticeBoard();

        // 로그인하지 않았으면 LoginScene으로 돌아간다
        if (AccountManager.Instance == null || !AccountManager.Instance.IsSignedIn)
        {
            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        // Supabase 저장소를 만든다
        _repository = new SupabaseNoticeRepository();

        // 로그인한 이메일로 읽음 저장소를 만들고, 불러온 값(깨졌으면 null)으로 공지판을 만든다
        _readRepository = new PlayerPrefsNoticeReadRepository(AccountManager.Instance.Email);
        _board = new NoticeBoard(_readRepository.LoadReadIds());
    }

    private void Update()
    {
        // 저장소가 없거나 읽는 중이거나 아직 때가 아니면 할 일이 없다
        if (_repository == null || _isLoading || Time.realtimeSinceStartup < _nextLoadTime)
        {
            return;
        }

        // 읽기를 시작하는 순간부터 주기를 센다
        _isLoading = true;
        _nextLoadTime = Time.realtimeSinceStartup + _settings.RefreshIntervalSeconds;
        LoadAsync().Forget();
    }

    // 공지판을 읽기 전용으로 넘긴다
    public IReadOnlyNoticeBoard Get() => _board;

    public void MarkAsRead(long id)
    {
        // 새로 읽음이 되었을 때만 저장하고 알린다
        if (!_board.TryMarkAsRead(id))
        {
            return;
        }

        _readRepository.SaveReadIds(_board.ReadIds);
        OnNoticeChanged?.Invoke();
    }

    private async UniTaskVoid LoadAsync()
    {
        IReadOnlyList<Notice> notices = null;

        try
        {
            // 서버에서 공지를 읽는다
            notices = await _repository.LoadAllAsync();
        }
        catch (Exception e)
        {
            // 실패는 경고로 남긴다
            Debug.LogWarning($"공지를 불러오지 못했습니다: {e.Message}");
        }

        // 기다리는 동안 매니저가 파괴되었으면 아무것도 하지 않는다
        if (this == null)
        {
            return;
        }

        // 읽기가 끝났음을 적는다
        _isLoading = false;

        // 성공하면 목록을 바꾸고, 실패하면 실패를 적는다
        if (notices != null)
        {
            _board.Replace(notices);
        }
        else
        {
            _board.MarkLoadFailed();
        }

        // 공지판이 바뀌었음을 알린다
        OnNoticeChanged?.Invoke();
    }
}
