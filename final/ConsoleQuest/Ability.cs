abstract class Ability : Item
{
  private int _uses;
  private int _cooldown;
  private int _remainingUses;
  private int _remainingCooldown;

  protected Ability(string name, string description, int uses, int cooldown)
    : base(name, description)
  {
    _uses = uses;
    _cooldown = cooldown;
    StartEncounter();
  }

  public override string GetInfo()
  {
    return _uses < 0 ? base.GetInfo() : $"{base.GetInfo()} ({_remainingUses} uses left)";
  }

  public void StartEncounter()
  {
    _remainingUses = _uses;
    _remainingCooldown = 0;
  }

  public bool CanUse()
  {
    return _remainingUses != 0 && _remainingCooldown == 0;
  }

  public (int Attacks, int ArmorBonus) UseAbility()
  {
    if (!CanUse())
    {
      throw new InvalidOperationException("This ability is not ready.");
    }

    if (_remainingUses > 0)
    {
      _remainingUses--;
    }

    // Finishing this turn consumes the first tick; the cooldown starts on the next turn.
    _remainingCooldown = _cooldown + 1;
    return GetTurnEffect();
  }

  public void FinishTurn()
  {
    _remainingCooldown = Math.Max(0, _remainingCooldown - 1);
  }

  protected abstract (int Attacks, int ArmorBonus) GetTurnEffect();
}
