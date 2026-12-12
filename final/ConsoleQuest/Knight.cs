class Knight : Hero
{
  public Knight(
    string? name,
    List<Item> inventory,
    string modifier,
    string[] dialogue
    )
    : base(name, inventory, modifier, dialogue, "Knight")
  {
    SetDescription("Master of shield and blade, challenge your foes with strength and courage.");
    SetHp(35);
    SetPower(7);
    SetArmor(10);
    SetAbilities([new Guard(), new AttackSurge()]);
    SetWeapons([
      new("Longsword", "Gleaming steel which cuts down foes with ease", "sword", "standard", 6),
      new("Round Shield", "A studded wooden shield banded with iron", "shield", "blunt", 4)
    ]);
  }
}
