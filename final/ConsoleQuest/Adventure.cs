class Adventure(string title, List<Event> events, Hero hero, Monster[] monsters, Boss boss)
{

  private string _title = title;
  private List<Event> _events = events;
  private Hero _hero = hero;
  private Monster[] _monsters = monsters;
  private Boss _boss = boss;

  protected string GetInfo()
  {
    throw new NotImplementedException();
  }

  protected void TriggerEvent(int eventIndex)
  {

  }
}