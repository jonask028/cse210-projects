abstract class Hero : Entity
{
  private string? _name;
  private string _modifier;
  private Item[] _inventory;

  protected Hero(
    string? name,
    Item[] inventory,
    string modifier,
    string[] dialogue,
    string className)
    : base("", dialogue, className)
  {
    _name = name;
    _modifier = modifier;
    _inventory = inventory;
  }

  public override string GetInfo()
  {
    string className = GetClassName();
    string displayName = className.Length == 0 ? className : char.ToUpperInvariant(className[0]) + className[1..];
    return $"{displayName}: {GetDescription()}";
  }

  public void SetName(string name)
  {
    _name = name;
  }

  public string AddOrUseItem(Item item, int amount)
  {
    throw new NotImplementedException();
  }
}
