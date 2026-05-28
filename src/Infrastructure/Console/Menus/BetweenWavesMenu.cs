using FightingGameCLI.Application.States;
using FightingGameCLI.Domain.Entitites;

namespace FightingGameCLI.Infrastructure.Menus;

public class BetweenWavesMenu
{
  public static void Execute(CombatSession session)
  {
    Console.WriteLine("══════════════════════════════════════════");
    Console.WriteLine($"  VAGUE {session.CurrentWave}/{session.TotalWaves} — Tour du joueur");
    Console.WriteLine("══════════════════════════════════════════");
    Console.WriteLine($"  Héros : {session.Hero.Name} ({session.Hero.Class.GetType().Name})   PV : {session.Hero.Health}/{session.Hero.MaxHealth}");
    Console.WriteLine($"  Cooldown compétence : {session.Hero.CurrentSkillCooldown} tour(s)");
    Console.WriteLine($"  Soins restants : {session.Hero.HealCharges}");
    Console.WriteLine();
    Console.WriteLine("  Ennemis :");

    foreach (Enemy enemy in session.Enemies)
    {
      Console.WriteLine($"   {enemy.Name}        PV : {enemy.Health}/{enemy.MaxHealth}");
    }
  }
}
