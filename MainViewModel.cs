using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

public class MainViewModel : INotifyPropertyChanged
{
    // Коллекции и свойства
    public ObservableCollection<Game> AllGames { get; } = new ObservableCollection<Game>();
    public ObservableCollection<Game> GamesView { get; } = new ObservableCollection<Game>();

    private Game _selectedGame;
    public Game SelectedGame
    {
        get => _selectedGame;
        set
        {
            _selectedGame = value;
            OnPropertyChanged();
        }
    }

    private string _newName;
    public string NewName
    {
        get => _newName;
        set
        {
            _newName = value;
            OnPropertyChanged();
        }
    }

    private bool _newStatus;
    public bool NewStatus
    {
        get => _newStatus;
        set
        {
            _newStatus = value;
            OnPropertyChanged();
        }
    }

    // Команды
    public ICommand AddCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand ChangeStatusCommand { get; }
    public ICommand SaveCommand { get; }

    // Фильтры
    private FilterType _currentFilter = FilterType.All;

    public enum FilterType
    {
        All,
        Purchased,
        NotPurchased
    }

    public MainViewModel()
    {
        // Инициализация команд
        AddCommand = new RelayCommand(AddGame);
        DeleteCommand = new RelayCommand(DeleteGame, () => SelectedGame != null);
        ChangeStatusCommand = new RelayCommand(ChangeStatus, () => SelectedGame != null);
        SaveCommand = new RelayCommand(SaveToFile);

        // Начальные данные
        LoadSampleData();
        ApplyFilter();
    }

    private void LoadSampleData()
    {
        AllGames.Add(new Game { Name = "Cyberpunk 2077", IsPurchased = true });
        AllGames.Add(new Game { Name = "The Witcher 3", IsPurchased = false });
        AllGames.Add(new Game { Name = "Elden Ring", IsPurchased = true });
    }

    private void ApplyFilter()
    {
        GamesView.Clear();

        foreach (var game in AllGames)
        {
            switch (_currentFilter)
            {
                case FilterType.All:
                    GamesView.Add(game);
                    break;
                case FilterType.Purchased when game.IsPurchased:
                    GamesView.Add(game);
                    break;
                case FilterType.NotPurchased when !game.IsPurchased:
                    GamesView.Add(game);
                    break;
            }
        }
    }

    private void AddGame(object parameter)
    {
        if (!string.IsNullOrWhiteSpace(NewName))
        {
            var newGame = new Game
            {
                Name = NewName,
                IsPurchased = NewStatus
            };

            AllGames.Add(newGame);
            ApplyFilter(); // Обновляем отображение с учётом фильтра

            // Очищаем поля ввода
            NewName = string.Empty;
            NewStatus = false;
        }
    }

    private void DeleteGame(object parameter)
    {
        if (SelectedGame != null)
        {
            AllGames.Remove(SelectedGame);
            ApplyFilter(); // Обновляем отображение
        }
    }

    private void ChangeStatus(object parameter)
    {
        if (SelectedGame != null)
        {
            SelectedGame.IsPurchased = !SelectedGame.IsPurchased;
            ApplyFilter(); // Перефильтруем, если нужно
        }
    }

    private void SaveToFile(object parameter)
    {
        try
        {
            using (var writer = new StreamWriter("games_library.txt"))
            {
                foreach (var game in AllGames)
                {
                    writer.WriteLine($"{game.Name} | {(game.IsPurchased ? "Куплена" : "Некупленная")}");
                }
            }
            MessageBox.Show("Данные успешно сохранены в файл games_library.txt", "Успех",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    public void SetFilter(FilterType filterType)
    {
        _currentFilter = filterType;
        ApplyFilter();
    }


    public event PropertyChangedEventHandler PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
