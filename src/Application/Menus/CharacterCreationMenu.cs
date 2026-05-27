using System.ComponentModel;
using FightingGameCLI.Application.Factories;
using FightingGameCLI.Domain.Entitites;
using FightingGameCLI.Domain.Enums;

namespace FightingGameCLI.Application;

public class CharacterCreationMenu
{
  private static readonly int MINIMUM_CLASS_INDEX = 1;
  private static readonly HeroClass[] CLASSES = Enum.GetValues<HeroClass>();
  private readonly HeroFactory _heroFactory = new();

  public void CreateCharacter()
  {
    string name = SelectName();
    HeroClass heroClass = SelectClass();
    Console.WriteLine($"Vous avez choisi : {name} le {heroClass}");
    Hero hero = _heroFactory.Create(name, heroClass);
    Console.WriteLine($"Votre héros a {hero.Health} points de vie et {hero.Class.AttackPoints} de force.");
  }


  public static string SelectName()
  {
    Console.WriteLine("Entrez votre nom de personnage:");
    string? name = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(name))
    {
      Console.WriteLine("Le nom ne peut pas être vide. Veuillez réessayer.");
      return SelectName();
    }

    return name;
  }

  private static void ListClasses()
  {
    Console.WriteLine("Choisissez une classe :");
    foreach (HeroClass heroClass in CLASSES)
    {
      Console.WriteLine($"{(int)heroClass + 1}. {heroClass}");
    }
  }

  public static HeroClass SelectClass()
  {
    ListClasses();
    string choix = Console.ReadLine() ?? "";
    if (!int.TryParse(choix, out int choixInt) || choixInt < MINIMUM_CLASS_INDEX || choixInt > CLASSES.Length)
    {
      return SelectClass();
    }

    return CLASSES[choixInt - 1];
  }
}
