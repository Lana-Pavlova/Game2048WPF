using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace Game2048WPF
{
    public class Tile : INotifyPropertyChanged
    {
        private int _value;

        public int Value
        {
            get => _value;
            set
            {
                if (_value != value)
                {
                    _value = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(TextColor));
                }
            }
        }

        public Brush TextColor
        {
            get
            {
                var color = Value <= 4 ? Color.FromRgb(119, 110, 101) : Color.FromRgb(255, 255, 255);
                return new SolidColorBrush(color);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
