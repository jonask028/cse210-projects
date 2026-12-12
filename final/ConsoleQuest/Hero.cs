abstract class Hero : Entity
{
  private string? _name;
  private string _modifier;
  private List<Item> _inventory;

  protected Hero(
    string? name,
    List<Item> inventory,
    string modifier,
    string[] dialogue,
    string className)
    : base("", dialogue, className)
  {
    _modifier = modifier;
    _inventory = [.. inventory];
  }

  public override string GetInfo()
  {
    string className = GetClassName();
    return $"{_name ?? className}: {GetDescription()}";
  }

  public void SetName(string name)
  {
    _name = name;
  }

  public string? GetName()
  {
    return _name;
  }

  protected override string GetCombatName()
  {
    return _name ?? base.GetCombatName();
  }

  public List<Item> GetInventory()
  {
    return _inventory;
  }

  public string AddOrUseItem(Item item, int quantity)
  {
    if (quantity > 0)
    {
      for (int i = 0; i < quantity; i++)
      {
        _inventory.Add(item);
      }

      return $"Added {quantity} × {item.GetName()} to your inventory.";
    }

    if (quantity == 0)
    {
      return "No items were added or used.";
    }

    if (item is not HealingPotion)
    {
      return $"You can't use {item.GetName()}.";
    }

    List<HealingPotion> potions = _inventory.OfType<HealingPotion>().ToList();
    if (quantity < -potions.Count)
    {
      return "You don't have enough healing potions.";
    }

    int healed = 0;
    for (int i = 0; i < -quantity; i++)
    {
      _inventory.Remove(potions[i]);
      healed += potions[i].Drink(this);
    }

    return quantity == -1
      ? $"You drink a healing potion and restore {healed} HP."
      : $"You drink {-quantity} healing potions and restore {healed} HP.";
  }

  public bool EquipWeapon(Weapon weapon)
  {
    List<Weapon> equipped = GetWeapons();
    if (equipped.Any(existing => existing.GetName() == weapon.GetName()))
    {
      return false;
    }

    SetWeapons([.. equipped, weapon]);
    return true;
  }
}
