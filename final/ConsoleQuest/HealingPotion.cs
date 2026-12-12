class HealingPotion : Item
{
  private const int _healingAmount = 6;

  public HealingPotion() : base("Healing Potion", $"Restores up to {_healingAmount} HP.")
  {
  }

  public int Drink(Hero hero)
  {
    return hero.Heal(_healingAmount);
  }
}
