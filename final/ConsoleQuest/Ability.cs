class Ability(string name, string description, string attribute, int duration, int magnitude, int uses, int cooldown) : Item(name, description)
{
  private string _attribute = attribute;
  private int _duration = duration;
  private int _magnitude = magnitude;
  private int _uses = uses;
  private int _cooldown = cooldown;

  protected override string GetInfo()
  {
    throw new NotImplementedException();
  }

  protected Entity[] UseAbility(Entity user, Entity target)
  {
    throw new NotImplementedException();
  }
}