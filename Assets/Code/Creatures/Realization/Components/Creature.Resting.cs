using CrazyWizardNotes.Creatures.Abstractions;
using System;

namespace CrazyWizardNotes.Creatures.Realization
{
    public sealed partial class Creature : ICanRest
    {
        #region Поля

        public float RestEnergy { get; private set; }
        public float RestEnergyFade { get; private set; }
        public float RestEnergyRegain { get; private set; }


        private bool IsResting { get; set; }
        private float TargetSleepTime { get; set; }
        private float CompleteRestTime { get; set; }
        public event OnRestStartedEventHandler OnRestStarted;
        public event OnRestUpdatedEventHandler OnRestUpdated;
        public event OnRestEndedEventHandler OnRestEnded;

        #endregion

        #region Реализация

        private void InitializeRest()
        {
            RestEnergy = 1f;
            RestEnergyFade = 1 / 30f;
            RestEnergyRegain = 1 / 10f;
        }

        public void StartRest(float maxRestTime)
        {
            if (IsBusy)
            {
                return;
            }

            if (IsResting)
            {
                return;
            }

            UnityEngine.Debug.Log("StartRest");

            IsResting = true;
            TargetSleepTime = maxRestTime;
            CompleteRestTime = 0f;

            OnRestStarted?.Invoke(Actor);
        }

        public void EndRest()
        {
            if (!IsResting)
            {
                return;
            }

            UnityEngine.Debug.Log("CompleteRest");

            var completeRestTime = CompleteRestTime;

            IsResting = false;
            TargetSleepTime = -1f;
            CompleteRestTime = 0f;

            OnRestEnded?.Invoke(Actor, completeRestTime);
        }

        private void OnUpdateRest(float deltaTime)
        {
            if (IsResting)
            {
                RestEnergy += deltaTime * RestEnergyRegain;
                CompleteRestTime += deltaTime;

                CreatureVisualizer.NotifyRest();

                OnRestUpdated?.Invoke(Actor, deltaTime);
            }
            else
            {
                RestEnergy -= deltaTime * RestEnergyFade;
            }

            RestEnergy = Math.Clamp(RestEnergy, 0f, 1f);

            if (TargetSleepTime > 0f || RestEnergy > 0.9f)
            {
                TargetSleepTime -= deltaTime;

                if (TargetSleepTime <= 0f)
                {
                    EndRest();
                }
            }
        }

        #endregion
    }
}