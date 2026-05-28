using FightingGameCLI.Domain.Entitites;

namespace FightingGameCLI.Domain.Interfaces;

public interface IHero
{
  int HealthPoints { get; }
  int AttackPoints { get; }
  int SkillCooldown { get; }
  void UseSkill(Enemy target);
}