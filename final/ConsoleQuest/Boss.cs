class Boss : Monster
{
  private List<Monster> _minions;
  private string _bossTitle;

  public Boss(
    List<Monster> minions,
    string bossTitle,
    string faction,
    string[] weaknesses,
    string[] resistances,
    int tier,
    string description,
    string[] dialogue,
    List<Ability> abilities,
    int maxHp,
    int power,
    int armor,
    string className,
    List<Weapon> weapons)
    : base(faction, weaknesses, resistances, tier, description, dialogue, className)
  {
    _minions = minions;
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

  protected List<Monster> GetMinions()
  {
    return _minions;
  }
}
