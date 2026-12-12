class Menu
{

  public void ProcessMenu()
  {
    Game game = new([], []);
    List<string> choices = [];
    for (int i = 0; i < game.HeroCount; i++)
    {
      choices.Add(game.GetHero(i).GetInfo());
    }

    while (true)
    {
      Console.WriteLine("Welcome to Console Quest! Choose a class to get started");
      int? choiceIndex = ProcessChoiceMenu(choices);
      if (choiceIndex is null)
      {
        return;
      }

      Hero hero = game.GetHero(choiceIndex.Value);
      Console.WriteLine($"Choose a name for your {hero.GetClassName()}");
      Console.Write("> ");
      string? name = Console.ReadLine();
      if (name is null)
      {
        return;
      }

      if (name.Length < 1)
      {
        Console.WriteLine("Name must be at least 1 character");
        continue;
      }

      hero.SetName(name);
      Adventure adventure = new BanditOutpost(hero);
      adventure.Play(this);
      return;
    }
  }

  public int? ProcessChoiceMenu(List<string> choices)
  {
    if (choices.Count == 0)
    {
      return null;
    }

    for (int i = 0; i < choices.Count; i++)
    {
      Console.WriteLine($"{i + 1}. {choices[i]}");
    }

    while (true)
    {
      Console.Write("> ");
      string? input = Console.ReadLine();
      if (input is null)
      {
        return null;
      }

      if (int.TryParse(input, out int choice) && choice >= 1 && choice <= choices.Count)
      {
        return choice - 1;
      }

      Console.WriteLine($"Input must be a number from 1 to {choices.Count}");
    }
  }
}
