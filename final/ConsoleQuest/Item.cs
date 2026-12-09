class Item(string name, string description)
{
  private string _name = name;
  private string _description = description;

  protected virtual string GetInfo()
  {
    throw new NotImplementedException();
  }
}