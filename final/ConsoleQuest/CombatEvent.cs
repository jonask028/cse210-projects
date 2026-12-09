class CombatEvent(string[] dialogue, bool completed, Monster[] monsters, int amountTier1, int amountTier2, int maxWave) : Event(dialogue, completed)
{
  private Monster[] _monsters = monsters;
  private int _amountTier1 = amountTier1;
  private int _amounttier2 = amountTier2;
  private int _currentWave = 0;
  private int _maxWave = maxWave;

  protected void SpawnMonster(Monster monster)
  {

  }

  protected void CompleteWave()
  {

  }

  protected override string GetInfo()
  {
    throw new NotImplementedException();
  }
}