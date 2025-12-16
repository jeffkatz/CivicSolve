using Foundation;

namespace CivicSolve;

[Register("AppDelegate")]
public class AppDelegate : MauiUIApplicationDelegate
{
	protected override MauiApp CreateMauiApp() => CivicSolve.MauiProgram.CreateMauiApp();
}
