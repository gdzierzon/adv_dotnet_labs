namespace AttributesLib;

[AttributeUsage(AttributeTargets.Class)]
public sealed class FormDescriptionAttribute : Attribute
{
    public string Description { get; }

    public FormDescriptionAttribute(string description)
    {
        Description = description;
    }
}
