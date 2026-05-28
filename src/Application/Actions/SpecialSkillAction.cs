using FightingGameCLI.Domain.Entitites;

namespace FightingGameCLI.Application.Actions;

public class SpecialSkillAction : ICombatAction
{

  public bool CanExecute(Hero hero) => hero.Class.SkillCooldown == 0;

  public void Execute(Hero hero, Enemy target)
  {
    hero.CurrentSkillCooldown = hero.Class.SkillCooldown;

    hero.Class.UseSkill(target);
  }
}