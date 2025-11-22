using CommunityToolkit.Mvvm.Input;
using GalleryAvalonia.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GalleryAvalonia.ViewModels
{
    public class GalleryViewModel : ViewModelBase
    {
        private GalleryModel _model;
        private int _currentPaintingNumber;

        public ObservableCollection<GalleryPainting> GalleryPaintings { get; private set; }

        private bool NotFirst
        {
            get => _currentPaintingNumber != 1;
        }
        private bool NotLast
        {
            get => _currentPaintingNumber != _model.GetNumberOfPainting();
        }

        public RelayCommand PreviousCommand { get; private set; }
        public RelayCommand NextCommand { get; private set; }

        public int PaintingNumber
        {
            get => _currentPaintingNumber;
            set
            {
                if (_currentPaintingNumber != value)
                {
                    _currentPaintingNumber = value;
                    OnPropertyChanged(nameof(PaintingNumber));
                }
            }
        }

        public GalleryViewModel(GalleryModel model)
        {
            _model = model;
            GalleryPaintings = new ObservableCollection<GalleryPainting>();
            GalleryPainting firstPainting = _model.GetPainting(0);
            GalleryPaintings.Add(firstPainting);
            _currentPaintingNumber = 1;
            PreviousCommand = new RelayCommand(_model.PrevPainting, () => NotFirst);
            NextCommand = new RelayCommand(_model.NextPainting, () => NotLast);
            _model.PaintingChanged += OnPaintingChange;
        }

        private void OnPaintingChange(object sender, GalleryEventArgs e)
        {
            _currentPaintingNumber = e.PaintingNumber + 1;
            GalleryPaintings.Clear();
            GalleryPaintings.Add(e.gPainting);

            NextCommand.NotifyCanExecuteChanged();
            PreviousCommand.NotifyCanExecuteChanged();

            OnPropertyChanged(nameof(NotFirst));
            OnPropertyChanged(nameof(NotLast));
            OnPropertyChanged(nameof(PaintingNumber));
        }
    }
}
