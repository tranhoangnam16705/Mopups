#nullable enable
//using Demo.Pages;
using SampleMaui.CSharpMarkup;

[assembly: XamlCompilation(XamlCompilationOptions.Skip)]
namespace SampleMaui;

public partial class App : Application
{
    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new NavigationPage(new MainPage()));
    }
}
