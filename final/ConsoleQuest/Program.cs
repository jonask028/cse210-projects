class Program
{
  private Game _saveGame = new(heroes: [], adventures: []);
  private List<Hero> _heroes = [];
  static void Main()
  {
    Menu newMenu = new();
    newMenu.ProcessMenu();
  }

  private void SaveGame(Game game)
  {
    throw new NotImplementedException();
  }

  private void LoadGame()
  {
    throw new NotImplementedException();
  }
}