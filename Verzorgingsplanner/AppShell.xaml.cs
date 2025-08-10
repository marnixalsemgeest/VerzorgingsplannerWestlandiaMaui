using System;
using System.Collections.Generic;
using verzorgingsgravenzande.ViewModels;
using verzorgingsgravenzande.Views;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;
using Microsoft.Maui.Devices.Sensors;

namespace verzorgingsgravenzande
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            //Routing.RegisterRoute(nameof(ItemDetailPage), typeof(ItemDetailPage));
            Routing.RegisterRoute(nameof(ItemsPage), typeof(ItemsPage));
            Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
            Routing.RegisterRoute(nameof(AboutPage), typeof(AboutPage));

            //Routing.RegisterRoute(nameof(StatusPage), typeof(StatusPage));

        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

        }

        protected override void OnNavigating(ShellNavigatingEventArgs args)
        {
            base.OnNavigating(args);

            if (args.Target.Location.OriginalString.ToLower().Contains("sen1") && !args.Target.Location.OriginalString.ToLower().Contains("?Parameter"))
            {
                if (App.Current is VerzorgingApplication app)
                {
                    app.NavigationParamter = "sen1";
                }
                //args.Target.Location.pa
                //args.Cancel();
                //GoToAsync($"//sen1?Parameter=sen1");
            }
            else if (args.Target.Location.OriginalString.ToLower().Contains("sen2") && !args.Target.Location.OriginalString.ToLower().Contains("?Parameter"))
            {
                if (App.Current is VerzorgingApplication app)
                {
                    app.NavigationParamter = "sen2";
                }
                //args.Cancel();
                //GoToAsync($"//sen2?Parameter=sen2");
            }
            else if (args.Target.Location.OriginalString.ToLower().Contains("jeugd") && !args.Target.Location.OriginalString.ToLower().Contains("?Parameter"))
            {
                if (App.Current is VerzorgingApplication app)
                {
                    app.NavigationParamter = "jeugd";
                }
                // args.Cancel();
                //GoToAsync($"//jeugd/jeugd?Parameter=jeugd");
            }
            else
            {


            }
        }

    }
}
