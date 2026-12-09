class Event(string[] dialogue, bool completed)
{
  private string[] _dialogue = dialogue;
  private bool _completed = completed;

  protected virtual string GetInfo()
  {
    throw new NotImplementedException();
  }

  protected bool GetCompleted()
  {
    return _completed;
  }

  protected void SetCompleted(bool complete)
  {
    _completed = complete;
  }
}