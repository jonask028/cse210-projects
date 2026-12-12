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
    choices.Add("Quit");
    List<string> adventures = [];
    for (int i = 0; i < game.AdventureCount; i++)
    {
      adventures.Add(game.GetAdventure(i).GetInfo());
    }

    while (true)
    {
      if (!Console.IsOutputRedirected)
      {
        Console.Clear();
      }

      Console.WriteLine("Welcome to Console Quest! Choose a hero");
      int? choiceIndex = ProcessChoiceMenu(choices);
      if (choiceIndex is null || choiceIndex.Value == game.HeroCount)
      {
        return;
      }

      Hero hero = game.GetHero(choiceIndex.Value);
      if (hero.GetName() is null)
      {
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
      }

      Console.WriteLine("Choose an adventure:");
      int? adventureIndex = ProcessChoiceMenu(adventures);
      if (adventureIndex is null || game.GetAdventure(adventureIndex.Value).Play(hero, this) is null)
      {
        return;
      }

      Console.WriteLine("Press Enter to return to the menu.");
      if (Console.ReadLine() is null)
      {
        return;
      }
    }
  }

  public bool ProcessInventoryMenu(Hero hero)
  {
    List<Item> inventory = hero.GetInventory();
    if (inventory.Count == 0)
    {
      Console.WriteLine("No items in inventory, press enter to return to previous menu.");
      return Console.ReadLine() is not null;
    }

    List<string> choices = inventory.Select(item => item.GetInfo()).ToList();
    choices.Add("Return to previous menu");
    int? choice = ProcessChoiceMenu(choices);
    if (choice is null)
    {
      return false;
    }

    if (choice.Value < inventory.Count)
    {
      Console.WriteLine(hero.AddOrUseItem(inventory[choice.Value], -1));
    }

    return true;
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
        if (!Console.IsOutputRedirected)
        {
          Console.Clear();
        }

        return choice - 1;
      }

      Console.WriteLine($"Input must be a number from 1 to {choices.Count}");
    }
  }
}
