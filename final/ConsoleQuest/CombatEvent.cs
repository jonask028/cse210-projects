class CombatEvent : Event
{
  private List<List<Monster>> _waves;
  private int _currentWave;
  private int? _nextEventIndex;
  private Monster? _victoryTarget;

  public CombatEvent(
    string[] dialogue,
    List<List<Monster>> waves,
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
    foreach (Ability ability in hero.GetAbilities())
    {
      ability.StartEncounter();
    }

    while (_currentWave < _waves.Count)
    {
      if (_waves.Count > 1)
      {
        Console.WriteLine($"Wave {_currentWave + 1} of {_waves.Count}");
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

  private bool FightWave(Hero hero, Menu menu, List<Monster> enemies)
  {
    while (hero.GetCurrentHp() > 0)
    {
      List<Monster> targets = GetLivingTargets(enemies);
      if (targets.Count == 0)
      {
        return true;
      }

      int? armorBonus = TakeHeroTurn(hero, menu, targets, enemies);
      if (armorBonus is null)
      {
        return false;
      }

      if (_victoryTarget?.GetCurrentHp() == 0)
      {
        return true;
      }

      TakeEnemyTurns(hero, targets, armorBonus.Value);
      foreach (Ability ability in hero.GetAbilities())
      {
        ability.FinishTurn();
      }
    }

    return false;
  }

  private int? TakeHeroTurn(Hero hero, Menu menu, List<Monster> targets, List<Monster> enemies)
  {
    List<Ability> abilities = hero.GetAbilities().Where(ability => ability.CanUse()).ToList();
    while (true)
    {
      List<string> choices = targets.Select(target => target.GetInfo()).ToList();
      int inventoryIndex = choices.Count;
      choices.Add("Check inventory");

      int firstAbilityIndex = choices.Count;
      foreach (Ability ability in abilities)
      {
        choices.Add(ability.GetInfo());
      }

      Console.WriteLine($"You have {hero.GetCurrentHp()} HP. Choose a target or action:");
      int? choice = menu.ProcessChoiceMenu(choices);
      if (choice is null)
      {
        return null;
      }

      if (choice.Value == inventoryIndex)
      {
        if (!menu.ProcessInventoryMenu(hero))
        {
          return null;
        }

        continue;
      }

      if (choice.Value < targets.Count)
      {
        return AttackWithChosenWeapon(hero, menu, targets[choice.Value]) ? 0 : null;
      }

      return UseAbility(hero, menu, abilities[choice.Value - firstAbilityIndex], enemies);
    }
  }

  private int? UseAbility(Hero hero, Menu menu, Ability ability, List<Monster> enemies)
  {
    (int attacks, int armorBonus) = ability.UseAbility();
    Console.WriteLine($"You use {ability.GetName()}.");
    for (int attack = 0; attack < attacks; attack++)
    {
      List<Monster> targets = GetLivingTargets(enemies);
      if (targets.Count == 0 || _victoryTarget?.GetCurrentHp() == 0)
      {
        break;
      }

      Console.WriteLine("Choose a target:");
      int? targetIndex = menu.ProcessChoiceMenu(targets.Select(target => target.GetInfo()).ToList());
      if (targetIndex is null || !AttackWithChosenWeapon(hero, menu, targets[targetIndex.Value]))
      {
        return null;
      }
    }

    return armorBonus;
  }

  private static List<Monster> GetLivingTargets(List<Monster> enemies)
  {
    return enemies.Where(enemy => enemy.GetCurrentHp() > 0).ToList();
  }

  private static void TakeEnemyTurns(Hero hero, List<Monster> targets, int armorBonus)
  {
    hero.SetTemporaryArmor(armorBonus);
    try
    {
      foreach (Monster enemy in targets)
      {
        if (hero.GetCurrentHp() == 0)
        {
          break;
        }

        if (enemy.GetCurrentHp() > 0)
        {
          enemy.TakeTurn(hero);
        }
      }
    }
    finally
    {
      hero.SetTemporaryArmor(0);
    }
  }

  private static bool AttackWithChosenWeapon(Hero hero, Menu menu, Monster target)
  {
    List<Weapon> weapons = hero.GetWeapons();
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

    Console.WriteLine(hero.DealDamage(weapons[weaponIndex.Value], target));
    foreach (Item item in target.LootBody())
    {
      Console.WriteLine($"You loot {item.GetName()} from {target.GetClassName()}.");
      if (item is Weapon weapon)
      {
        OfferWeapon(hero, menu, weapon);
      }
      else
      {
        hero.AddOrUseItem(item, 1);
      }
    }

    return true;
  }

  private static void OfferWeapon(Hero hero, Menu menu, Weapon weapon)
  {
    if (menu.ProcessChoiceMenu([$"Equip {weapon.GetInfo()}", "Leave it"]) == 0)
    {
      Console.WriteLine(hero.EquipWeapon(weapon)
        ? $"You equip {weapon.GetName()}."
        : $"You already have {weapon.GetName()} equipped.");
    }
  }
}
