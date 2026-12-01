using CrazyWizardNotes.Creatures.Abstractions;
using System.Collections.Generic;
using UnityEngine;

namespace CrazyWizardNotes.Creatures.Realization
{
    // Самая простая реализация.
    public class CreatureLanguageService : ICreatureLanguageService
    {
        public string Translate(TalkSentence sentence)
        {
            return JsonUtility.ToJson(sentence);
        }

        public TalkSentence Translate(string sentence)
        {
            return JsonUtility.FromJson<TalkSentence>(sentence);
        }

        public IReadOnlyCollection<string> GetSentenceImages(string sentence)
        {
            var talkSentence = Translate(sentence);

            var result = talkSentence.Type switch
            {
                //TalkSentenceType.A => "Image1",
                //TalkSentenceType.B => "Image2",
                _ => "Image3"
            };

            return new string[] { result };
        }
    }
}