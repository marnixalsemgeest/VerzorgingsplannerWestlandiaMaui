using System;
using System.ComponentModel;
using Microsoft.Maui.Controls.Xaml;

using verzorgingsgravenzande.Models;
using verzorgingsgravenzande.ViewModels;
using Microsoft.Maui.Controls.PlatformConfiguration;
using Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace verzorgingsgravenzande.Views
{
    // Learn more about making custom code visible in the Xamarin.Forms previewer
    // by visiting https://aka.ms/xamarinforms-previewer
    [DesignTimeVisible(false)]
    public partial class ItemDetailPage : ContentPage
    {
        public ItemsPage TheParent { get => theParent; set => theParent = value; }

        ItemDetailViewModel viewModel;
        private ItemsPage theParent;

        public ItemDetailPage(ItemDetailViewModel viewModel,  ItemsPage parent,bool isModal = false)
        {
            InitializeComponent();
            On<iOS>().SetModalPresentationStyle(UIModalPresentationStyle.FormSheet);

            viewModel.Page = parent;
            //viewModel.AnimationView = animationView;
            BindingContext = this.viewModel = viewModel;
            /*
            ToolbarItems.Add(new ToolbarItem
            {
                IconImageSource = "delete.svg",
                Text = "Verwijder",
                Order = ToolbarItemOrder.Primary
            });
            ToolbarItems.Add(new ToolbarItem
            {
                IconImageSource = "save.svg",
                Text = "Opslaan",
                Order = ToolbarItemOrder.Primary
            });
            */

        }


        public ItemDetailPage()
        {
            InitializeComponent();

            var item = new Item
            {
                Text = "Item 1",
                Time = "This is an item description."
            };

            //viewModel = new ItemDetailViewModel(Table,item);
            BindingContext = viewModel;
            viewModel.Page = TheParent;
        }
    }
}