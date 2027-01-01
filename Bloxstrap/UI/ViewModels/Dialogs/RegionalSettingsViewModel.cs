using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

using CommunityToolkit.Mvvm.Input;

namespace Bloxstrap.UI.ViewModels.Dialogs
{
    internal class RegionalSettingsViewModel
    {
        public event EventHandler? CloseRequestEvent;

        public ICommand SetRegionalSettingsCommand => new RelayCommand(SetRegionalSettings);

        public static List<string> ClientDistributions => Distributions.GetDistributions();

        public string SelectedDistribution { get; set; } = Distributions.ClientDistributions[App.Settings.Prop.DistributorType];

        private void SetRegionalSettings()
        {
            DistributorType distributor = Distributions.GetDistributionFromName(SelectedDistribution);
            Distributions.Set(distributor);

            CloseRequestEvent?.Invoke(this, new());
        }
    }
}
