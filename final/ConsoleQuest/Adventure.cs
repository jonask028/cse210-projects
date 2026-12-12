class Adventure
{
  private string _title;
  private List<Event> _events;
  private Hero _hero;
  private int _currentEventIndex;

  public Adventure(string title, List<Event> events, Hero hero)
  {
    _title = title;
    _events = events;
    _hero = hero;
  }

  public string GetInfo()
  {
    return _title;
  }

  public void Play(Menu menu)
  {
    Console.WriteLine(GetInfo());
    while (_currentEventIndex < _events.Count)
    {
      int? nextEvent = _events[_currentEventIndex].Play(_hero, menu, _currentEventIndex + 1);
      if (nextEvent is null)
      {
        if (_hero.GetCurrentHp() == 0)
        {
          Console.WriteLine("You were defeated.");
        }

        return;
      }

      _currentEventIndex = nextEvent.Value;
    }
  }
}
