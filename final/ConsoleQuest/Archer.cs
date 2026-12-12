class Archer : Hero
{
  public Archer(
    string? name,
    List<Item> inventory,
    string modifier,
    string[] dialogue
    )
    : base(name, inventory, modifier, dialogue, "Archer")
  {
    SetDescription("A marksman of unmatched skill, your arrows always find their way to the bullseye.");
    SetHp(25);
    SetPower(5);
    SetArmor(2);
    SetAbilities([]);
    SetWeapons([
      new("Longbow", "A heavy bow capable of long range attacks", "bow", "pierce", 4)
    ]);
  }
}
