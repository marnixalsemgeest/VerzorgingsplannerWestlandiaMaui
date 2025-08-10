using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Input;
using verzorgingsgravenzande.Interfaces;
using verzorgingsgravenzande.Models;
using verzorgingsgravenzande.Services;
using verzorgingsgravenzande.Views;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;
using Microsoft.Maui.Networking;

namespace verzorgingsgravenzande.ViewModels
{
    public class SelectablePlayer
    {
        public string Name { get; set; }
        public int ID { get; set; }
    }
    public class ItemDetailViewModel : BaseViewModel
    {
        private VerzorgingApplication _app;
        #region Privates

        private Repository _repo;
        private int _table;
        private bool _confirm;
        #endregion

        public string SaveIcon => "save.png";
        public string DeleteIcon => "delete.svg";
        public ItemsPage Page { get; internal set; }
        public PlanningDetail _planningDetail;
        private int _defaultSlot;
        private int _slotSize;

        public bool IsSaving { get; set; }
        public TimeSpan BeforeTime { get; set; }
        public TimeSpan AfterTime { get; set; }
        public TimeSpan StartTijd { get; set; }
        public TimeSpan EindTijd { get; set; }
        public bool PlayerEnabled { get; set; }
        public SelectablePlayer SelectedPlayer { get; set; }
        public List<SelectablePlayer> SelectablePlayers { get; set; }
        public Item Item { get; set; }
        public string Comments { get; set; }
        public bool AllowAddStart { get; set; }
        public bool AllowAddEnd { get; set; }
        public bool AllowSubtractStart { get; set; }
        public bool AllowSubtractEnd { get; set; }
        public bool IsConfirmVisible { get; set; }

        public ItemDetailViewModel(int table, Item item = null)
        {
            _app = (App.Current as VerzorgingApplication);
            _defaultSlot = 10;
            _slotSize = 10;
            if (_app.GenericSettings != null)
            {
                _slotSize = _app.GenericSettings.MinimumSlotTime;
                _defaultSlot = _app.GenericSettings.DefaultSlotTime;
            }

            _repo = new Repository();
            _table = table;
            Title = item?.Text;
            Item = item;
            StartTijd = item.StartTime.TimeOfDay;
            if (item.PlanningDetail == null)
            {
                item.EndTime = item.StartTime.AddMinutes(_defaultSlot); // als het nieuw is standaard 10 min. maar wel met stappen van 5

            }

            EindTijd = item.EndTime.TimeOfDay;

            _planningDetail = item.PlanningDetail;

            DeleteCommand = new Command(HandleDelete);
            SaveCommand = new Command(HandleSave);
            SubtractCommand = new Command<string>(HandleSubtract);
            AddCommand = new Command<string>(HandleAdd);
            ConfirmCommand = new Command(HandleConfirm);
            CancelCommand = new Command(HandleCancel);
            PlayerDetailsCommand = new Command(HandlePlayerDetails);
            Title = _planningDetail != null ? "Bewerken planning" : "Nieuwe planning";
            Comments = item.Text;
            if (item.PlanningDetail != null)
            {
                Comments = item.PlanningDetail.Comments;
            }


            Task.Run(async () =>
            {
                var result = (App.Current as VerzorgingApplication)?.UserData;
                SelectablePlayers = new List<SelectablePlayer>();
                foreach (var player in result.SelectablePlayers)
                {
                    var p = new SelectablePlayer() { ID = player.ID, Name = $"{player.VoorNaam} {player.TussenVoegsels} {player.AchterNaam}".Replace("   ", " ").Replace("  ", " ") };
                    SelectablePlayers.Add(p);
                    if (item.PlanningDetail != null)
                    {
                        if (item.PlanningDetail.PlayerID == player.ID)
                        {
                            SelectedPlayer = p;
                        }
                    }
                    else
                    {
                        if (player.ID == result.DefaultPlayer)
                        {
                            SelectedPlayer = p;
                        }
                    }

                }
                if (result.HasAdminRole)
                {
                    PlayerEnabled = true;
                    IsConfirmVisible = true;
                }
                else
                {

                    PlayerEnabled = false;

                    IsConfirmVisible = false;
                }
            });

            CheckAllows();
        }

