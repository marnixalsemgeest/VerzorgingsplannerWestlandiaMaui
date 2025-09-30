using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Markup;
using DotNet.Meteor.HotReload.Plugin;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.LifecycleEvents;
using Plugin.Firebase.CloudMessaging;
using Plugin.Firebase.Core;
#if ANDROID
using Plugin.Firebase.Core.Platforms.Android;
#elif IOS
	using Plugin.Firebase.Core.Platforms.iOS;
#endif

using SkiaSharp.Views.Maui.Controls.Hosting;
using verzorgingsgravenzande;

namespace Verzorgingsplanner;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
				.UseMauiApp<App>()
			 	.UseMauiCommunityToolkit()
 				.UseMauiCommunityToolkitMarkup()
				.UseSkiaSharp()
				.RegisterFirebaseServices()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
				fonts.AddFont("SF-Pro-Text-Regular.otf", "SFSymbol");
			});

#if DEBUG
		builder.EnableHotReload();
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
	private static MauiAppBuilder RegisterFirebaseServices(this MauiAppBuilder builder)
	{
		builder.ConfigureLifecycleEvents(events =>
		{
#if IOS
			events.AddiOS(iOS => iOS.WillFinishLaunching((app, launchOptions) =>
			{
				try
				{
					CrossFirebase.Initialize();
					Console.WriteLine("Firebase initialized successfully");
				}
				catch (Exception ex)
				{
					Console.WriteLine($"Firebase initialization failed: {ex.Message}");
					// Continue without Firebase rather than crashing
				}
				return false;
			}));
#elif ANDROID
			events.AddAndroid(android => android.OnCreate((activity, bundle) =>
			{
				try
				{
					CrossFirebase.Initialize(activity);
					Console.WriteLine("Firebase initialized successfully on Android");
				}
				catch (Exception ex)
				{
					Console.WriteLine($"Firebase initialization failed on Android: {ex.Message}");
					// Continue without Firebase rather than crashing
				}
			}));
#endif
		});

		// Register Firebase services with error handling
		try
		{
			builder.Services.AddSingleton(_ => CrossFirebaseCloudMessaging.Current);
		}
		catch (Exception ex)
		{
			Console.WriteLine($"Failed to register Firebase services: {ex.Message}");
		}
		
		return builder;
	}

}
