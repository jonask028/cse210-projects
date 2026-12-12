abstract class Entity
{
  private string _description;
  private string[] _dialogue;
  private Ability[] _abilities;
  private int _currentHp;
  private int _maxHp;
  private int _power;
  private int _armor;
  private string _className;
  private Weapon[] _weapons;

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
    int damage = target.TakeDamage(power, damageType);
    return $"{target._className} took {damage} damage.";
  }

  public string DealDamage(Weapon weapon, Entity target)
  {
    return DealDamage(_power + weapon.GetPower(), target, weapon.GetDamageType());
  }

  public int TakeDamage(int amount, string damageType)
  {
    if (amount <= 0 || _currentHp <= 0)
    {
      return 0;
    }

    long adjustedDamage = AdjustDamageForType(amount, damageType);
    int damage = (int)Math.Min(_currentHp, Math.Max(1, adjustedDamage - _armor));
    _currentHp -= damage;
    return damage;
  }

  protected virtual long AdjustDamageForType(int amount, string damageType)
  {
    return amount;
  }

  public virtual string GetInfo()
  {
    throw new NotImplementedException();
  }

  public void DisplayDialogue(string textLine)
  {
    Console.WriteLine(textLine);
  }

  private string GetDialogueString()
  {
    throw new NotImplementedException();
  }

  public int GetCurrentHp()
  {
    return _currentHp;
  }

  public void HealToFull()
  {
    _currentHp = _maxHp;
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

  public IReadOnlyList<Weapon> GetWeapons()
  {
    return _weapons;
  }

  public void SetAbilities(Ability[] abilities)
  {
    _abilities = abilities;
  }

  public void SetWeapons(Weapon[] weapons)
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
