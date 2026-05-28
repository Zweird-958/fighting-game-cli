using FightingGameCLI.Application;

namespace FightingGameCLI.Cli;

public class Program
{
  public static void Main(string[] args)
  {
    CharacterCreationMenu characterCreationMenu = new();
    characterCreationMenu.CreateCharacter();
  }
}