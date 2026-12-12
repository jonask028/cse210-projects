class BanditOutpost : Adventure
{
  public BanditOutpost(Hero hero) : base("The Bandit Outpost", CreateEvents(), hero)
  {
  }

  private static List<Event> CreateEvents()
  {
    const int gate = 2;
    const int tunnel = 3;
    const int chiefShelter = 4;

    Monster lookout = CreateBandit("Bandit Lookout");
    Monster guard = CreateBandit("Bandit Guard");
    BanditChief chief = new([lookout, guard]);

    return
    [
      new Event([
        "Stolen wagons and rope-lashed planks form a crooked wall across the ravine.",
        "Smoke leaks from patchwork tarps. Somewhere inside, bandits are dividing their haul."
      ], false),
      new ChoiceEvent([
        "A sentry paces behind the wagon gate. A narrow drainage tunnel runs beneath the palisade."
      ], false, ["Approach the wagon gate", "Search the drainage tunnel"], -1, [], [gate, tunnel]),
      new CombatEvent([
        "A bandit jumps down from a wagon with a cudgel. Behind him, a deserter draws a battered saber."
      ], [[CreateBandit("Bandit")], [CreateDeserter()]], nextEventIndex: chiefShelter),
      new Event([
        "You crawl past a cache of stolen sacks and climb through a gap behind the cookfire.",
        "The gate guards never see you. A trail of muddy bootprints leads to the chief's shelter."
      ], false),
      new CombatEvent([
        "The chief steps out of a shelter made from two overturned carts. His guards close in."
      ], [[chief, lookout, guard]], victoryTarget: chief),
      new Event([
        "The Bandit Chief falls. Anyone still standing drops their weapon and scatters into the ravine.",
        "The outpost is cleared."
      ], false)
    ];
  }

  private static Monster CreateBandit(string name)
  {
    Monster bandit = new("Outpost Bandits", [], [], 1, "A raider in a patched coat.", [], name);
    bandit.SetHp(8);
    bandit.SetPower(2);
    bandit.SetArmor(1);
    bandit.SetWeapons([new Weapon("Knotted Cudgel", "A rough branch wrapped in cord for grip.", "club", "blunt", 1)]);
    return bandit;
  }

  private static Monster CreateDeserter()
  {
    Monster deserter = new("Outpost Bandits", [], [], 2,
      "A former soldier wearing a scavenged mail shirt and no insignia.", [], "Deserter");
    deserter.SetHp(12);
    deserter.SetPower(3);
    deserter.SetArmor(2);
    deserter.SetWeapons([new Weapon("Notched Saber", "A worn service blade with a chipped edge.", "sword", "slash", 2)]);
    return deserter;
  }
}