        private async void HandlePlayerDetails(object obj)
        {
            if (SelectedPlayer != null)
            {
                try
                {
                    var details = await _repo.GetPlayerDetails(SelectedPlayer.ID);
                    if (details != null)
                    {
                        ///
                    }
                }
                catch (Exception ex)
                {
                    // fail. TODO: what to do in this case...
                }
            }
        }

        private void HandleCancel(object obj)
        {
            Page.Navigation.PopModalAsync(true);
        }

        private void HandleConfirm(object obj)
        {
            _confirm = true;
            HandleSave(this);
        }

        private void CheckAllows()
        {
            AllowSubtractStart = Item.BeforeTime <= StartTijd.Add(new TimeSpan(0, -_slotSize, 0));
            AllowSubtractEnd = (EindTijd - StartTijd).Minutes > _slotSize; //Item.BeforeTime <= StartTijd.Add(new TimeSpan(0, -10, 0));
            AllowAddStart = (EindTijd - StartTijd).Minutes > _slotSize;   // Item.BeforeTime <= StartTijd.Add(new TimeSpan(0, -10, 0));
            AllowAddEnd = Item.AfterTime >= EindTijd.Add(new TimeSpan(0, _slotSize, 0));
        }

        private void HandleAdd(string param)
        {

            if (param.Equals("start"))
            {

                StartTijd = StartTijd.Add(new TimeSpan(0, _slotSize, 0));
            }
            else
            {
                EindTijd = EindTijd.Add(new TimeSpan(0, _slotSize, 0));

            }
            CheckAllows();
        }

        private void HandleSubtract(string param)
        {
            if (param.Equals("start"))
            {
                StartTijd = StartTijd.Add(new TimeSpan(0, -_slotSize, 0));
            }
            else
            {
                EindTijd = EindTijd.Add(new TimeSpan(0, -_slotSize, 0));
            }
            CheckAllows();
        }

        private async void HandleDelete(object obj)
        {
            if (_planningDetail != null && _planningDetail.ID > 0)
            {
                try
                {
                    var result = await App.Current.MainPage.DisplayAlert("Waarschuwing", "Deze planning wordt verwijderd. Zeker weten?", "Ja", "Nee");
                    if (result)
                    {
                        // TODO: vervangen voor SKiaSharp animatie
                        //AnimationView.Animation = "delete_animation.json";
                        IsSaving = true;
                        //AnimationView.PlayAnimation();
                        await _repo.DeletePlanning(_planningDetail.ID);
                        await Task.Delay(1000);
                        //AnimationView.StopAnimation();
                        IsSaving = false;
                        await Page?.Navigation.PopModalAsync();
                        MessagingCenter.Instance.Send<BaseViewModel, int>(this, "RefreshTable", _planningDetail.Table);
                    }
                }
                catch (Exception ex)
                {
                    if (Microsoft.Maui.Networking.Connectivity.NetworkAccess == Microsoft.Maui.Networking.NetworkAccess.Internet)
                    {
                        await App.Current.MainPage.DisplayAlert("Oeps", "Je hebt op het moment geen internet verbinding. probeer het later nog eens", "Oké");
                    }
                    else
                    {
                        await App.Current.MainPage.DisplayAlert("Oeps", ex.Message, "Oké");
                    }
                }
            }
        }

        private async Task AddToAgenda(PlanningDetail planning)
        {
            var appointmentMaker = DependencyService.Resolve<IAppointment>();
            if (appointmentMaker != null)
            {
                if (await appointmentMaker.AddAppointment(planning, "Afspraak verzorging", $"Je hebt een afspraak met de verzoring op tafel {planning.Table}"))
                {
                    await App.Current.MainPage.DisplayAlert("Gelukt", "Afspraak is met succes aangemaakt. kom op tijd!", "Begrepen");
                }
            }
        }

