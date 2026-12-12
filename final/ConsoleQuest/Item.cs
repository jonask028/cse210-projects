class Item
{
  private string _name;
  private string _description;

  public Item(string name, string description)
  {
    _name = name;
    _description = description;
  }

  public virtual string GetInfo()
  {
    return $"{_name}: {_description}";
  }

  public string GetName()
  {
    return _name;
  }
}
