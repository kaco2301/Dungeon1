using System;
using System.Data;
using UnityEngine;
public class Health : MonoBehaviour, IDamageable
{
    public event Action<float, float> OnHealthChanged; // (현재HP, 최대HP)
    public event Action OnDeath;

    private PlayerStat _playerStat;

    private float _currentHp;
    private float _maxHp;
    private float _defense;

    public float CurrentHp => _currentHp;
    public float MaxHp => _maxHp;

    private void Awake()
    {
        _playerStat = GetComponent<PlayerStat>();
    }
    private void OnEnable()
    {
        // 이벤트 구독: 스탯이 바뀌면(장비 교체 등) 내 정보를 갱신한다.
        if (_playerStat != null)
        {
            _playerStat.OnStatsUpdated += UpdateStats;

            // 초기화 시점에 이미 스탯이 있다면 바로 적용 (순서 보장용)
            if (_playerStat.CurrentStats != null && _playerStat.CurrentStats.MaxHp > 0)
            {
                UpdateStats(_playerStat.CurrentStats);
            }
        }
    }

    private void OnDisable()
    {
        if (_playerStat != null)
            _playerStat.OnStatsUpdated -= UpdateStats;
    }

    private void UpdateStats(Stat stat)
    {
        float previousMaxHp = _maxHp;

        // 1. 최신 스탯 정보로 갱신
        _maxHp = stat.MaxHp;
        _defense = stat.Defense;

        // 2. 체력 보정 로직
        // 게임 시작 시(MaxHp가 0이었다가 설정될 때)는 풀피로 채워줌
        if (previousMaxHp == 0 && _maxHp > 0)
        {
            _currentHp = _maxHp;
        }
        else
        {
            // 장비 교체 등으로 MaxHp가 줄어들었을 때, 현재 체력이 Max를 넘지 않게 조정
            _currentHp = Mathf.Clamp(_currentHp, 0, _maxHp);

        }

        // UI 갱신 알림
        OnHealthChanged?.Invoke(_currentHp, _maxHp);
    }

    public void TakeDamage(float damage)
    {
        // 로컬에 저장된 방어력 사용
        float finalDamage = Mathf.Max(damage - _defense, 0);

        _currentHp = Mathf.Clamp(_currentHp - finalDamage, 0, _maxHp);
        OnHealthChanged?.Invoke(_currentHp, _maxHp);

        if (_currentHp <= 0)
            Die();
    }

    public void Heal(float amount)
    {
        _currentHp = Mathf.Clamp(_currentHp + amount, 0, _maxHp);
        OnHealthChanged?.Invoke(_currentHp, _maxHp);
    }

    private void Die()
    {
        Debug.Log($"{gameObject.name} 사망");
        OnDeath?.Invoke();
    }



}
