namespace FightingGameCLI.Domain.Entitites;

using FightingGameCLI.Domain.Interfaces;

public class Hero : Character
{
  public IHero Class { get; }

  public Hero(string name, IHero heroClass) : base(name, heroClass.HealthPoints)
  {
    Class = heroClass;
  }
}