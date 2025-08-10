using System;
using System.ComponentModel;
using System.IO;
using verzorgingsgravenzande.ViewModels;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific;
using verzorgingsgravenzande.Controls;
using Microsoft.Maui.Controls.PlatformConfiguration;
using verzorgingsgravenzande.Interfaces;
using System.Linq;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace verzorgingsgravenzande.Views
{
    // Learn more about making custom code visible in the Xamarin.Forms previewer
    // by visiting https://aka.ms/xamarinforms-previewer
    [DesignTimeVisible(false)]
    public partial class MainPage
    {
        private MainPageViewModel viewModel;

        public void UpdatePageFromSettings()
        {
            MessagingCenter.Instance.Subscribe<IRefresher>(this, "Repaint", DoIt);
            var theApp = App.Current as VerzorgingApplication;
            if (theApp != null)
            {
                var tables = theApp.UserData.Tables;
                var table1Name = "Tafel 1";
                var table2Name = "Tafel 2";
                var table3Name = "Jeugd";
                try
                {
                    if (theApp.TableSettings != null && theApp.TableSettings.Tables != null && theApp.TableSettings.Tables.Count > 0)
                    {
                        table1Name = theApp.TableSettings.Tables.FirstOrDefault(t => t.TableNr.Equals(1))?.TableName;
                        table2Name = theApp.TableSettings.Tables.FirstOrDefault(t => t.TableNr.Equals(2))?.TableName;
                        table3Name = theApp.TableSettings.Tables.FirstOrDefault(t => t.TableNr.Equals(3))?.TableName;
                    }
                }
                catch (Exception)
                {

                }
                foreach (var item in myTabbedPage.Children)
                {
                    if (item.AutomationId.Equals("t1"))
                    {
                        item.Title = table1Name;
                    }
                    else if (item.AutomationId.Equals("t2"))
                    {
                        item.Title = table2Name;
                    }
                    else if (item.AutomationId.Equals("t3"))
                    {
                        item.Title = table3Name;
                    }
                }

            }
        }
        public MainPage()
        {
            InitializeComponent();
            BindingContext = viewModel = new MainPageViewModel();
            // check if user credentials are present.
            // On<Xamarin.Forms.PlatformConfiguration.Android>).SetToolbarPlacement(ToolbarPlacement.Bottom);

            //On<Android>().SetBarItemColor(Color.Gray);           // Unselected image+text color
            //On<Android>().SetBarSelectedItemColor(Color.White); // Selected image+text color
            //Tafel1.IconImageSource = new SvgImageSource(ImageSource.FromResource("verzorgingsgravenzande.Assets.calendar.svg"), 0, 0, true);
            MessagingCenter.Instance.Subscribe<IRefresher>(this, "Repaint", DoIt);
            var theApp = App.Current as VerzorgingApplication;
            if (theApp != null)
            {
                var tables = theApp.UserData.Tables;
                var table1Name = "Tafel 1";
                var table2Name = "Tafel 2";
                var table3Name = "Jeugd";
                try
                {
                    if (theApp.TableSettings != null && theApp.TableSettings.Tables != null && theApp.TableSettings.Tables.Count > 0)
                    {
                        table1Name = theApp.TableSettings.Tables.FirstOrDefault(t => t.TableNr.Equals(1))?.TableName;
                        table2Name = theApp.TableSettings.Tables.FirstOrDefault(t => t.TableNr.Equals(2))?.TableName;
                        table3Name = theApp.TableSettings.Tables.FirstOrDefault(t => t.TableNr.Equals(3))?.TableName;
                    }
                }
                catch (Exception)
                {

                }
                myTabbedPage.Children[0].Title = table1Name;
                myTabbedPage.Children[1].Title = table2Name;
                myTabbedPage.Children[2].Title = table3Name;

                if (!tables.Contains(1) && !tables.Contains(2))
                {
                    myTabbedPage.Children.RemoveAt(0);
                    myTabbedPage.Children.RemoveAt(0);
                    //Tafel1.IsVisible = false;
                }
                else if (!tables.Contains(2))
                {
                    myTabbedPage.Children.RemoveAt(1);
                }
                if (!tables.Contains(3))
                {
                    myTabbedPage.Children.RemoveAt(2);
                }
            }
        }


        private void DoIt(IRefresher obj)
        {
            ForceLayout();
            // OnCurrentPageChanged();
            // TODO: refresh logic for dark mode change



            //Page[] currentChildren = new Page[5];
            //var list = myTabbedPage.Children.ToList();
            //list.CopyTo(currentChildren);

            //myTabbedPage.Children.Clear();

            //var nav = new ItemsPage();
            //nav.IconImageSource = currentChildren.FirstOrDefault().IconImageSource;
            //nav.Title = currentChildren.FirstOrDefault().Title;
            //myTabbedPage.Children.Add(nav);

            //nav = new ItemsPage();
            //nav.IconImageSource = currentChildren[1].IconImageSource;
            //nav.Title = currentChildren[1].Title;
            //myTabbedPage.Children.Add(nav);

            //var nav2 = new NavigationPage(new LoginPage());
            //nav2.IconImageSource = currentChildren[2].IconImageSource;
            //nav2.Title = currentChildren[2].Title;
            //myTabbedPage.Children.Add(nav2);

            //var about = new NavigationPage(new AboutPage());
            //about.IconImageSource = currentChildren[3].IconImageSource;
            //about.Title = currentChildren[3].Title;
            //myTabbedPage.Children.Add(about);
            //shell_section.Items.Add(new ShellContent() { Content = new ItemsPage() });
            //myTabbedPage.item.Add(shell_section);

        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            viewModel.OnAppearing();

        }

        protected override void OnCurrentPageChanged()
        {
            base.OnCurrentPageChanged();
            var page = CurrentPage as ItemsPage;
            if (page != null)
            {
                var vm = page.BindingContext as ItemsViewModel;
                if (vm != null)
                {
                    vm.Tafel = page.Title.Contains("1") ? 1 : (page.Title.Contains("2") ? 2 : 3);
                    vm.Title = page.Title;
                }
            }
            else
            {

                if (CurrentPage is NavigationPage loginPage)
                {
                    var vm2 = loginPage.CurrentPage.BindingContext as LoginViewModel;
                    if (vm2 != null)
                    {
                        vm2.IsLogoffVisible = true;
                        vm2.IsLogonVisible = false;
                    }
                }

            }
        }

        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();

        }


    }
}