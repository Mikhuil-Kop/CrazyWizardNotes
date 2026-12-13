using UNet.Core.Abstractions;

namespace CrazyWizardNotes.Creatures.Abstractions
{
    public interface ICanTalk
    {
        public event OnTalkHeardEventHandler OnTalkHeard;
        public event OnTalkSaidEventHandler OnTalkSaid;
        public void StartTalk(IActor target, TalkSentence sentence);
    }

    public delegate void OnTalkHeardEventHandler(IActor talker, TalkSentence sentence);
    public delegate void OnTalkSaidEventHandler(TalkSentence sentence);
}
