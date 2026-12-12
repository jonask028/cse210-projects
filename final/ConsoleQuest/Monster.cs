class Monster : Entity
{
  private string _faction;
  private string[] _weaknesses;
  private string[] _resistances;
  private int _tier;

  public Monster(
    string faction,
    string[] weaknesses,
    string[] resistances,
    int tier,
    string description,
    string[] dialogue,
    string className
    )
    : base(description, dialogue, className)
  {
    _faction = faction;
    _weaknesses = weaknesses;
    _resistances = resistances;
    _tier = tier;
    InitMonster();
  }

  private void InitMonster()
  {
    if (_tier == 1)
    {
      SetHp(20);
      SetPower(4);
      SetArmor(3);
    }
    else
    {
      SetHp(40);
      SetPower(8);
      SetArmor(6);
    }
  }

  protected override long AdjustDamageForType(int amount, string damageType)
  {
    if (_weaknesses.Contains(damageType))
    {
      return (long)(amount * 1.5m);
    }

    if (_resistances.Contains(damageType))
    {
      return (long)(amount * 0.75m);
    }

    return amount;
  }

  public override string GetInfo()
  {
    return $"{GetClassName()} ({GetCurrentHp()} HP)";
  }

  public virtual void TakeTurn(Hero hero)
  {
    IReadOnlyList<Weapon> weapons = GetWeapons();
    string result = weapons.Count == 0
      ? DealDamage(GetPower(), hero)
      : DealDamage(weapons[0], hero);
    Console.WriteLine($"{GetClassName()} attacks. {result}");
  }

  public Item LootBody(Item[] lootTable, Entity looter)
  {
    throw new NotImplementedException();
  }
}
