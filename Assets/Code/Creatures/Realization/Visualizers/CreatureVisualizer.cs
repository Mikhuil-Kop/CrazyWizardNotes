using System;
using UNet;
using UnityEngine;

namespace CrazyWizardNotes.Creatures.Realization
{
    public class CreatureVisualizer : MonoBehaviour, ICreatureVisualizer
    {
        private static readonly int WalkHash = Animator.StringToHash("Walk");
        private static readonly int RestHash = Animator.StringToHash("Rest");
        private static readonly int RotationFHash = Animator.StringToHash("RotationF");
        public Animator Animator;
        private float WalkTimer = 0f;
        private bool Walk = false;
        private float RestTimer = 0f;
        private bool Rest = false;


        [Obsolete("Я не уверен, что такой метод анимации сейчас хороший. Лучше сделать через триггеры, но анимаций пока слишком много, чтобы для каждой городить триггеры.")]
        public void StartAnimation(string animationName)
        {
            Animator.Play("Human_Base_" + animationName);
        }

        // TODO: ИИ.
        public void SetAngle(Vector2D dest)
        {
            Vector2 destination = dest;

            // Нулевой вектор — ничего не меняем (или задайте значение по умолчанию)
            if (destination.sqrMagnitude < 1e-6f) return;

            int index;

            if (Mathf.Abs(destination.x) >= Mathf.Abs(destination.y))
            {
                // Горизонталь доминирует
                index = destination.x >= 0f ? 3 : 1; // вправо : влево
            }
            else
            {
                // Вертикаль доминирует
                index = destination.y >= 0f ? 2 : 0; // вверх : вниз
            }

            Animator.SetFloat(RotationFHash, index / 3f);
        }

        public void NotifyWalk()
        {
            Walk = true;
            WalkTimer = 1.5f;

            Animator.SetBool(WalkHash, true);
        }

        public void NotifyRest()
        {
            Rest = true;
            RestTimer = 1.5f;

            Animator.SetBool(RestHash, true);
        }

        private void Update()
        {
            if (Walk)
            {
                WalkTimer -= Time.deltaTime;

                if (WalkTimer <= 0f)
                {
                    Walk = false;
                    Animator.SetBool(WalkHash, false);
                }
            }

            if (Rest)
            {
                RestTimer -= Time.deltaTime;

                if (RestTimer <= 0f)
                {
                    Rest = false;
                    Animator.SetBool(RestHash, false);
                }
            }
        }
    }
}