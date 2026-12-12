class Boss : Monster
{
  private Monster[] _minions;
  private Boss[] _phases;
  private int _currentPhase;
  private string _bossTitle;

  public Boss(
    Monster[] minions,
    Boss[] phases,
    string bossTitle,
    string faction,
    string[] weaknesses,
    string[] resistances,
    int tier,
    string description,
    string[] dialogue,
    Ability[] abilities,
    int maxHp,
    int power,
    int armor,
    string className,
    Weapon[] weapons)
    : base(faction, weaknesses, resistances, tier, description, dialogue, className)
  {
    _minions = minions;
    _phases = phases;
    _currentPhase = 0;
    _bossTitle = bossTitle;
    SetAbilities(abilities);
    SetHp(maxHp);
    SetPower(power);
    SetArmor(armor);
    SetWeapons(weapons);
  }

  public override string GetInfo()
  {
    return $"{_bossTitle} ({GetCurrentHp()} HP)";
  }

  protected IReadOnlyList<Monster> GetMinions()
  {
    return _minions;
  }

  public Boss ChangePhase()
  {
    throw new NotImplementedException();
  }

  public Boss SummonMinion()
  {
    throw new NotImplementedException();
  }
}
