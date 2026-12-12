class Assassin : Hero
{
  public Assassin(
    string? name,
    List<Item> inventory,
    string modifier,
    string[] dialogue
    )
    : base(name, inventory, modifier, dialogue, "Assassin")
  {
    SetDescription("A drop of poison in a cup, a flash of a knife in the dark — your targets never see you coming.");
    SetHp(15);
    SetPower(3);
    SetArmor(4);
    SetAbilities([]);
    Weapon dagger = new("Dagger", "Sharp and quick, these strike like a snake's fangs", "dagger", "slash", 3);
    SetWeapons([dagger, dagger]);
  }
}
