using System.Windows;

namespace DesktopPet;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        // TODO: 注册 DI 容器，初始化核心服务
    }
}
