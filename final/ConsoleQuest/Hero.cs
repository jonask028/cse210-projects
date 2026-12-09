class Hero
(
  string name,
  Item[] inventory,
  string modifier,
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
  private string _name = name;
  private string _modifier = modifier;
  private Item[] _inventory = inventory;

  protected override string GetInfo()
  {
    throw new NotImplementedException();
  }

  protected string AddOrUseItem(Item item, int amount)
  {
    throw new NotImplementedException();
  }
}