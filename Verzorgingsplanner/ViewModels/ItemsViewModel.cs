using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;

using verzorgingsgravenzande.Models;
using verzorgingsgravenzande.Views;
using verzorgingsgravenzande.Services;
using System.Linq;
using verzorgingsgravenzande.Helpers;
using System.Windows.Input;
using System.IO;
using System.Reflection;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;
using Microsoft.Maui.Networking;

namespace verzorgingsgravenzande.ViewModels
{
    public class ItemsViewModel : BaseViewModel
    {
        private bool _allowedToEdit;
        #region Properties
        public ImageSource PrevImageSource => ImageSource.FromStream(() => SvgIconLoader.GetStream("verzorgingsgravenzande.Assets.calendar.svg"));
        public int Tafel { get; internal set; }
        public string TheHeaderText { get; set; }
        public ObservableCollection<Item> Items { get; set; }
        public Command LoadItemsCommand { get; set; }
        public string Parameter { get; internal set; }

        public Assembly SvgAssembly => typeof(App).GetTypeInfo().Assembly;
        public string PrevSvgPath = "verzorgingsgravenzande.Assets.about.svg";
        private VerzorgingApplication _app;
        public ImageSource LogoIcon => ImageSource.FromStream(() => SvgIconLoader.GetStream("verzorgingsgravenzande.Assets.calendar.svg"));

        public string WarningText { get; set; }
        public bool IsWarningTextVisible { get; private set; }
        
        #endregion

        #region Constructor

        public ItemsViewModel()
        {

            _app = (App.Current as VerzorgingApplication);
            //Title = $"Massagetafel {Tafel}";
            //Tafel = Title.Contains("1") ? 1 : (Title.Contains("2") ? 2 : 3);

            Items = new ObservableCollection<Item>();
            //_app.CurrentDate = DateTime.Now;
            LoadItemsCommand = new Command(async () => {
                await ExecuteLoadItemsCommand(null);
                _app.FirstLoad = false;
            });

            MessagingCenter.Subscribe<BaseViewModel, int>(this, "RefreshTable", async (obj, table) =>
            {
                if (table == Tafel)
                {
                    //_app.CurrentDate = _app.CurrentDate.AddDays(-1);
                    await ExecuteLoadItemsCommand(null);
                }
            });

            MessagingCenter.Subscribe<NewItemPage, Item>(this, "AddItem", async (obj, item) =>
            {
                var newItem = item as Item;
                Items.Add(newItem);
            });

            TheHeaderText = "Aan het laden...";

            NextCommand = new Command(HandleNext);
            PreviousCommand = new Command(HandlePrevious);
            //_app.CurrentDate = DateTime.Now.Date.AddDays(-1);
        }
        #endregion

        public override void OnAppearing()
        {
            base.OnAppearing();
            //Tafel = Title.Contains("1") ? 1 : (Title.Contains("2") ? 2 : 3);
            //if (!_app.FirstLoad())
            //{
            //    await ExecuteLoadItemsCommand(null);
            //}
        }

        #region Commands

        public ICommand NextCommand { get; set; }
        public ICommand PreviousCommand { get; set; }
        public ICommand ItemTappedCommand { get; set; }

        private async void HandlePrevious(object obj)
        {
            _app.CurrentDate = _app.CurrentDate.AddDays(-1);
            await ExecuteLoadItemsCommand(true);
            MessagingCenter.Instance.Send<BaseViewModel,int>(this, "RefreshTable", Tafel == 1 ? 2 : 1);
            if (Tafel == 1)
            {
                MessagingCenter.Instance.Send<BaseViewModel, int>(this, "RefreshTable", 2);
                MessagingCenter.Instance.Send<BaseViewModel, int>(this, "RefreshTable", 3);
            }
            else if (Tafel == 2)
            {
                MessagingCenter.Instance.Send<BaseViewModel, int>(this, "RefreshTable", 1);
                MessagingCenter.Instance.Send<BaseViewModel, int>(this, "RefreshTable", 3);
            }
            else
            {
                MessagingCenter.Instance.Send<BaseViewModel, int>(this, "RefreshTable", 1);
                MessagingCenter.Instance.Send<BaseViewModel, int>(this, "RefreshTable", 2);
            }
        }

        private async void HandleNext(object obj)
        {
            //_app.CurrentDate = _app.CurrentDate.AddDays(1);
            await ExecuteLoadItemsCommand(false);
            MessagingCenter.Instance.Send<BaseViewModel,int>(this, "RefreshTable",Tafel == 1 ? 2 : 1);
        }

        private object GetResourceValue(string keyName)
        {
            // Search all dictionaries
            if (Application.Current.Resources.TryGetValue(keyName, out var retVal)) { }
            return retVal;
        }

