class Monk : Hero
{
  public Monk(
    string? name,
    Item[] inventory,
    string modifier,
    string[] dialogue
    )
    : base(name, inventory, modifier, dialogue, "monk")
  {
    SetDescription("At one with the universe and in touch with inner peace, your martial skill will leave your foes confounded at the speed of your blows");
    SetHp(30);
    SetPower(10);
    SetArmor(2);
    SetAbilities([]);
    SetWeapons([
      new("Meteor Hammer", "Sturdy rope and a heavy weight make this a deadly whirlwind of force", "meteorHammer", "blunt", 9)
    ]);
  }

}
