class Weapon : Item
{
  private string _weaponType;
  private string _damageType;
  private int _power;

  public Weapon(string name, string description, string weaponType, string damageType, int power)
    : base(name, description)
  {
    _weaponType = weaponType;
    _damageType = damageType;
    _power = power;
  }

  public int GetPower()
  {
    return _power;
  }

  public void SetPower(int newPower)
  {
    _power = newPower;
  }

  public string GetWeaponType()
  {
    return _weaponType;
  }

  public string GetDamageType()
  {
    return _damageType;
  }
}
