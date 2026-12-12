abstract class Adventure
{
  private string _title;
  private Dictionary<Type, int> _completionsByHeroClass = [];

  protected Adventure(string title)
  {
    _title = title;
  }

  public string GetInfo()
  {
    return _title;
  }

  public bool? Play(Hero hero, Menu menu)
  {
    Type heroClass = hero.GetType();
    _completionsByHeroClass.TryGetValue(heroClass, out int completions);
    List<Event> events = CreateEvents(completions);
    if (hero.GetCurrentHp() == 0)
    {
      hero.HealToFull();
    }

    Console.WriteLine(GetInfo());
    int currentEventIndex = 0;
    while (currentEventIndex < events.Count)
    {
      int? nextEvent = events[currentEventIndex].Play(hero, menu, currentEventIndex + 1);
      if (nextEvent is null)
      {
        if (hero.GetCurrentHp() == 0)
        {
          Console.WriteLine("You were defeated.");
          return false;
        }

        return null;
      }

      currentEventIndex = nextEvent.Value;
    }

    _completionsByHeroClass[heroClass] = completions + 1;
    Console.WriteLine($"{GetInfo()} completions as {hero.GetClassName()}: {completions + 1}");
    return true;
  }

  protected abstract List<Event> CreateEvents(int completions);
}
