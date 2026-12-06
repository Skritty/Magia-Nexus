using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using Skritty.Tools.Utilities;

public class TimeManager : Singleton<TimeManager>
{
    [Serializable]
    public class Timeline : IEnumerable<TimelineStep>
    {
        [ShowInInspector, ReadOnly]
        private int _currentIndex;
        public int CurrentIndex
        {
            get => _currentIndex;
            set
            {
                int dir = value - _currentIndex;
                if (dir > 0)
                {
                    Step current = currentHead;
                    while (current != null && current.index < value)
                    {
                        current = current.next;
                    }
                    if (current != null && current.index == value)
                    {
                        currentHead = current;
                    }
                }
                else
                {
                    Step current = currentHead;
                    while (current != null && current.index > value)
                    {
                        current = current.prev;
                    }
                    if (current != null && current.index == value)
                    {
                        currentHead = current;
                    }
                }
                _currentIndex = value;

                if(_currentIndex == currentHead.index)
                {
                    currentHead.step.DoEvents(dir);
                }
            }
        }
        public TimelineStep CurrentStep => currentHead.step;

        [ShowInInspector, ReadOnly]
        private Step currentHead;
        [ShowInInspector, ReadOnly]
        private Step startHead;
        private Dictionary<int, TimelineStep> existingSteps = new();

        public class Step
        {
            public int index;
            public TimelineStep step;
            [ShowInInspector]
            public Step prev, next;

            public Step(int index, TimelineStep step, Step prev, Step next)
            {
                this.index = index;
                this.step = step;
                this.prev = prev;
                this.next = next;
            }
        }

        public TimelineStep GetOrCreateStep(int index, bool isCurrent = false)
        {
            if(startHead == null)
            {
                startHead = currentHead = new(index, new(), null, null);
                return startHead.step;
            }

            if (existingSteps.ContainsKey(index))
            {
                return existingSteps[index];
            }
            
            Step current = startHead;
            while (current != null)
            {
                Step newNode = null;
                if (index < current.index)
                {
                    newNode = new(index, new(), current.prev, current);
                    if (current.prev != null) current.prev.next = newNode;
                    current.prev = newNode;
                }
                else if(current.next == null && index > current.index)
                {
                    newNode = new(index, new(), current.prev, null);
                    current.next = newNode;
                }
                if(newNode != null)
                {
                    if (isCurrent) currentHead = newNode;
                    existingSteps.Add(index, newNode.step);
                    return newNode.step;
                }
                current = current.next;
            }
            return null;
        }

        public void RemoveStep(TimelineStep step)
        {
            Step current = startHead;
            while (current != null)
            {
                if (current.step.Equals(step))
                {
                    if (current == startHead)
                    {
                        startHead = current.next;
                    }
                    if (current == currentHead)
                    {
                        currentHead = startHead;
                    }
                    if (current.prev != null) current.prev.next = current.next;
                    if (current.next != null) current.next.prev = current.prev;
                }
                current = current.next;
            }
        }

        public void RemoveStep(int index)
        {
            Step current = startHead;
            while (current != null)
            {
                if (current.index == index)
                {
                    if (current == startHead)
                    {
                        startHead = current.next;
                    }
                    if (current == currentHead)
                    {
                        currentHead = startHead;
                    }
                    if (current.prev != null) current.prev.next = current.next;
                    if (current.next != null) current.next.prev = current.prev;
                }
                current = current.next;
            }
        }

        public void AddTimelineEvent(TimelineEvent timelineEvent, int stepIndex)
        {
            GetOrCreateStep(stepIndex).events.Add(timelineEvent);
        }

        public void RemoveTimelineEvent(TimelineEvent timelineEvent, int stepIndex)
        {
            GetOrCreateStep(stepIndex).events.Remove(timelineEvent);
        }

        public IEnumerator<TimelineStep> GetEnumerator()
        {
            List<TimelineStep> items = new();
            Step current = startHead;
            while (current.next != null)
            {
                items.Add(current.step);
                current = current.next;
            }
            return items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    [Serializable]
    public class TimelineStep
    {
        public List<TimelineEvent> events = new();

        public void DoEvents(int dir)
        {
            foreach (TimelineEvent te in events.ToArray())
            {
                te.action?.Invoke();
            }
        }
    }

    public List<Timeline> timelines = new();
    public Timeline CurrentTimeline => timelines[0];
    
    public void SaveStepState(Action previousState, Action newState, TimelineEventType eventType)
    {
        CurrentTimeline.AddTimelineEvent(new(previousState, eventType), 0);
        CurrentTimeline.AddTimelineEvent(new(newState, eventType), 1);
    }

    [Button()]
    public void NextTurn()
    {
        CurrentTimeline.CurrentIndex++;
    }

    /// <summary>
    /// Updates the time position of the next turn of the binding object
    /// </summary>
    /*public void UpdateInitiative(Entity binding, float speed)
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

    private void AddSortedInitativeSpot()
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
    }*/
}

[Serializable]
public class TimelineEvent
{
    public int order;
    public TimelineEventType eventType;
    public Action action;

    public TimelineEvent(Action action, TimelineEventType eventType, int order = 0)
    {
        this.order = order;
        this.eventType = eventType;
        this.action = action;
    }
}

public enum TimelineEventType
{
    Generic, StatChange, Decision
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