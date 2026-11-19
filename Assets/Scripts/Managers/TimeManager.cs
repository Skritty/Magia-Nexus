using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using Skritty.Tools.Utilities;
using UnityEngine;

public class Stat_InitiativeSpeed : NumericalSolver, IStat<float> { }

public class TimeManager : Singleton<TimeManager>
{
    [Serializable]
    public class Timeline
    {
        [field: SerializeField]
        public float Time {  get; set; }
        public List<Entity> participatingEntities = new();
        public List<InitiativeSpot> initiatives = new();
        public int maxInitiativeCount;
        public int currentTurnIndex;
    }

    [Serializable]
    public class InitiativeSpot
    {
        public float timePosition;
        public Entity binding;

        public InitiativeSpot(Entity binding)
        {
            Debug.Log(binding.GetStat<Stat_InitiativeSpeed>().Value);
            Debug.Log(roundLength);
            timePosition = roundLength * binding.GetStat<Stat_InitiativeSpeed>().Value;
            this.binding = binding;
        }

        public InitiativeSpot(InitiativeSpot prev) 
        {
            timePosition = roundLength * prev.binding.GetStat<Stat_InitiativeSpeed>().Value + (prev == null ? 0 : prev.timePosition);
            binding = prev.binding;
        }
    }

    public List<Timeline> timelines = new();
    public Timeline CurrentTimeline => timelines[0];
    public Entity CurrentTurn => CurrentTimeline.initiatives[CurrentTimeline.currentTurnIndex].binding;
    public Entity[] InitiativeOrder => CurrentTimeline.initiatives.Select(x => x.binding).ToArray();
    private const float roundLength = 6;
    private const int viewableRounds = 3;
    private bool progressingToNextTurn;

    private void Start()
    {
        foreach(Entity entity in participants)
        {
            entity.GetStat<Stat_InitiativeSpeed>().Value = UnityEngine.Random.Range(0.7f, 1.3f);
        }
        CalculateNewInitiative(participants.ToArray());
    }

    /// <summary>
    /// Generate a new initative list
    /// </summary>
    public void CalculateNewInitiative(params Entity[] entities)
    {
        CurrentTimeline.participatingEntities.Clear();
        CurrentTimeline.initiatives.Clear();
        CurrentTimeline.currentTurnIndex = 0;
        CurrentTimeline.maxInitiativeCount = entities.Length * viewableRounds;

        foreach (Entity entity in entities)
        {
            AddSortedInitativeSpot(new InitiativeSpot(entity));
        }
        
        foreach (InitiativeSpot spot in CurrentTimeline.initiatives.ToArray())
        {
            CurrentTimeline.participatingEntities.Add(spot.binding);
            AddSortedInitativeSpot(new InitiativeSpot(spot));
        }
    }

    /// <summary>
    /// Updates the time position of the next turn of the binding object
    /// </summary>
    public void UpdateInitiative(Entity binding, float speed)
    {
        InitiativeSpot[] spots = CurrentTimeline.initiatives.ToArray();
        for (int i = CurrentTimeline.initiatives.Count - 1; i >= 0; i--)
        {
            if(spots[i].binding == binding)
            {
                InitiativeSpot changing = spots[i];
                CurrentTimeline.initiatives.Remove(changing);
                changing.timePosition = 1 - speed;
                AddSortedInitativeSpot(changing);
                break;
            }
        }
    }

    private void AddSortedInitativeSpot(InitiativeSpot spot)
    {
        bool added = false;
        for (int i = 0; i < CurrentTimeline.initiatives.Count; i++)
        {
            if (spot.timePosition < CurrentTimeline.initiatives[i].timePosition)
            {
                CurrentTimeline.initiatives.Insert(i, spot);
                added = true;
                break;
            }
        }
        if (added == false)
        {
            CurrentTimeline.initiatives.Add(spot);
        }
    }

    // TODO: dynamic speed updating
    [Button()]
    public void NextTurn()
    {
        if (progressingToNextTurn || CurrentTimeline.initiatives.Count == 0) return;

        AddNewTurn(CurrentTimeline.initiatives[CurrentTimeline.currentTurnIndex].binding);
        if (CurrentTimeline.currentTurnIndex < CurrentTimeline.maxInitiativeCount / viewableRounds)
        {
            CurrentTimeline.currentTurnIndex++;
        }
        else
        {
            CurrentTimeline.initiatives.RemoveAt(0);
        }
        if (CurrentTimeline.currentTurnIndex - 1 >= 0)
        {
            progressingToNextTurn = true;
            StartCoroutine(ProgressToNextTurn(CurrentTimeline.initiatives[CurrentTimeline.currentTurnIndex].timePosition - CurrentTimeline.initiatives[CurrentTimeline.currentTurnIndex - 1].timePosition));
        }
    }

    private void AddNewTurn(Entity binding)
    {
        for (int i = CurrentTimeline.initiatives.Count - 1; i >= 0; i--)
        {
            if (CurrentTimeline.initiatives[i].binding == binding)
            {
                AddSortedInitativeSpot(new InitiativeSpot(CurrentTimeline.initiatives[i]));
                break;
            }
        }
    }

    private IEnumerator ProgressToNextTurn(float deltaTime)
    {
        for (float i = 0; i < deltaTime; i += Time.fixedDeltaTime)
        {
            foreach (Entity entity in CurrentTimeline.participatingEntities)
            {
                entity.TickMechanics();
            }
            yield return null;
        }
        progressingToNextTurn = false;
    }

    public List<Entity> participants = new();
}

// Keep track of time when -Time Advances- OR reguarly outside of combat when the player performs actions

// Sending an ally back in time
// --TURN 1--
// Enemy 1: Wolf (Speed of 130%) | -0.3
// Strategist (Speed of 110%)    | -0.1
// Virtual 0 time
// Enemy 2 (100%)                | 0
// Chronomancer (90%)            | 0.1
// Farseer (90%)
// Enemy 3 (90%)
// Enemy 4 (80%)
// Strategist <- Sent back in time
// Enemy 5 (70%)

// --TURN 2--
// Enemy 1
// Strategist <- Removed from time
// Enemy 2
// Chronomancer <- YOU ARE HERE
// Farseer
// Enemy 3
// Enemy 4
// Strategist <- New initiative order after being sent back in time
// Enemy 5

// --TURN 3--
// Enemy 1
// Strategist <- Removed from time
// -Time Advances-
// Enemy 2
// Chronomancer
// Farseer
// Enemy 3
// Enemy 4
// Strategist <- New initiative order after being sent back in time
// Enemy 5

// Sending something forward in time
// --TURN 1--
// Enemy 1
// Strategist
// -Time Advances-
// Enemy 2
// Chronomancer
// Farseer
// Enemy 3
// Enemy 4
// Enemy 5

// --TURN 2--
// Enemy 1
// Strategist
// -Time Advances-
// Enemy 2
// Chronomancer <- YOU ARE HERE
// Strategist <- Moved forward in time
// Farseer
// Enemy 3
// Enemy 4
// Enemy 5

// --TURN 3--
// Enemy 1
// Strategist <- Removed from time
// -Time Advances-
// Enemy 2
// Chronomancer
// Strategist <- New initiative order after being sent forward in time
// Farseer
// Enemy 3
// Enemy 4
// Enemy 5