using System.Windows;
using DesktopPet.Core.Services;
using DesktopPet.Core.Services.Interfaces;
using DesktopPet.Rendering.Pixel;
using DesktopPet.ViewModels;

namespace DesktopPet;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var moodService = new MoodService();
        var behaviorService = new BehaviorService();
        var interactionService = new InteractionService();
        var evolutionService = new EvolutionService();
        var renderEngine = new PixelRenderEngine();

        var viewModel = new PetViewModel(
            moodService, behaviorService, interactionService, evolutionService, renderEngine);

        var mainWindow = new MainWindow(viewModel);
        mainWindow.Show();

        viewModel.Start();
    }
}
