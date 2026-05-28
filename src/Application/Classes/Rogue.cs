namespace FightingGameCLI.Application.Classes;

using FightingGameCLI.Domain.Entitites;
using FightingGameCLI.Domain.Interfaces;

public class Rogue : IHero
{
  public int HealthPoints => 90;
  public int AttackPoints => 12;
  public int SkillCooldown => 2;

  public void UseSkill(Enemy target)
  {
    Console.WriteLine("30% que l'attaque fasse double dégâts, cooldown 2 tours");
  }
}
