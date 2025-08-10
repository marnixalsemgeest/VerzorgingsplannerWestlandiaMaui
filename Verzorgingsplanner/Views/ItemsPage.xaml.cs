using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Controls.Xaml;

using verzorgingsgravenzande.Models;
using verzorgingsgravenzande.Views;
using verzorgingsgravenzande.ViewModels;
using verzorgingsgravenzande.Interfaces;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace verzorgingsgravenzande.Views
{
    // Learn more about making custom code visible in the Xamarin.Forms previewer
    // by visiting https://aka.ms/xamarinforms-previewer
    [DesignTimeVisible(false)]
    [QueryProperty("Parameter", "Parameter")]
    public partial class ItemsPage : ContentPage
    {
        ItemsViewModel viewModel;

        public ItemsPage()
        {
            InitializeComponent();

            BindingContext = viewModel = new ItemsViewModel();
            MessagingCenter.Instance.Subscribe<IRefresher>(this, "Repaint", DoIt);
        }
        
        private void DoIt(IRefresher obj)
        {
            ForceLayout();
        }
        async void OnItemSelected(object sender, SelectedItemChangedEventArgs args)
        {
            var item = args.SelectedItem as Item;
            if (item == null || !item.CanSelect)
                return;
            
            await Navigation.PushModalAsync(new NavigationPage(new ItemDetailPage(new ItemDetailViewModel(viewModel.Tafel, item),this)));

            // Manually deselect item.
            ItemsListView.SelectedItem = null;
        }

        async void AddItem_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushModalAsync(new NavigationPage(new NewItemPage() { TheParent = this}));
        }

        protected override void OnAppearing()
        {
            if (App.Current is VerzorgingApplication app)
            {
                viewModel.Parameter = app.NavigationParamter;
                app.NavigationParamter = String.Empty;
            }

            base.OnAppearing();
            viewModel.OnAppearing();

            if (viewModel.Items.Count == 0)
            {
                viewModel.LoadItemsCommand.Execute(null);
                if (viewModel.Tafel == 1)
                {
                    MessagingCenter.Instance.Send<BaseViewModel, int>(viewModel, "RefreshTable", 2);
                    MessagingCenter.Instance.Send<BaseViewModel, int>(viewModel, "RefreshTable", 3);
                }
                else if (viewModel.Tafel == 2)
                {
                    MessagingCenter.Instance.Send<BaseViewModel, int>(viewModel, "RefreshTable", 1);
                    MessagingCenter.Instance.Send<BaseViewModel, int>(viewModel, "RefreshTable", 3);
                }
                else
                {
                    MessagingCenter.Instance.Send<BaseViewModel, int>(viewModel, "RefreshTable", 1);
                    MessagingCenter.Instance.Send<BaseViewModel, int>(viewModel, "RefreshTable", 2);
                }
            }
            
        }
    }
}