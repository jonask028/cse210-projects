class BanditChief : Boss
{
  private const int _bloodPriceCost = 4;
  private const int _bloodPriceBonus = 2;
  private bool _usedBloodPrice;

  public BanditChief(List<Monster> minions)
    : base(minions, "Bandit Chief", "Outpost Bandits", [], [], 2,
      "The chief grips a heavy cleaver with a handle wrapped in stolen saddle leather.",
      [], [], 30, 3, 3, "Bandit Chief",
      [new Weapon("Heavy Cleaver", "A butcher's cleaver sharpened on a river stone.", "cleaver", "slash", 2)])
  {
  }

  public override void TakeTurn(Hero hero)
  {
    if (!_usedBloodPrice && TryBloodPrice())
    {
      _usedBloodPrice = true;
      return;
    }

    base.TakeTurn(hero);
  }

  protected override Weapon CreateWeaponLoot()
  {
    return new Weapon("Reclaimed Longsword", "A well-kept blade recovered from the chief's stash.", "sword", "slash", 8);
  }

  private bool TryBloodPrice()
  {
    List<Monster> livingMinions = [];
    foreach (Monster minion in GetMinions())
    {
      if (minion.GetCurrentHp() > 0)
      {
        livingMinions.Add(minion);
      }
    }

    if (livingMinions.Count == 0 || !TrySpendHp(_bloodPriceCost))
    {
      return false;
    }

    foreach (Monster minion in livingMinions)
    {
      minion.SetPower(minion.GetPower() + _bloodPriceBonus);
    }

    Console.WriteLine($"The Bandit Chief uses Blood price, spending {_bloodPriceCost} HP. His minions gain {_bloodPriceBonus} attack.");
    return true;
  }
}
