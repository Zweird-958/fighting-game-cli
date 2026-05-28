using FightingGameCLI.Domain.Entitites;

namespace FightingGameCLI.Application.Actions;

public class SpecialSkillAction : ICombatHeroAction
{
  private const int NO_SKILL_COOLDOWN = 0;

  public bool CanExecute(Hero hero) => hero.CurrentSkillCooldown == NO_SKILL_COOLDOWN;

  public void Execute(Hero hero, Enemy target)
  {
    hero.CurrentSkillCooldown = hero.Class.SkillCooldown;

    hero.Class.UseSkill(target);
  }
}