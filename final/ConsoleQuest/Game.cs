class Game
{
  private List<Hero> _heroes;
  private List<Adventure> _adventures;

  public Game(List<Hero> heroes, List<Adventure> adventures)
  {
    _heroes = heroes.Count > 0 ? heroes :
    [
      new Archer(null, [], "", []),
      new Assassin(null, [], "", []),
      new Knight(null, [], "", []),
      new Monk(null, [], "", []),
      new Wizard(null, [], "", []),
      new Wretch(null, [], "", [])
    ];
    _adventures = adventures;
    CreateNewAdventures();
  }

  public void CreateNewAdventures()
  {
    if (_adventures.Count == 0)
    {
      _adventures = [new BanditOutpost()];
    }
  }

  public int HeroCount => _heroes.Count;
  public int AdventureCount => _adventures.Count;

  public Hero GetHero(int index)
  {
    return _heroes[index];
  }

  public Adventure GetAdventure(int index)
  {
    return _adventures[index];
  }
}
