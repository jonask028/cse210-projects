class BanditOutpost : Adventure
{
  public BanditOutpost() : base("The Bandit Outpost")
  {
  }

  protected override List<Event> CreateEvents(int completions)
  {
    const int gate = 2;
    const int tunnel = 4;
    const int chiefShelter = 5;

    Monster lookout = CreateBandit("Bandit Lookout", completions);
    Monster guard = CreateBandit("Bandit Guard", completions);
    BanditChief chief = new([lookout, guard]);
    chief.ScaleForCompletions(completions);

    return
    [
      new Event([
        "Stolen wagons and rope-lashed planks form a crooked wall across the ravine.",
        "Smoke leaks from patchwork tarps. Somewhere inside, bandits are dividing their haul."
      ], false),
      new ChoiceEvent([
        "A sentry paces behind the wagon gate. A narrow drainage tunnel runs beneath the palisade."
      ], false, ["Approach the wagon gate", "Search the drainage tunnel"], -1, [gate, tunnel]),
      new CombatEvent([
        "A bandit jumps down from a wagon with a cudgel. Behind him, a deserter draws a battered saber."
      ], [[CreateBandit("Bandit", completions)], [CreateDeserter(completions)]]),
      new CombatEvent([
        "Beyond the gate, stolen carts and crates hem in a muddy courtyard.",
        "Two bandits scramble out from behind a cart. Two deserters follow from the tarpaulin shelter."
      ],
      [
        [CreateBandit("Bandit", completions), CreateBandit("Bandit", completions)],
        [CreateDeserter(completions)],
        [CreateDeserter(completions)]
      ], nextEventIndex: chiefShelter),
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

  private static Monster CreateBandit(string name, int completions)
  {
    Monster bandit = new("Outpost Bandits", [], [], 1, "A raider in a patched coat.", [], name);
    bandit.SetHp(8);
    bandit.SetPower(2);
    bandit.SetArmor(1);
    bandit.SetWeapons([new Weapon("Knotted Cudgel", "A rough branch wrapped in cord for grip.", "club", "blunt", 1)]);
    bandit.ScaleForCompletions(completions);
    return bandit;
  }

  private static Monster CreateDeserter(int completions)
  {
    Monster deserter = new("Outpost Bandits", [], [], 2,
      "A former soldier wearing a scavenged mail shirt and no insignia.", [], "Deserter");
    deserter.SetHp(12);
    deserter.SetPower(3);
    deserter.SetArmor(2);
    deserter.SetWeapons([new Weapon("Notched Saber", "A worn service blade with a chipped edge.", "sword", "slash", 2)]);
    deserter.ScaleForCompletions(completions);
    return deserter;
  }
}
