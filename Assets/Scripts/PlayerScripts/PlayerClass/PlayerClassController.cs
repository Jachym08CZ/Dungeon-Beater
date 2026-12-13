using System;
using UnityEngine;

public class PlayerClassController : MonoBehaviour
{
    private PlayerStats _playerStats;
    private PlayerHealthScript _playerHealth;

    private float _baseMaxHealth;
    private float _baseMaxMana;
    private float _baseMaxStamina;

    [SerializeField] private PlayerClass _startingClass;
    [SerializeField] private PlayerClass _currentClass;
    public event Action OnClassChanged;
    public PlayerClass CurrentClass { get { return _currentClass; } }

    private void Awake()
    {
        _playerStats = GetComponent<PlayerStats>();
        _playerHealth = GetComponent<PlayerHealthScript>();

        _baseMaxHealth = _playerHealth.MaxHealth;
        _baseMaxMana = _playerStats.maxMana;
        _baseMaxStamina = _playerStats.maxStamina;
    }
    private void Start()
    {
        if (_startingClass != null)
        {
            ChooseClass(_startingClass);
        }
    }

    public void ChooseClass(PlayerClass newClass)
    {
        _currentClass = newClass;

        _playerStats.SetMaxMana(_baseMaxMana * newClass.ManaMultiplier);
        _playerStats.SetMaxStamina(_baseMaxStamina * newClass.StaminaMultiplier);
        _playerHealth.SetMaxHealth(_baseMaxHealth * newClass.HealthMultiplier);

        OnClassChanged?.Invoke();
    }
}
