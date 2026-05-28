namespace FightingGameCLI.Application.Classes;

using FightingGameCLI.Domain.Entitites;
using FightingGameCLI.Domain.Interfaces;

public class Mage : IHero
{

  public int HealthPoints => 80;
  public int AttackPoints => 12;
  public int SkillCooldown => 3;

  public void UseSkill(Enemy target)
  {
    target.TakeDamage(AttackPoints);
    Console.WriteLine("	Éclair — dégâts magiques fixes + ignore 50 % de l’armure ennemie, cooldown 3 tours");
  }
}
