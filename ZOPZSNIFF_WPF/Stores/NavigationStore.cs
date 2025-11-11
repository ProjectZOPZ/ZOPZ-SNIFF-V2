using ZOPZSNIFF_WPF.ViewModels;

namespace ZOPZSNIFF_WPF.Stores
{
    public class NavigationStore
    {
        private BaseViewModel? currentViewModel;
        public BaseViewModel? CurrentViewModel
        {
            get => currentViewModel;
            set
            {
                currentViewModel = value;
                CurrentViewModelChanged?.Invoke();
            }
        }

        public event Action? CurrentViewModelChanged;
    }
}


