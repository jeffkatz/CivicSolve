using System;
using Microsoft.Maui;
using Microsoft.Maui.Hosting;

namespace CivicSolve;

class Program : MauiApplication
{
	protected override MauiApp CreateMauiApp() => CivicSolve.MauiProgram.CreateMauiApp();

	static void Main(string[] args)
	{
		var app = new Program();
		app.Run(args);
	}
}
