namespace CrazyWizardNotes.Creatures.Abstractions
{
    // Сейчас для тестов система диалогов будет очень примитивной.
    public class TalkSentence
    {
        public TalkSentenceType Type { get; set; }
        public bool Shout { get; set; }
        public bool Whine { get; set; }
    }
}
