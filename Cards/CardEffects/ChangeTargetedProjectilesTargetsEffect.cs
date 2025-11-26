public class ChangeTargetedProjectilesTargetsEffect : CardEffect
{
    public ChangeTargetedProjectilesTargetsEffect(ChangeTargetedProjectilesTargetsEffectData data) : base(data)
    {

    }

    protected override void InternalApplyEffect(ITargetable target)
    {
        if (target is not Character targetCharacter) return;
        
        var projectiles = GameManager.GetManager<CardsEffectsManager>().Projectiles;
        foreach(var p in projectiles)
        {
            var isValidProjectile = p != projectile && cardOwner != targetCharacter;
            if (p.Target is CharmSlot charmSlot)
            {
                if (charmSlot.Owner == cardOwner && isValidProjectile)
                {
                    var newTarget = p.Owner.CharmSlots[charmSlot.Index];
                    p.ChangeTarget(cardOwner, newTarget);    
                }
            }
            else if (p.Target is Character)
            {
                if(p.Target == cardOwner && isValidProjectile)
                {
                    p.ChangeTarget(cardOwner, target);
                }
            }
        }
    }

    public override int GetCardEffectScore(ITargetable target)
    {
        if (target is Character character)
        {
            int finalScore = 0;

            var projectiles = GameManager.GetManager<CardsEffectsManager>().Projectiles;

            foreach (var p in projectiles)
            {
                if (p.Target == cardOwner && cardOwner != target)
                {
                    int projectileScore = p.Card.GetCardEffectScore(cardOwner);
                    finalScore += projectileScore;
                }
            }
            return finalScore;
        }
        return base.GetCardEffectScore(target);
    }
}
