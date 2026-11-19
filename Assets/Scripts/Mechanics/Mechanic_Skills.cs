using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class Stat_MaximumSkillPoints : NumericalSolver, IStat<float> { }
public class Stat_CurrentSkillPoints : NumericalSolver, IStat<float> { }
public class Stat_SkillPointRecoveryRate : NumericalSolver, IStat<float> { }
public class Stat_NegativeSkillPointSpeedLoss : NumericalSolver, IStat<float> { }
public class Stat_Skills : ListStat<Skill>, IStat<Skill> { }
public class Stat_SkillConditions : ListStat<SkillCondition>, IStat<SkillCondition> { }
public class Stat_SkillReactions : ListStat<SkillCondition>, IStat<SkillCondition> { }
public class Stat_Stunned : BooleanPrioritySolver, IStat<bool> { }
public class Stat_Channeling : BooleanPrioritySolver, IStat<bool> { }
public class Trigger_SkillTriggerCheck : Trigger<Trigger_SkillTriggerCheck, Entity> { }
public class Trigger_DefaultSkill : Trigger<Trigger_DefaultSkill, Entity> { }
public class Trigger_OnEntityStartSkill : Trigger<Trigger_OnEntityStartSkill, (Entity entity, Skill skill)> { }
public class Trigger_OnEntityEndSkill : Trigger<Trigger_OnEntityEndSkill, (Entity entity, Skill skill)> { }
public class Mechanic_Skills : Mechanic
{
    [FoldoutGroup("Skills"), ShowInInspector]
    private Skill activeSkill;
    [FoldoutGroup("Skills"), ReadOnly, ShowInInspector]
    private Queue<Skill> queuedSkills = new();
    [FoldoutGroup("Skills"), ReadOnly, ShowInInspector]
    private Skill queuedReaction;
    [FoldoutGroup("Skills"), ReadOnly, ShowInInspector]
    private int tick;

    public override void Initialize()
    {
        Owner.GetStat<Stat_CurrentSkillPoints>().Value = Owner.GetStat<Stat_MaximumSkillPoints>().Value;
    }

    public override void OnTurnStart()
    {
        Owner.GetStat<Stat_CurrentSkillPoints>().Value = Mathf.Clamp(Owner.GetStat<Stat_CurrentSkillPoints>().Value + Owner.GetStat<Stat_SkillPointRecoveryRate>().Value, 0, Owner.GetStat<Stat_MaximumSkillPoints>().Value);
    }

    public override void Tick()
    {
        if (Owner.GetStat<Stat_CurrentSkillPoints>().Value < 0)
        {
            Owner.GetStat<Stat_Stunned>().Add(new Modifier_Priority<bool>(value: true, priority: byte.MaxValue, tickDuration: (int)Owner.GetStat<Stat_NegativeSkillPointSpeedLoss>().Value + 1));
            Owner.GetStat<Stat_CurrentSkillPoints>().Value = 0;
        }

        if (Owner.GetStat<Stat_Stunned>().Value)
        {
            if(activeSkill != null) EndSkill();
            return;
        }

        if (queuedReaction != null)
        {
            if (activeSkill.Cancelable(tick, queuedReaction)) TryStartSkill(queuedReaction);
            queuedReaction = null;
        }

        if (activeSkill == null)
        {
            if (queuedSkills.Count == 0) return;
            TryStartSkill(queuedSkills.Dequeue());
        }

        if (activeSkill.Tick(Owner, tick)) EndSkill();

        tick++;
    }

    public bool TryStartSkill(Skill skill)
    {
        if (skill.skillPointCost <= Owner.GetStat<Stat_CurrentSkillPoints>().Value)
        {
            EndSkill();
            tick = 0;
            Owner.GetStat<Stat_CurrentSkillPoints>().Value = Mathf.Clamp(Owner.GetStat<Stat_CurrentSkillPoints>().Value - skill.skillPointCost, -float.MinValue, Owner.GetStat<Stat_MaximumSkillPoints>().Value);
            activeSkill = skill;
            activeSkill.OnStart(Owner);
            Debug.Log($"{Owner} started {activeSkill}");
            return true;
        }
        return false;
    }

    public void EndSkill()
    {
        activeSkill?.OnEnd(Owner);
        activeSkill = null;
    }
}
