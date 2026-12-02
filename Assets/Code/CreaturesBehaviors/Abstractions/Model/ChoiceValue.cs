namespace CrazyWizardNotes.CreaturesBehaviors.Abstractions
{
    public struct ChoiceValue
    {
        public ChoiceNeeds[] NeedsValues { get; set; }

        public static implicit operator ChoiceValue(ChoiceNeeds d) => new() { NeedsValues = new[] { d } };
    }
}
