using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

// 타격 위치에 대미지 숫자를 띄워 올리고 흐려지면 끝났다고 알리는 클래스
public class DamageFloater : MonoBehaviour
{
    [Header("글자")]
    [SerializeField] private TMP_Text _damageText;

    [Header("손 클릭 (Manual)")]
    [SerializeField] private Color _manualColor = Color.white;
    [SerializeField] private float _manualScale = 1f;

    [Header("오리 공격 (Auto)")]
    [SerializeField] private Color _autoColor = new Color(0.53f, 0.81f, 0.98f);
    [SerializeField] private float _autoScale = 0.85f;

    [Header("튀어나옴")]
    [SerializeField] private float _popDuration = 0.2f;
    [SerializeField] private float _popStartRatio = 0.3f;

    [Header("떠오름")]
    [SerializeField] private float _riseDuration = 0.8f;
    [SerializeField] private float _riseDistance = 1f;

    [Header("흐려짐")]
    [SerializeField] private float _fadeDelay = 0.4f;
    [SerializeField] private float _fadeDuration = 0.4f;

    private Sequence _sequence;

    private void Awake()
    {
        // 필수 칸이 비어 있으면 바로 알린다
        if (_damageText == null)
        {
            Debug.LogError($"{nameof(DamageFloater)}: _damageText 칸이 비어 있다.", this);
        }
    }

    private void OnDisable()
    {
        // 풀로 돌아가거나 파괴되면 남은 Tween을 끊는다
        _sequence?.Kill();
    }

    public void Show(ClickInfo clickInfo, Action<DamageFloater> onFinished)
    {
        // 글자 칸이 비어 있으면 연출할 수 없다
        if (_damageText == null)
        {
            Debug.LogError($"{nameof(DamageFloater)}: _damageText 칸이 비어 있어 대미지를 띄울 수 없다.", this);
            return;
        }

        // 클릭 종류에 따라 색과 크기를 고른다
        bool isManual = clickInfo.ClickType == ClickType.Manual;
        Color color = isManual ? _manualColor : _autoColor;
        float targetScale = isManual ? _manualScale : _autoScale;

        // 타격 위치에 숫자를 놓고 색을 입힌다
        transform.position = new Vector3(clickInfo.HitPosition.x, clickInfo.HitPosition.y, transform.position.z);
        _damageText.text = "+" + clickInfo.Damage.ToFormattedString();
        _damageText.color = color;

        // 이전 연출이 남아 있으면 끊고 작은 크기에서 시작한다
        _sequence?.Kill();
        transform.localScale = Vector3.one * (targetScale * _popStartRatio);

        // 튀어나오면서 위로 오르고, 중간부터 흐려진다
        float startY = transform.position.y;
        _sequence = DOTween.Sequence();
        _sequence.Append(transform.DOScale(targetScale, _popDuration).SetEase(Ease.OutBack));
        _sequence.Join(transform.DOMoveY(startY + _riseDistance, _riseDuration));
        _sequence.Insert(_fadeDelay, DOTween.ToAlpha(() => _damageText.color, value => _damageText.color = value, 0f, _fadeDuration));

        // 끝나면 호출한 쪽에 알려 풀로 돌려보내게 한다
        _sequence.OnComplete(() => onFinished?.Invoke(this));
    }
}