        private async void HandleSave(object obj)
        {
            if (string.IsNullOrEmpty(Comments))
            {
                await Page.DisplayAlert("Belangrijk", "Vergeet niet je reden voor verzorging in te vullen!", "Oké");
                return;
            }
            IsSaving = true;
            // TODO: vervangen voor SKiaSharp animatie
           // AnimationView?.PlayAnimation();
            if (_planningDetail == null)
            {
                var update = new PlanningData();
                var detail = new PlanningDetail();
                detail.Table = _table;
                detail.StartTime = Item.StartTime.Date.Add(StartTijd);
                detail.EndTime = Item.EndTime.Date.Add(EindTijd);
                detail.Comments = Comments;
                update.PlanningDetail = detail;
                update.SelectedPlayer = SelectedPlayer.ID;
                update.SendConfirmation = _confirm;
                // create one on the fly
                try
                {
                    var user = (App.Current as VerzorgingApplication)?.UserData;

                    await _repo.CreatePlanning(update);

                    //if (!user.HasAdminRole && await Page.DisplayAlert("Vraagje","Wil je deze afspraak direct in je agenda zetten?","Ja","Nee"))
                    //{
                    //    await AddToAgenda(detail);
                    //}
                    await Task.Delay(1000);
                    //TODO: vervangen voor SKiaSharp animatie
                    //AnimationView?.StopAnimation();
                    await Page.Navigation.PopModalAsync();
                    MessagingCenter.Instance.Send<BaseViewModel, int>(this, "RefreshTable", detail.Table);
                }
                catch (Exception ex)
                {
                    if (Microsoft.Maui.Networking.Connectivity.NetworkAccess != Microsoft.Maui.Networking.NetworkAccess.Internet)
                    {
                        await App.Current.MainPage.DisplayAlert("Oeps", "Je hebt op het moment geen internet verbinding. probeer het later nog eens", "Oké");
                    }
                    else
                    {
                        await App.Current.MainPage.DisplayAlert("Oeps", ex.Message, "Oké");
                    }
                }
            }
            else
            {
                var update = new PlanningDetailUpdate();
                update.PersonId = SelectedPlayer.ID;
                update.Id = _planningDetail.ID;
                update.Table = _table;
                update.StartTime = Item.StartTime.Date.Add(StartTijd).ToString("yyyy-MM-dd HH:mm:ss");
                update.EndTime = Item.EndTime.Date.Add(EindTijd).ToString("yyyy-MM-dd HH:mm:ss"); ;
                update.Comments = Comments;
                update.SendConfirmation = _confirm ? 1 : 0;
                try
                {
                    await _repo.SavePlanning(update);
                    await Task.Delay(1000);
                    //TODO: vervangen voor SKiaSharp animatie
                    //AnimationView?.StopAnimation();
                    await Page.Navigation.PopModalAsync();
                    MessagingCenter.Instance.Send<BaseViewModel, int>(this, "RefreshTable", update.Table);
                }
                catch (Exception ex)
                {
                    if (Microsoft.Maui.Networking.Connectivity.NetworkAccess != Microsoft.Maui.Networking.NetworkAccess.Internet)
                    {
                        await App.Current.MainPage.DisplayAlert("Oeps", "Je hebt op het moment geen internet verbinding. probeer het later nog eens", "Oké");
                    }
                    else
                    {
                        await App.Current.MainPage.DisplayAlert("Oeps", ex.Message, "Oké");
                    }
                }
            }
            IsSaving = false;
        }
        public ICommand PlayerDetailsCommand{ get; set; }
        public ICommand CancelCommand { get; set; }
        public ICommand ConfirmCommand { get; set; }
        public ICommand SubtractCommand { get; set; }
        public ICommand AddCommand { get; set; }
        public ICommand SaveCommand { get; set; }
        public ICommand DeleteCommand { get; set; }
      //  public AnimationView AnimationView { get; internal set; }
    }
}
