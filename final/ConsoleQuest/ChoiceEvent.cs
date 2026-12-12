class ChoiceEvent : Event
{
  private string[] _choices;
  private int _choice;
  private Ability[] _consequences;
  private int[]? _destinations;

  public ChoiceEvent(
    string[] dialogue,
    bool completed,
    string[] choices,
    int choice,
    Ability[] consequences,
    int[]? destinations = null)
    : base(dialogue, completed)
  {
    _choices = choices;
    _choice = choice;
    _consequences = consequences;
    _destinations = destinations;
  }

  public int GetChoice()
  {
    return _choice;
  }

  public override int? Play(Hero hero, Menu menu, int nextEventIndex)
  {
    ShowDialogue();
    int? choice = menu.ProcessChoiceMenu([.. _choices]);
    if (choice is null)
    {
      return null;
    }

    _choice = choice.Value;
    SetCompleted(true);
    return _destinations?[_choice] ?? nextEventIndex;
  }

  public string TriggerConsequence()
  {
    throw new NotImplementedException();
  }

  public override string GetInfo()
  {
    throw new NotImplementedException();
  }
}
