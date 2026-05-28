namespace FightingGameCLI.Application.Classes;

using FightingGameCLI.Domain.Entitites;
using FightingGameCLI.Domain.Interfaces;

public class Warrior : IHero
{
  private readonly float DAMAGE_MULTIPLIER = 1.5F;
  public int HealthPoints => 120;
  public int AttackPoints => 18;
  public int SkillCooldown => 2;

  public void UseSkill(Enemy target)
  {
    target.TakeDamage((int)Math.Round(AttackPoints * DAMAGE_MULTIPLIER));
  }
}