class Boss
(
  Monster[] minions,
  Boss[] phases,
  string bossTitle,
  string faction,
  string[] weaknesses,
  string[] resistances,
  string[] immunities,
  int tier,
  string description,
  string[] dialogue,
  Ability[] abilities,
  int maxHp,
  int power,
  int armor,
  string className,
  Weapon[] weapons
)
: Monster
(
  faction,
  weaknesses,
  resistances,
  immunities,
  tier,
  description,
  dialogue,
  abilities,
  maxHp,
  power,
  armor,
  className,
  weapons
)
{
  private Monster[] _minions = minions;
  private Boss[] _phases = phases;
  private int _currentPhase = 0;
  private string _bossTitle = bossTitle;
  protected override string GetInfo()
  {
    throw new NotImplementedException();
  }

  protected Boss ChangePhase()
  {
    throw new NotImplementedException();
  }

  protected Boss SummonMinion()
  {
    throw new NotImplementedException();
  }
}