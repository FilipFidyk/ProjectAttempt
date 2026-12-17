using ProjectAttempt.Models;
using ProjectAttempt.Stores;

namespace ProjectAttempt.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public MainWindowViewModel(NodeCatalogueStore ncs)
    {
        var circuit = new Circuit();
        ComponentPanelViewModel = new(ncs);
        EditorViewModel = new(ncs, circuit);
    }
    public ComponentPanelViewModel ComponentPanelViewModel { get; }
    public EditorViewModel EditorViewModel { get; }
}
