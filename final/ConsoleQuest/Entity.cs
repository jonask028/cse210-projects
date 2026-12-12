abstract class Entity
{
  private string _description;
  private string[] _dialogue;
  private List<Ability> _abilities;
  private int _currentHp;
  private int _maxHp;
  private int _power;
  private int _armor;
  private int _temporaryArmor;
  private string _className;
  private List<Weapon> _weapons;

  public Entity(string description, string[] dialogue, string className)
  {
    _description = description;
    _dialogue = dialogue;
    _abilities = [];
    _className = className;
    _weapons = [];
  }

  public string DealDamage(int power, Entity target, string damageType = "")
  {
    string targetName = target.GetCombatName();
    int damage = target.TakeDamage(power, damageType);
    return $"{GetCombatName()} attacks {targetName} for {damage} damage.";
  }

  public string DealDamage(Weapon weapon, Entity target)
  {
    return DealDamage(_power + weapon.GetPower(), target, weapon.GetDamageType());
  }

  protected virtual string GetCombatName()
  {
    return _className;
  }

  public int TakeDamage(int amount, string damageType)
  {
    if (amount <= 0 || _currentHp <= 0)
    {
      return 0;
    }

    long adjustedDamage = AdjustDamageForType(amount, damageType);
    int damage = (int)Math.Min(_currentHp, Math.Max(1, adjustedDamage - _armor - _temporaryArmor));
    _currentHp -= damage;
    return damage;
  }

  protected virtual long AdjustDamageForType(int amount, string damageType)
  {
    return amount;
  }

  public abstract string GetInfo();

  public void DisplayDialogue(string textLine)
  {
    Console.WriteLine(textLine);
  }

  public int GetCurrentHp()
  {
    return _currentHp;
  }

  public void HealToFull()
  {
    _currentHp = _maxHp;
  }

  public int Heal(int amount)
  {
    int healed = Math.Min(_maxHp - _currentHp, Math.Max(0, amount));
    _currentHp += healed;
    return healed;
  }

  protected void IncreaseStats(int hp, int power, int armor)
  {
    SetHp(_maxHp + hp);
    SetPower(_power + power);
    SetArmor(_armor + armor);
  }

  protected bool TrySpendHp(int amount)
  {
    if (_currentHp <= amount)
    {
      return false;
    }

    _currentHp -= amount;
    return true;
  }

  public int GetPower()
  {
    return _power;
  }

  public List<Weapon> GetWeapons()
  {
    return _weapons;
  }

  public void SetAbilities(List<Ability> abilities)
  {
    _abilities = abilities;
  }

  public List<Ability> GetAbilities()
  {
    return _abilities;
  }

  public void SetTemporaryArmor(int armor)
  {
    _temporaryArmor = armor;
  }

  public void SetWeapons(List<Weapon> weapons)
  {
    _weapons = weapons;
  }

  public virtual void SetHp(int maxHp)
  {
    _maxHp = maxHp;
    _currentHp = _maxHp;
  }

  public virtual void SetPower(int power)
  {
    _power = power;
  }

  public virtual void SetArmor(int armor)
  {
    _armor = armor;
  }

  public virtual void SetDescription(string description)
  {
    _description = description;
  }

  protected string GetDescription()
  {
    return _description;
  }

  public string GetClassName()
  {
    return _className;
  }
}
