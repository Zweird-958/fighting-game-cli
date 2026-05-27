using FightingGameCLI.Application;
using FightingGameCLI.Application.Factories;
using FightingGameCLI.Domain.Entitites;
using FightingGameCLI.Domain.Enums;

namespace FightingGameCLI.Api;

public class Program
{
  public static void Main(string[] args)
  {
    CharacterCreationMenu characterCreationMenu = new();
    characterCreationMenu.CreateCharacter();
  }
}