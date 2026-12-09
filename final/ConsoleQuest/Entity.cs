class Entity(string description, string[] dialogue, Ability[] abilities, int maxHp, int power, int armor, string className, Weapon[] weapons)
{
  private string _description = description;
  private string[] _dialogue = dialogue;
  private Ability[] _abilities = abilities;
  private int _currentHp = maxHp;
  private int _maxHp = maxHp;
  private int _power = power;
  private int _armor = armor;
  private string _className = className;
  private Weapon[] _weapons = weapons;

  protected virtual string DealDamage(int power, Entity target)
  {
    throw new NotImplementedException();
  }

  protected virtual string GetInfo()
  {
    throw new NotImplementedException();
  }

  protected void DisplayDialogue(string textLine)
  {
    Console.WriteLine(textLine);
  }

  private string GetDialogueString()
  {
    throw new NotImplementedException();
  }
}