using RG15.Client.Models;

namespace RG15.Client.Containers;

public class FirmaStateContainer
{
    public Firma? Value { get; set; }
    public List<Firma> Values { get; set; } = [];
    public bool LoadError { get; set; } = false;
    public event Action? onChanged;

    public void SetValue(Firma value)
    {
        Value = value;
        onChanged?.Invoke();
    }

    public void SetList(List<Firma> values)
    {
        Values = values;
        onChanged?.Invoke();
    }

    private void NotifyChanged() => onChanged?.Invoke();
}