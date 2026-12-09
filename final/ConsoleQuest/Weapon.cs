class Weapon(string name, string description, string weaponType, string damageType, int power) : Item(name, description)
{
  private string _weaponType = weaponType;
  private string _damageType = damageType;
  private int _power = power;

  protected int GetPower()
  {
    return _power;
  }

  protected void SetPower(int newPower)
  {
    _power = newPower;
  }

  protected string GetWeaponType()
  {
    return _weaponType;
  }

  protected string GetDamageType()
  {
    return _damageType;
  }
}