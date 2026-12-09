class Monster
(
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
: Entity
(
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
  private string _faction = faction;
  private string[] _weaknesses = weaknesses;
  private string[] _resistances = resistances;
  private string[] _immunities = immunities;
  private int _tier = tier;

  protected string DealModifiedDamage(int power, Entity target, string damageType)
  {
    base.DealDamage(power, target);
    throw new NotImplementedException();
  }

  protected override string GetInfo()
  {
    throw new NotImplementedException();
  }

  protected Item LootBody(Item[] lootTable, Entity looter)
  {
    throw new NotImplementedException();
  }
}