class Guard : Ability
{
  public Guard() : base("Guard", "Raise your shield for 5 extra armor during the enemy turn.", -1, 1)
  {
  }

  protected override (int Attacks, int ArmorBonus) GetTurnEffect()
  {
    return (0, 5);
  }
}
