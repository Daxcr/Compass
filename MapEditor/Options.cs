namespace Compass.MapEditor;

public class Option
{
    public required string Label;
    public object? Value;
    public bool Visible = true;
    public bool HasVisibilityToggle;
}

public class OptionGroup
{
    public required string ID;
    public List<Option> Options = new();
    public int SelectedIndex;
    public bool Searchable;

    public event Action<OptionGroup>? SelectionChanged;
    public event Action<OptionGroup>? OptionsChanged;

    public Option? Selected =>
        SelectedIndex >= 0 && SelectedIndex < Options.Count ? Options[SelectedIndex] : null;

    public void Select(int index)
    {
        if (index == SelectedIndex)
            return;

        SelectedIndex = index;
        SelectionChanged?.Invoke(this);
    }

    public void SetOptions(List<Option> options, int selectedIndex)
    {
        Options = options;
        SelectedIndex = selectedIndex;
        OptionsChanged?.Invoke(this);
        SelectionChanged?.Invoke(this);
    }
}
