using System.Collections.Generic;
using UnityEngine;

public class Stat_Concentration : NumericalSolver, IStat<float> { }

public class EncounterManager : MonoBehaviour
{
    public List<Entity> participants = new();

    private void Start()
    {
        foreach (Entity entity in participants)
        {
            entity.GetStat<Stat_Concentration>().Value = Random.Range(4, 9);
        }
        participants.Sort((x, y) => 
        {
            float c1 = x.GetStat<Stat_Concentration>().Value;
            float c2 = y.GetStat<Stat_Concentration>().Value;
            if (c1 == c2) return 0;
            if (c1 > c2) return 1;
            else return -1;
        });
        StartNewEncounter(participants.ToArray());
    }

    public void StartNewEncounter(params Entity[] entities)
    {
        foreach (Entity entity in entities)
        {
            AddNewTurn(entity);

            /*entity.GetStat<Stat_Concentration>().SubscribeOnValueChange(() =>
            {
                timeline.RemoveTimelineEvent(te, stepIndex);
                stepIndex = (int)entity.GetStat<Stat_Concentration>().Value;
                timeline.AddTimelineEvent(te, stepIndex);
            });*/
        }
    }

    private void DoEntityTurn(Entity entity)
    {
        Debug.Log($"{entity.name}'s Turn");

        // DO TURN STUFF

        AddNewTurn(entity);
    }

    private void AddNewTurn(Entity entity)
    {
        TimelineEvent te = new TimelineEvent(() => DoEntityTurn(entity), TimelineEventType.Decision);
        int stepIndex = TimeManager.Instance.CurrentTimeline.CurrentIndex + (int)entity.GetStat<Stat_Concentration>().Value;
        TimeManager.Instance.CurrentTimeline.AddTimelineEvent(te, stepIndex);
    }
}
