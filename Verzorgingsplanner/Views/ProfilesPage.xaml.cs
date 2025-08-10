using System;
using System.Collections.Generic;
using verzorgingsgravenzande.Models;
using verzorgingsgravenzande.ViewModels;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace verzorgingsgravenzande.Views
{
    public partial class ProfilesPage : ContentPage
    {
        public ProfilesPage()
        {
            InitializeComponent();
            BindingContext = new ProfilesViewModel();

        }

        protected override void OnAppearing()
        {
            var v = BindingContext as ProfilesViewModel;
            if (v != null)
            {
                v.LoadItemsCommand.Execute(null);
                v.OnAppearing();
            }
            base.OnAppearing();
        }

        async void OnItemSelected(object sender, SelectedItemChangedEventArgs args)
        {
            var item = args.SelectedItem as Profiel;
            var v = BindingContext as ProfilesViewModel;
            v.CurrentProfileName = item.UserName;
            v.IsEditVisible = true;
            //await Navigation.PushAsync(new ItemDetailPage(new ItemDetailViewModel(viewModel.Tafel, item)));

            // Manually deselect item.
        }
    }
}
