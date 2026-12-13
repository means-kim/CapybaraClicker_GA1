using DG.Tweening;
using UnityEngine;

// 수동 클릭으로 카피바라를 때리면 메인 카메라를 흔드는 피드백
public class CameraShakeFeedBack : MonoBehaviour, IFeedBack
{
    [Header("카메라 쉐이크 (DOShakePosition)")]
    [SerializeField] private float _shakeDuration = 0.15f;
    [SerializeField] private float _shakeStrength = 0.05f;
    [SerializeField] private int _shakeVibrato = 10;
    [SerializeField] private float _shakeRandomness = 90f;

    private Transform _cameraTransform;
    private Vector3 _originalPosition;

    private void Awake()
    {
        // 메인 카메라를 한 번만 찾는다
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError($"{nameof(CameraShakeFeedBack)}: MainCamera 태그가 붙은 카메라를 찾지 못했다.", this);
            return;
        }

        // 쉐이크가 끝나면 돌아올 기준 위치를 저장한다
        _cameraTransform = mainCamera.transform;
        _originalPosition = _cameraTransform.position;
    }

    public void Play(ClickInfo clickInfo)
    {
        // 수동 클릭이 아니면 흔들지 않는다
        if (clickInfo.ClickType != ClickType.Manual)
        {
            return;
        }

        // 카메라를 못 찾았으면 Awake에서 에러를 남겼으니 여기서는 예외만 막는다
        if (_cameraTransform == null)
        {
            return;
        }

        // 이전 쉐이크를 끊고 기준 위치에서 다시 시작한다
        _cameraTransform.DOKill();
        _cameraTransform.position = _originalPosition;

        // 2D라 x, y 방향으로만 흔든다
        Vector3 strength = new Vector3(_shakeStrength, _shakeStrength, 0f);
        _cameraTransform.DOShakePosition(_shakeDuration, strength, _shakeVibrato, _shakeRandomness);
    }
}
