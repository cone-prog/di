namespace TagsCloudVisualization.Modifiers;

public class LowerCaseModifier : IWordModifier
{
    public string Apply(string word)
    {
        return word.ToLower();
    }
}