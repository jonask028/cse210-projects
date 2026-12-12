class AttackSurge : Ability
{
  public AttackSurge() : base("Attack Surge", "Attack twice this turn.", 1, 8)
  {
  }

  protected override (int Attacks, int ArmorBonus) GetTurnEffect()
  {
    return (2, 0);
  }
}
