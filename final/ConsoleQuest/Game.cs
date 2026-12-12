class Game
{
  private List<Hero> _heroes;
  private Adventure[] _adventures;

  public Game(List<Hero> heroes, Adventure[] adventures)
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
  }

  public void CreateNewAdventures()
  {

  }

  public int HeroCount => _heroes.Count;

  public Hero GetHero(int index)
  {
    return _heroes[index];
  }
}
