class Wretch : Hero
{
  public Wretch(
    string? name,
    List<Item> inventory,
    string modifier,
    string[] dialogue
    )
    : base(name, inventory, modifier, dialogue, "Wretch")
  {
    SetDescription("The lowest of society, a true bottom feeder. Your resourcefullness is all you have.");
    SetHp(20);
    SetPower(2);
    SetArmor(0);
    SetAbilities([]);
    SetWeapons([
      new("Club", "A crude length of fire-hardened wood, sturdy and capable", "club", "blunt", 7)
    ]);
  }
}
