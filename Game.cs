using System.ComponentModel;
using System.Runtime.CompilerServices;

public class Game : INotifyPropertyChanged
{
    private string _name;
    private bool _isPurchased;

    public string Name
    {
        get => _name;
        set
        {
            _name = value;
            OnPropertyChanged();
        }
    }

    public bool IsPurchased
    {
        get => _isPurchased;
        set
        {
            _isPurchased = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
