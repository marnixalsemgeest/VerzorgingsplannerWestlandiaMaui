using System;
using System.Windows.Input;
using verzorgingsgravenzande.Helpers;
using verzorgingsgravenzande.Services;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace verzorgingsgravenzande.ViewModels
{
    public class AboutViewModel : BaseViewModel
    {
        public AboutViewModel()
        {
            Title = "Over de App";

            OpenWebCommand = new Command(() => Launcher.Default.OpenAsync(new Uri($"{Settings.BaseUrl}")));
        }

        public ICommand OpenWebCommand { get; }
    }
}