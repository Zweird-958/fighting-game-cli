namespace FightingGameCLI.Application.Factories;

using FightingGameCLI.Domain.Enums;
using FightingGameCLI.Domain.Interfaces;
using FightingGameCLI.Application.Classes;
using FightingGameCLI.Domain.Entitites;

public class HeroFactory
{
  private readonly Dictionary<HeroClass, Func<IHero>> _registre = new()
  {
    [HeroClass.Warrior] = () => new Warrior(),
    [HeroClass.Mage] = () => new Mage(),
    [HeroClass.Rogue] = () => new Rogue(),
  };

  public Hero Create(string name, HeroClass type)
  {
    if (!_registre.TryGetValue(type, out var factory))
      throw new ArgumentException($"Héros inconnu : {type}");


    return new Hero(name, factory());
  }
};

