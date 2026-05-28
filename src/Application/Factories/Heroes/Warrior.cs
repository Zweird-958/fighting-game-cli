namespace FightingGameCLI.Application.Classes;

using FightingGameCLI.Domain.Entitites;
using FightingGameCLI.Domain.Interfaces;

public class Warrior : IHero
{
  public int HealthPoints => 120;
  public int AttackPoints => 18;
  public int SkillCooldown => 2;

  public void UseSkill(Enemy target)
  {
    // dégâts × 1,5, cooldown 2 tours
    Console.WriteLine("⚔️ Coup puissant ! Dégâts augmentés de 50% pour ce tour.");
  }
}