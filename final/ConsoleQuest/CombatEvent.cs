class CombatEvent : Event
{
  private Monster[][] _waves;
  private int _currentWave;
  private int? _nextEventIndex;
  private Monster? _victoryTarget;

  public CombatEvent(
    string[] dialogue,
    Monster[][] waves,
    int? nextEventIndex = null,
    Monster? victoryTarget = null)
    : base(dialogue, false)
  {
    _waves = waves;
    _nextEventIndex = nextEventIndex;
    _victoryTarget = victoryTarget;
  }

  public override int? Play(Hero hero, Menu menu, int nextEventIndex)
  {
    ShowDialogue();
    while (_currentWave < _waves.Length)
    {
      if (_waves.Length > 1)
      {
        Console.WriteLine($"Wave {_currentWave + 1} of {_waves.Length}");
      }

      if (!FightWave(hero, menu, _waves[_currentWave]))
      {
        return null;
      }

      _currentWave++;
    }

    hero.HealToFull();
    Console.WriteLine($"You catch your breath and recover to {hero.GetCurrentHp()} HP.");
    SetCompleted(true);
    return _nextEventIndex ?? nextEventIndex;
  }

  private bool FightWave(Hero hero, Menu menu, Monster[] enemies)
  {
    while (hero.GetCurrentHp() > 0)
    {
      List<Monster> targets = [];
      foreach (Monster enemy in enemies)
      {
        if (enemy.GetCurrentHp() > 0)
        {
          targets.Add(enemy);
        }
      }

      if (targets.Count == 0)
      {
        return true;
      }

      if (!ChooseAndAttack(hero, menu, targets))
      {
        return false;
      }

      if (_victoryTarget?.GetCurrentHp() == 0)
      {
        return true;
      }

      foreach (Monster enemy in targets)
      {
        if (hero.GetCurrentHp() == 0)
        {
          return false;
        }

        if (enemy.GetCurrentHp() > 0)
        {
          enemy.TakeTurn(hero);
        }
      }
    }

    return false;
  }

  private static bool ChooseAndAttack(Hero hero, Menu menu, List<Monster> targets)
  {
    Console.WriteLine($"You have {hero.GetCurrentHp()} HP. Choose a target:");
    List<string> targetChoices = [];
    foreach (Monster target in targets)
    {
      targetChoices.Add(target.GetInfo());
    }

    int? targetIndex = menu.ProcessChoiceMenu(targetChoices);
    if (targetIndex is null)
    {
      return false;
    }

    IReadOnlyList<Weapon> weapons = hero.GetWeapons();
    List<string> weaponChoices = [];
    foreach (Weapon weapon in weapons)
    {
      weaponChoices.Add(weapon.GetInfo());
    }

    Console.WriteLine("Choose a weapon:");
    int? weaponIndex = menu.ProcessChoiceMenu(weaponChoices);
    if (weaponIndex is null)
    {
      return false;
    }

    Console.WriteLine(hero.DealDamage(weapons[weaponIndex.Value], targets[targetIndex.Value]));
    return true;
  }
}
