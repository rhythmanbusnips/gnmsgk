// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using Prism.Mvvm;

namespace Financisto.Desktop.Wizards
{
    public abstract class WizardPageBaseVM : BindableBase
    {
        bool _isCurrentPage;

        public bool IsCurrentPage
        {
            get => _isCurrentPage;
            set
            {
                if (value == _isCurrentPage)
                    return;

                _isCurrentPage = value;
                RaisePropertyChanged(nameof(IsCurrentPage));
            }
        }

        public abstract string Title { get; }

        public abstract bool IsValid();
    }
}
