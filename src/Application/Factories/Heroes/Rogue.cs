namespace FightingGameCLI.Application.Classes;

using FightingGameCLI.Domain.Entitites;
using FightingGameCLI.Domain.Interfaces;

public class Rogue : IHero
{
  public int HealthPoints => 90;
  public int AttackPoints => 12;
  public int SkillCooldown => 2;

  private float CRIT_CHANCE = 0.3F;
  private float CRIT_MULTIPLIER = 2.0F;
  private float NORMAL_MULTIPLIER = 1.0F;

  private bool IsCriticalHit() => new Random().NextDouble() < CRIT_CHANCE;

  public void UseSkill(Enemy target)
  {
    float damageMultiplier = IsCriticalHit() ? CRIT_MULTIPLIER : NORMAL_MULTIPLIER;

    target.TakeDamage((int)Math.Round(AttackPoints * damageMultiplier));
  }
}