        private async Task ExecuteLoadItemsCommand(bool? prev)
        {

            //Title = $"Massagetafel {Tafel}";
            var user = (App.Current as VerzorgingApplication)?.UserData;

            if (IsBusy || user == null)
                return;
            IsBusy = true;

            var repo = new Repository();
            DayData dayData = null;
            try
            {
                dayData = await repo.GetDay(_app.CurrentDate, prev);
                if (dayData == null)
                {
                    IsBusy = false;
                    return;
                }
            }
            catch(Exception ex)
            {
                IsBusy = false;
                if (Microsoft.Maui.Networking.Connectivity.NetworkAccess != Microsoft.Maui.Networking.NetworkAccess.Internet)
                {
                    await App.Current.MainPage.DisplayAlert("Oeps", "Je hebt op het moment geen internet verbinding. probeer het later nog eens", "Oké");
                    return;
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert("Oeps", "Er is iets mis gegaan","Oké");
                    return;
                }
            }
            _app.CurrentDate = dayData.Date;
            var result3 = await repo.GetPlanning(Tafel, _app.CurrentDate);
            if (user.HasAdminRole)
            {
                _allowedToEdit = true;
                WarningText = string.Empty;
                IsWarningTextVisible = false;
                if (dayData.From.AddHours(-1) <= DateTime.Now)
                {
                    WarningText = "Spelers kunnen zich niet meer inschrijven voor deze dag.";
                    IsWarningTextVisible = true;
                }
            }
            else if (user.HasContentEditorRole)
            {
                // uur vantevoren van eerste planning
                
                if (dayData.From.AddHours(-1) <= DateTime.Now)
                {
                    WarningText = "Je mag je niet meer inschrijven voor deze dag.";
                    IsWarningTextVisible = true;
                    _allowedToEdit = false;
                }
                else
                {
                    _allowedToEdit = true;
                    WarningText = string.Empty;
                    IsWarningTextVisible = false;
                }
            }
            else
            {
                _allowedToEdit = false;
                IsWarningTextVisible = true;
                WarningText = "Je hebt (nog) geen rechten om je te laten verzorgen. Wacht op toestemming!";
            }

            DateTime currentDate = dayData.From;

            try
            {
                var defaultSlot = 10;
                var slotSize = 10;
                if (_app.GenericSettings != null) {
                    slotSize = _app.GenericSettings.MinimumSlotTime;
                    defaultSlot = _app.GenericSettings.DefaultSlotTime;
                }
                Items.Clear();

                var first = result3.FirstOrDefault(r => currentDate.InRange(r.StartTime, r.EndTime));


                while (currentDate <= dayData.To.AddMinutes(-slotSize))
                {
                    var itm = new Item() { Time = $"{currentDate.ToString("HH:mm")}", BackgroundColor = Colors.WhiteSmoke, CellHeight = 50 };
                    var before = result3.FirstOrDefault(r => r.EndTime <= currentDate);

                    itm.BeforeTime = before != null ? before.EndTime.TimeOfDay : dayData.From.TimeOfDay;
                    


                    var item = result3.FirstOrDefault(r => currentDate.InRange(r.StartTime, r.EndTime));
                    if (item != null)
                    {
                        var nextItem = result3.FirstOrDefault(r => r.StartTime >= item.EndTime);
                        itm.AfterTime = nextItem != null ? nextItem.StartTime.TimeOfDay : dayData.To.TimeOfDay;
                        itm.HasValue = true;
                        double slotCount = ((item.EndTime - item.StartTime).TotalMinutes / slotSize);
                        itm.PlanningDetail = item;
                        itm.Player = $"{item.Player.VoorNaam} {item.Player.TussenVoegsels} {item.Player.AchterNaam}".Replace("   "," ").Replace("  "," ");
                        itm.StartTime = item.StartTime;
                        itm.EndTime = item.EndTime;

                        if (slotCount > 1)
                        {
                            itm.Time = $"{currentDate:HH:mm} {slotCount * slotSize} min.";
                        }
                        var col = item.EditAllowed ? (Color)GetResourceValue("AllowedColor") : (Color)GetResourceValue("NotAllowedColor");
                        itm.BackgroundColor = (Color)col;
                        itm.Description = (currentDate.ToString("HH:mm") == item.StartTime.ToString("HH:mm")) ? item.Comments : string.Empty;
                        itm.CellHeight = 50 * slotCount;
                        itm.MaxLines = (int)(slotCount * 2) - 1;

                        if (slotCount > 0 && (currentDate.ToString("HH:mm") == item.StartTime.ToString("HH:mm")))
                        {
                            Items.Add(itm);
                        }
                    }
                    else
                    {
                        var nextItem = result3.FirstOrDefault(r => r.StartTime >= currentDate.AddMinutes(slotSize));
                        itm.AfterTime = nextItem != null ? nextItem.StartTime.TimeOfDay : dayData.To.TimeOfDay;

                        itm.LineColor = Colors.Gray;
                        itm.Description = _allowedToEdit ? "Vrij" : "";
                        itm.StartTime = currentDate;
                        itm.EndTime = currentDate.AddMinutes(slotSize);
                        Items.Add(itm);
                    }
                    itm.CanSelect = _allowedToEdit && (user.HasAdminRole || itm.PlanningDetail == null || itm.PlanningDetail.EditAllowed);

                    currentDate = currentDate.AddMinutes(slotSize);
                }

            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
            finally
            {
                // execute on main thread
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    TheHeaderText = $"{_app.CurrentDate.GetDateString()}";
                    IsBusy = false;
                });
            }
            

        }
        #endregion
    }
}