using CrazyWizardNotes.Creatures.Abstractions;
using System;
using UNet.Core.Abstractions;

namespace CrazyWizardNotes.Creatures.Realization
{
    public sealed partial class Creature : ICanTalk, ICanListen
    {
        #region Поля

        private IActor TalkActorTarget { get; set; }
        private TalkSentence TalkSentenceTarget { get; set; }
        public event OnTalkHeardEventHandler OnTalkHeard;
        public event OnTalkSaidEventHandler OnTalkSaid;

        #endregion

        #region Реализация

        private void InitializeTalk()
        {
            HasAnimationEvents.OnAnimationEvent += (x) =>
            {
                if (x == "Talk_Completed")
                {
                    CompleteTalk();
                }
            };

            SoundReceiver.OnSoundRecieved += (sound) =>
            {
                var sentence = CreatureLanguageService.Translate(sound.Sound);

                if (sentence != null)
                {
                    // TODO: доделать Actor-а
                    OnTalkHeard?.Invoke(null, sentence);
                }
            };
        }

        // IActor target на данный момент не используется. Задел на будущее.
        public void StartTalk(IActor target, TalkSentence sentence)
        {
            if (IsBusy)
            {
                return;
            }

            UnityEngine.Debug.Log("StartTalk");

            TalkActorTarget = target;
            TalkSentenceTarget = sentence ?? throw new ArgumentNullException(nameof(sentence));

            CreatureVisualizer.StartAnimation("Talk");
        }

        private void CompleteTalk()
        {
            if (TalkSentenceTarget == null)
            {
                return;
            }

            UnityEngine.Debug.Log("CompleteTalk");

            var sentence = TalkSentenceTarget;

            TalkActorTarget = null;
            TalkSentenceTarget = null;

            var text = CreatureLanguageService.Translate(sentence);

            SoundService.MakeSound(SoundSource, text, 1f);

            OnTalkSaid?.Invoke(sentence);
        }

        public void StartListen()
        {
            if (IsBusy)
            {
                return;
            }

            UnityEngine.Debug.Log("StartListen");

            CreatureVisualizer.StartAnimation("Listen");
        }

        #endregion
    }
}