class Event
{
  private string[] _dialogue;
  private bool _completed;

  public Event(string[] dialogue, bool completed)
  {
    _dialogue = dialogue;
    _completed = completed;
  }

  public virtual string GetInfo()
  {
    throw new NotImplementedException();
  }

  public virtual int? Play(Hero hero, Menu menu, int nextEventIndex)
  {
    ShowDialogue();
    SetCompleted(true);
    return nextEventIndex;
  }

  protected void ShowDialogue()
  {
    foreach (string line in _dialogue)
    {
      Console.WriteLine(line);
    }
  }

  public bool GetCompleted()
  {
    return _completed;
  }

  public void SetCompleted(bool complete)
  {
    _completed = complete;
  }
}
