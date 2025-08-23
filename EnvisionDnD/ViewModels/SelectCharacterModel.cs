using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace EnvisionDnD.ViewModels
{
    public class SelectCharacterViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<CharacterCardVM> Characters { get; } = new();

        public SelectCharacterViewModel()
        {
            // Seed with sample data. Replace with DB wiring later.
            Characters.Add(new CharacterCardVM
            {
                Name = "Riven",
                Level = 3,
                Campaign = "Shards of Night",
                Race = "Eladrin",
                ClassName = "Rogue",
                SubclassName = "Thief"
            });

            Characters.Add(new CharacterCardVM
            {
                Name = "Lyra",
                Level = 5,
                Campaign = "Embers of Dawn",
                Race = "High Elf",
                ClassName = "Sorcerer",
                SubclassName = "Draconic"
            });

            Characters.Add(new CharacterCardVM
            {
                Name = "Thorin",
                Level = 4,
                Campaign = "Echoes of Iron",
                Race = "Dwarf",
                ClassName = "Fighter",
                SubclassName = "Battlemaster"
            });
        }

        public event PropertyChangedEventHandler PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class CharacterCardVM : INotifyPropertyChanged
    {
        string _name;
        int _level;
        string _campaign;
        string _race;
        string _className;
        string _subclassName;

        public string Name { get => _name; set { _name = value; OnPropertyChanged(); } }
        public int Level { get => _level; set { _level = value; OnPropertyChanged(); OnPropertyChanged(nameof(LevelText)); } }
        public string Campaign { get => _campaign; set { _campaign = value; OnPropertyChanged(); } }
        public string Race { get => _race; set { _race = value; OnPropertyChanged(); } }
        public string ClassName { get => _className; set { _className = value; OnPropertyChanged(); OnPropertyChanged(nameof(ClassAndSubclass)); } }
        public string SubclassName { get => _subclassName; set { _subclassName = value; OnPropertyChanged(); OnPropertyChanged(nameof(ClassAndSubclass)); } }

        public string LevelText => $"Level {Level}";
        public string ClassAndSubclass =>
            string.IsNullOrWhiteSpace(SubclassName) ? ClassName : $"{ClassName} · {SubclassName}";

        public event PropertyChangedEventHandler PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
