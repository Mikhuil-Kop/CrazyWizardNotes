using CrazyWizardNotes.CreaturesBehaviors.Abstractions;
using System;
using UNet.Core.Abstractions;

namespace CrazyWizardNotes.CreaturesBehaviors.Realization
{
    public class CreatureBehaviorHandler : IHandlesStart, IHandlesUpdate, IHandlesFixedUpdate, IHandlesDestroy, IDisposable
    {
        private IAsyncJobService AsyncJobService { get; }
        private ICreatureBehavior CreatureBehavior { get; set; }
        private ICreatureChoiceInfo CurrentChoiceInfo { get; set; }
        private ICreatureChoiceTask CurrentChoiceTask { get; set; }
        private IRegistredJob Job { get; set; }

        public CreatureBehaviorHandler(IAsyncJobService asyncJobService, ICreatureBehavior creatureBehavior)
        {
            AsyncJobService = asyncJobService;
            CreatureBehavior = creatureBehavior;
        }

        public virtual void OnStart()
        {
            Job = AsyncJobService.Register(OnRareUpdate, 1f);

            Job = AsyncJobService.Register(new AsyncJobParams()
            {
                NormalTask = OnRareUpdate,
                RepeatTime = 1f,
                InitialDelay = 1f * UnityEngine.Random.value, // Нужно равномерно распределять множество задач.
                WaitType = AsyncJobWaitType.None,
            });
        }

        public void OnRareUpdate()
        {
            var newTask = CreatureBehavior.GetNewTask(new()
            {
                PreviousChoice = CurrentChoiceInfo,
            });

            if (newTask != null)
            {
                CurrentChoiceTask?.OnTaskEnd();
                CurrentChoiceInfo = newTask;
                CurrentChoiceTask = newTask.GetChoiceTask();
                CurrentChoiceTask.OnTaskStart();
            }
        }

        public virtual void OnUpdate(float deltaTime)
        {
            CheckCompleted();
            CurrentChoiceTask?.OnTaskUpdate(deltaTime);
            CheckCompleted();
        }

        public virtual void OnFixedUpdate(float deltaTime)
        {
            CheckCompleted();
            CurrentChoiceTask?.OnTaskFixedUpdate(deltaTime);
            CheckCompleted();
        }

        public virtual void OnDestroy()
        {
            Job?.Cancel();
        }

        public virtual void Dispose()
        {
            Job?.Dispose();
            CurrentChoiceTask?.OnTaskEnd();
        }

        private void CheckCompleted()
        {
            if (CurrentChoiceTask != null && CurrentChoiceTask.IsCompleted)
            {
                CurrentChoiceTask.OnTaskEnd();
                CurrentChoiceTask = null;
                CurrentChoiceInfo = null;
            }
        }
    }
}