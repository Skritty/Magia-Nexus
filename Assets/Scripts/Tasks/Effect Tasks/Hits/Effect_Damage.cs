using System.Linq;

public class Effect_Damage : Effect_Hit
{
    public override void DoEffect(Entity Owner, Entity Target, float multiplier, bool triggered)
    {
        if (Target.Stat<Mechanic_Damageable>() == null)
        {
            base.DoEffect(Owner, Target, multiplier, triggered);
            return;
        }

        DamageInstance damageInstance = (hit as DamageInstance)?.Clone();
        if (damageInstance == null) return;
        damageInstance.EffectMultiplier *= multiplier;
        damageInstance.Owner = Owner;
        damageInstance.Target = Target;

        if (!triggered) damageInstance.PreHitTriggers();
        damageInstance.GenerateMagicEffect();
        if (!triggered) damageInstance.PostHitTriggers();
        damageInstance.CalculateDamageType();
        
        Target.Stat<Mechanic_Damageable>().TakeDamage(damageInstance, triggered);

        // TODO: THIS IS A TEST
        Effect_Damage testAttack = new Effect_Damage();
        testAttack.Stat<Stat_Targeting_Size>().Add(2.5f, CalculationStep.Multiplicative);
        testAttack.Stat<Stat_Damage_Dealt>().Add(new Modifier_Damage(100, CalculationStep.Flat, damageType: DamageType.Attack | DamageType.Slashing | DamageType.Strike));
        Trigger_PostHit.Subscribe(source =>
        {
            source.Stat<StatContext_EntityOwner>().Stat<Stat_DamageOverTime>().Add(
                new Modifier_Damage(
                    0.1f, 
                    CalculationStep.Flat, 
                    damageType: DamageType.Chaos | DamageType.DoT, 
                    tickDuration: 100));
        }, testAttack);

        Stat_MaxLife.GetValue(Owner);
        DamageCalculation.GetValue(Owner.Stat<Stat_Damage_Dealt>().Modifiers.Concat(Target.Stat<Stat_DamageTaken>().Modifiers).ToArray());
    }

    public new Effect_Damage Clone()
    {
        Effect_Damage clone = base.Clone() as Effect_Damage;
        clone.hit = hit.Clone();
        return clone;
    }
}