class ChoiceEvent(string[] dialogue, bool completed, string[] choices, int choice, Ability[] consequences) : Event(dialogue, completed)
{
  private string[] _choices = choices;
  private int _choice = choice;
  private Ability[] _consequences = consequences;

  protected int GetChoice()
  {
    return -9000;
  }

  protected string TriggerConsequence()
  {
    throw new NotImplementedException();
  }

  protected override string GetInfo()
  {
    throw new NotImplementedException();
  }
}