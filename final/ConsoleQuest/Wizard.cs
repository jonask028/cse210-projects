class Wizard : Hero
{
  public Wizard(
    string? name,
    List<Item> inventory,
    string modifier,
    string[] dialogue
    )
    : base(name, inventory, modifier, dialogue, "Wizard")
  {
    SetDescription("A Scholar of the arcane, your magics will reduce your foes to ashes in a single word.");
    SetHp(10);
    SetPower(8);
    SetArmor(0);
    SetAbilities([]);
    SetWeapons([
      new("Wizard's Staff", "A wooden staff made from an ancient tree, inscribed with runes and filled with magic", "wizardStaff", "magic", 10)
    ]);
  }
}
