using FightingGameCLI.Application.States;
using FightingGameCLI.Domain.Entitites;
using FightingGameCLI.Infrastructure.Menus;

namespace FightingGameCLI.Cli;

public class Program
{
  private static CombatSession? _combatSession;

  public static void Main(string[] args)
  {
    CharacterCreationMenu characterCreationMenu = new();
    Hero hero = characterCreationMenu.CreateCharacter();

    _combatSession = new CombatSession(hero);
    _combatSession.Start();
  }
}