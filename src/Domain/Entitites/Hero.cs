namespace FightingGameCLI.Domain.Entitites;

using FightingGameCLI.Domain.Interfaces;
using FightingGameCLI.Domain.ValueObjects;

public class Hero : Character
{
  public IHero Class { get; }
  public int CurrentSkillCooldown { get; set; } = HeroConstants.DEFAULT_SKILL_COOLDOWN;

  public Hero(string name, IHero heroClass) : base(name, heroClass.HealthPoints, heroClass.AttackPoints)
  {
    Class = heroClass;
  }
}