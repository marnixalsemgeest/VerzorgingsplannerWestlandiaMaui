using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using verzorgingsgravenzande.Models;
using verzorgingsgravenzande.Services;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace verzorgingsgravenzande.ViewModels
{
    public class ProfilesViewModel : BaseViewModel
    {
        private Profiel _selectedProfile;

        public ProfilesViewModel()
        {
            LoadItemsCommand = new Command(HandleLoadItems);
            AssignRightsCommand = new Command(HandleSave);
            Title = "Rechten toe te kennnen aan..";
        }

        private async void HandleSave(object obj)
        {
            var repo = new Repository();
            SelectedProfile.DefaultPlayer = SelectedPlayer.ID;
            SelectedProfile.HasContentEditorRole = true;
            var result = await repo.UpdateProfile(SelectedProfile);
            if (result)
            {
                await App.Current.MainPage.DisplayAlert("Rechten toekennen", "Gelukt!", "Oké");
                IsEditVisible = false;
                SelectedProfile = null;
                HandleLoadItems(null);
            }
            else
            {
            }
            
            
        }

        private async void HandleLoadItems(object obj)
        {
            var user = (App.Current as VerzorgingApplication)?.UserData;
            SelectablePlayers = new ObservableCollection<SelectablePlayer>();
            foreach(var player in user.SelectablePlayers)
            {
                var p = new SelectablePlayer() { ID = player.ID, Name = $"{player.VoorNaam} {player.TussenVoegsels} {player.AchterNaam}".Replace("   ", " ").Replace("  ", " ") };

                SelectablePlayers.Add(p);
            }

            Profiles = new ObservableCollection<Profiel>();
            var repo = new Repository();
            var result = await repo.GetProfilesToBeApproved();
            foreach (var item in result)
            {
                Profiles.Add(item);
            }
            IsRefreshing = false;
            IsNoDataVisible = result.Count == 0;
        }

        public Profiel SelectedProfile { get; set; }

        /*
        public Profiel SelectedProfile
        {
            get => _selectedProfile;
            set { _selectedProfile = value; IsEditVisible = true;  CurrentProfileName = _selectedProfile == null ?
                    "" : _selectedProfile.UserName; }
        }
        */
        public bool IsNoDataVisible { get; set; }
        public ObservableCollection<SelectablePlayer> SelectablePlayers { get; set; }
        public bool IsEditVisible { get; set; }
        public string CurrentProfileName { get; set; }
        public ObservableCollection<Profiel> Profiles { get; set; }
        public bool IsRefreshing { get; set; }
        public ICommand AssignRightsCommand { get; set; }
        public ICommand LoadItemsCommand { get; set; }
        public SelectablePlayer SelectedPlayer { get; set; }
    }
}
