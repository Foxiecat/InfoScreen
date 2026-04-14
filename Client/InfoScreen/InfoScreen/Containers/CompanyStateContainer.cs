using InfoScreen.Models;

namespace InfoScreen.Containers;

public class CompanyStateContainer
{
    public Company? Value { get; set; }
    public List<Company> Values { get; set; } = [];
    public bool LoadError { get; set; } = false;
    public event Action? onChanged;

    public void SetValue(Company value)
    {
        Value = value;
        onChanged?.Invoke();
    }

    public void SetList(List<Company> values)
    {
        Values = values;
        onChanged?.Invoke();
    }

    private void NotifyChanged() => onChanged?.Invoke();
}