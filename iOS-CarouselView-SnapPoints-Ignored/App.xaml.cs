using Microsoft.Extensions.DependencyInjection;

namespace iOS_CarouselView_SnapPoints_Ignored;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}
}