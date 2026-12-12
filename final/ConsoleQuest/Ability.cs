class Ability : Item
{
  private string _attribute;
  private int _duration;
  private int _magnitude;
  private int _uses;
  private int _cooldown;

  public Ability(
    string name,
    string description,
    string attribute,
    int duration,
    int magnitude,
    int uses,
    int cooldown)
    : base(name, description)
  {
    _attribute = attribute;
    _duration = duration;
    _magnitude = magnitude;
    _uses = uses;
    _cooldown = cooldown;
  }

  public override string GetInfo()
  {
    throw new NotImplementedException();
  }

  public Entity[] UseAbility(Entity user, Entity target)
  {
    throw new NotImplementedException();
  }
}
