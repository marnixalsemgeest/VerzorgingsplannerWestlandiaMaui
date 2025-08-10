using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

using verzorgingsgravenzande.Models;
using verzorgingsgravenzande.Services;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace verzorgingsgravenzande.ViewModels
{
    public class BaseViewModel : INotifyPropertyChanged
    {

        public bool IsBusy { get; set; }
        
        public virtual void OnAppearing()
        {

        }

        public event PropertyChangedEventHandler PropertyChanged;

        public string Title { get; set; }
      
    }
}
