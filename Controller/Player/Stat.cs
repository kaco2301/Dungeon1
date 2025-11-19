using UnityEngine;
//값이 계속 바뀌는 런타임 전용 스냅샷
[System.Serializable]
public class Stat
{
    [Header("Primary Stats")]
    [Tooltip("힘: 데미지 보너스 증가")]
    [SerializeField] protected int _strength;
    [Tooltip("손재주: 아이템 장착속도, 공격속도 증가")]
    [SerializeField] protected int _dexterity;
    [Tooltip("의지: 마법 피해 보너스, 마나최대치 증가")]
    [SerializeField] protected int _intelligence;
    [Tooltip("활력: 최대체력 증가")]
    [SerializeField] protected int _vitality;
    [Tooltip("민첩: 이동속도, interaction 속도 증가(문따기)")]
    [SerializeField] protected int _agility;

    public int Strength { get { return _strength; } set { _strength = value; } }
    public int Dexterity { get { return _dexterity; } set { _dexterity = value; } }
    public int Intelligence { get { return _intelligence; } set { _intelligence = value; } }
    public int Vitality { get { return _vitality; } set { _vitality = value; } }
    public int Agility { get { return _agility; } set { _agility = value; } }

    [Header("Base Derived Stats")]
    [SerializeField] protected int _level;
    [SerializeField] protected float _physicalDmgBonus;
    [SerializeField] protected float _spellDmgBonus;
    [SerializeField] protected float _maxHp;
    [SerializeField] protected float _hp;
    [SerializeField] protected float _maxMana;
    [SerializeField] protected float _mana;
    [SerializeField] protected float _defense;
    [SerializeField] protected float _movespeed;
    [SerializeField] protected float _attackSpeed;
    [SerializeField] protected float _actionSpeed;

    public int Level { get { return _level; } set { _level = value; } }
    public float PhysicalDmgBonus { get { return _physicalDmgBonus; } set { _physicalDmgBonus = value; } }
    public float SpellDmgBonus { get { return _spellDmgBonus; } set { _spellDmgBonus = value; } }
    public float MaxHp { get { return _maxHp; } set { _maxHp = value; } }
    public float Hp { get { return _hp; } set { _hp = value; } }
    public float MaxMana { get { return _maxMana; } set { _maxMana = value; } }
    public float Mana { get { return _mana; } set { _mana = value; } }
    public float Defense { get { return _defense; } set { _defense = value; } }
    public float AttackSpeed { get { return _attackSpeed; } set { _attackSpeed = value; } }
    public float ActionSpeed { get { return _actionSpeed; } set { _actionSpeed = value; } }
    public float MoveSpeed { get { return _movespeed; } set { _movespeed = value; } }
    public float RunSpeed { get; set; }
    public float SprintSpeed { get; set; }

    public Stat(Stat other)
    {
        this.Strength = other.Strength;
        this.Dexterity = other.Dexterity;
        this.Intelligence = other.Intelligence;
        this.Vitality = other.Vitality;
        this.Agility = other.Agility;

        this.Level = other.Level;
        this.PhysicalDmgBonus = other.PhysicalDmgBonus;
        this.SpellDmgBonus = other.SpellDmgBonus;
        this.MaxHp = other.MaxHp;
        this.Hp = other.Hp;
        this.MaxMana = other.MaxMana;
        this.Mana = other.Mana;
        this.Defense = other.Defense;
        this.MoveSpeed = other.MoveSpeed;
        this.RunSpeed = other.RunSpeed;
        this.SprintSpeed = other.SprintSpeed; 
        this.AttackSpeed = other.AttackSpeed;
        this.ActionSpeed = other.ActionSpeed;
    }

    public Stat()
    {
        _hp = 1;
        _maxHp = 1;
        _mana = 0;
        _maxMana = 0;
        _attackSpeed = 1.0f;
        _actionSpeed = 1.0f;
        _movespeed = 1.0f;
        _physicalDmgBonus = 0.0f;
    }
    
}