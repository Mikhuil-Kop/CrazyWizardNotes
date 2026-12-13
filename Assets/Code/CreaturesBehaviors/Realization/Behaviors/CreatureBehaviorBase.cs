using CrazyWizardNotes.CreaturesBehaviors.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CrazyWizardNotes.CreaturesBehaviors.Realization
{
    /// <summary>
    /// Базовый класс поведения существа, работающий по принципу Метода Анализа Иерархий.
    /// </summary>
    /// <remarks>На данный момент я не уверен, что деление HumanBehavior на подклассы является оптимальным решением.</remarks>
    public abstract class CreatureBehaviorBase : ICreatureBehavior, IDisposable
    {
        private List<ICreatureChoiceProvider> ChoicesProviders { get; set; }

        public ICreatureChoiceInfo GetNewTask(GetNewTaskParams param)
        {
            OnNewChoice();

            ChoicesProviders ??= GetChoiceProviders().ToList();

            var maxValue = float.MinValue;
            ICreatureChoiceInfo maxChoice = null;

            if (param.PreviousChoice != null)
            {
                maxValue = ValueToFloat(param.PreviousChoice.GetChoiceValue()) * 1.2f; // 1.2f - статус кво. Существа предпочитают не менять текущую задачу.
            }

            foreach (var choice in ChoicesProviders.SelectMany(x => x.GetChoices()))
            {
                var floatValue = ValueToFloat(choice.GetChoiceValue());

                if (floatValue > maxValue)
                {
                    maxValue = floatValue;
                    maxChoice = choice;
                }
            }

            return maxChoice;
        }

        protected abstract void OnNewChoice();
        protected abstract IEnumerable<ICreatureChoiceProvider> GetChoiceProviders();
        protected abstract float ValueToFloat(ChoiceValue choice);

        public void Dispose()
        {
            ChoicesProviders?.DisposeAll();
            ChoicesProviders?.Clear();
        }
    }
}
