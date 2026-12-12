class Knight : Hero
{
  public Knight(
    string? name,
    Item[] inventory,
    string modifier,
    string[] dialogue
    )
    : base(name, inventory, modifier, dialogue, "knight")
  {
    SetDescription("Master of shield and blade, challenge your foes with strength and courage.");
    SetHp(35);
    SetPower(7);
    SetArmor(10);
    SetAbilities([
      new("Guard", "Raise your shield to boost your armor this turn", "armor", 1, 5, -1, 1),
      new("Attack Surge", "Attack twice this turn", "attack", 1, 1, 1, 8)
    ]);
    SetWeapons([
      new("Longsword", "Gleaming steel which cuts down foes with ease", "sword", "standard", 6),
      new("Round Shield", "A studded wooden shield banded with iron", "shield", "blunt", 4)
    ]);
  }
}
