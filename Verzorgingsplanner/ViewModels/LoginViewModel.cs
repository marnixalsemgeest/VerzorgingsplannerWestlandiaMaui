using System;
using System.Threading.Tasks;
using System.Windows.Input;
using verzorgingsgravenzande.Services;
using verzorgingsgravenzande.Views;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Networking;
using Microsoft.Maui.ApplicationModel.Communication;

namespace verzorgingsgravenzande.ViewModels
{
    public class LoginViewModel: BaseViewModel
    {
        public LoginViewModel()
        {
            LoginCommand = new Command(HandleLogin);
            LogoutCommand = new Command(HandleLogout);
            RegisterCommand = new Command(HandleRegister);
            FinishRegisterCommand = new Command(FinishRegister);
            AssignRightsCommand = new Command(HandleAssignRights);
        }

        private async void HandleAssignRights(object obj)
        {
            await Page.Navigation.PushAsync(new ProfilesPage());

        }

        private async void FinishRegister(object obj)
        {
            if (string.IsNullOrEmpty(UserName))
            {
                await ShowToast("Fout", "Vul een gebruikersnaam in");
                return;
            }
            else if (string.IsNullOrEmpty(Password))
            {
                await ShowToast("Fout", "Vul een wachtwoord in");
                return;

            }
            else if (string.IsNullOrEmpty(Password2))
            {
                await ShowToast("Fout", "Wachtwoord komt niet overeen");
                return;

            }
            else if (!Password.Equals(Password2))
            {
                await ShowToast("Fout", "Wachtwoord komt niet overeen");
                return;

            }
            
            var repo = new Repository(true);
            try
            {
                var result = await repo.Register(UserName, Password, Email);
                if (result)
                {
                    var app = App.Current as VerzorgingApplication;
                    if (app != null)
                    {
                        Preferences.Set("UserName", UserName);
                        Preferences.Set("Password", Password);
                        try
                        {
                            app.UserData = await repo.GetUserInfo(UserName);
                            if (app.UserData.HasAdminRole || app.UserData.HasContentEditorRole)
                            {
                                IsSaving = true;
                                //AnimationView?.PlayAnimation();
                                await Task.Delay(1000);
                                //AnimationView?.StopAnimation();
                                await ShowToast("Gelukt", "Het registreren is gelukt. Je wordt nu ingelogd");
                                IsSaving = false;
                                App.Current.MainPage = new MainPage();
                            }
                            else
                            {
                                IsSaving = true;
                                //AnimationView?.PlayAnimation();
                                await Task.Delay(1000);
                                //AnimationView?.StopAnimation();
                                await ShowToast("Gelukt", "De registratie is gelukt");
                                //AnimationView.StopAnimation();
                                IsSaving = false;
                                IsNoRightsYetVisible = true;
                                IsLogoffVisible = true;
                                IsLogonVisible = false;
                                IsRegisterVisible = false;
                            }
                            MessagingCenter.Instance.Send<LoginViewModel, UserInfo>(this, "Registered", app.UserData);

                        }
                        catch (Exception ex)
                        {
                            if (Microsoft.Maui.Networking.Connectivity.NetworkAccess != Microsoft.Maui.Networking.NetworkAccess.Internet)
                            {
                                await App.Current.MainPage.DisplayAlert("Oeps", "Je hebt op het moment geen internet verbinding. probeer het later nog eens", "Oké");
                                return;
                            }
                            else
                            {
                                await App.Current.MainPage.DisplayAlert("Oeps", ex.Message, "Oké");
                                return;
                            }
                            // same state. try again.
                        }

                    }
                }
                else
                {
                    await ShowToast("Fout", "Helaas is het registreren fout gegaan. Probeer het nog eens");

                }
            }
            catch (Exception ex)
            {
                if (Microsoft.Maui.Networking.Connectivity.NetworkAccess != Microsoft.Maui.Networking.NetworkAccess.Internet)
                {
                    await App.Current.MainPage.DisplayAlert("Oeps", "Je hebt op het moment geen internet verbinding. probeer het later nog eens", "Oké");
                    return;
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert("Oeps", ex.Message, "Oké");
                    return;
                }
            }
            
        }

        internal void onDisappearing()
        {
        }

        private async Task ShowToast(string title, string message)
        {
            /*
            var notificator = DependencyService.Get<IToastNotificator>();

            var options = new NotificationOptions()
            {
                Title = title,
                Description = message
            };

            var result = await notificator.Notify(options);
            */
            await App.Current.MainPage.DisplayAlert(title, message, "Ok");
        }

        private void HandleRegister(object obj)
        {
            IsLogoffVisible = false;
            IsLogonVisible = false;
            IsRegisterVisible = true;
        }

        public async override void OnAppearing()
        {
            base.OnAppearing();
            IsAssignRightsVisible = false;
            if (IsLogonVisible || IsRegisterVisible) return;
            var app = App.Current as VerzorgingApplication;
            if (app != null)
            {
                var repo = new Repository(true);

                if (app.UserData != null)
                {
                    LoggedInAs = $"Ingelogd als {app.UserData.UserName}";
                    IsNoRightsYetVisible = !app.UserData.HasAdminRole && !app.UserData.HasContentEditorRole;
                    if (!IsNoRightsYetVisible)
                    {

                        if (!(App.Current.MainPage is MainPage))
                        {
                            // if main page is still login. we now have rigths in the meantime. so login
                            App.Current.MainPage = new MainPage();
                        }
                        if (app.UserData.HasAdminRole)
                        {
                            IsAssignRightsVisible = true;
                            /*
                            var result = await repo.GetProfilesToBeApproved();
                            if (result != null)
                            {

                            }
                            */
                            ExtraText = "Je hebt verzorger rechten waarmee je afspraken van iedereen kan zien en bewerken.";
                        }
                        else
                        {
                            ExtraText = "Je hebt rechten om een afspraak in te plannen bij de verzorging";
                        }
                    }
                    else
                    {
                        app.UserData = await repo.GetUserInfo(app.UserData.UserName); // check again. in the meantime it might have changed
                        IsNoRightsYetVisible = !app.UserData.HasAdminRole && !app.UserData.HasContentEditorRole;
                        if (!IsNoRightsYetVisible)
                        {

                            if (!(App.Current.MainPage is MainPage))
                            {
                                // if main page is still login. we now have rigths in the meantime. so login
                                App.Current.MainPage = new MainPage();
                            }
                            if (app.UserData.HasAdminRole)
                            {
                                ExtraText = "Je hebt verzorger rechten waarmee je afspraken van iedereen kan zien en bewerken.";
                                var result = await repo.GetProfilesToBeApproved();
                                if (result != null)
                                {

                                }
                            }
                            else
                            {
                                ExtraText = "Je hebt rechten om een afspraak in te plannen bij de verzorging";
                            }
                        }
                    }
                }

            }
        }

        private async void HandleLogout(object obj)
        {
            string currentUser = "";
            Preferences.Set("UserName", null);
            Preferences.Set("Password", null);

            var app = App.Current as VerzorgingApplication;
            if (app != null)
            {
                currentUser = app.UserData.UserName;
                app.UserData = null;
            }

            MessagingCenter.Instance.Send<LoginViewModel,string>(this, "Unregister",currentUser);
            await ShowToast("Uitgelogd","Succesvol uitgelogd. je wordt nu weer naar de inlog pagina gedirigeerd.");
            App.Current.MainPage = new LoginPage(new LoginViewModel() { IsLogonVisible = true, IsLogoffVisible= false });
        }

        private async void HandleLogin(object obj)
        {
            if  (string.IsNullOrEmpty(UserName))
            {
                await ShowToast("Fout", "Vul een gebruikers naam in");
                return;
            }
            else if (string.IsNullOrEmpty(Password))
            {
                await ShowToast("Fout", "Vul een wachtwoord in");
                return;
            }
            Preferences.Set("UserName", UserName);
            Preferences.Set("Password", Password);
            var repo = new Repository();
            try
            {
                var info = await repo.GetUserInfo(UserName);
                if (info != null)
                {
                    ((VerzorgingApplication)App.Current).UserData = info;

                    IsSaving = true;
                    //AnimationView?.PlayAnimation();
                    await Task.Delay(1000);
                    if (info.HasAdminRole || info.HasContentEditorRole)
                    {

                        //AnimationView?.StopAnimation();
                        App.Current.MainPage = new MainPage();
                    }
                    else
                    {
                        await Task.Delay(1000);
                        //AnimationView.StopAnimation();
                        IsNoRightsYetVisible = true;
                        IsLogonVisible = false;
                        IsRegisterVisible = false;
                        IsLogoffVisible = true;
                    }
                    IsSaving = false;
                    MessagingCenter.Instance.Send<LoginViewModel,UserInfo>(this, "Registered",info);

                }

            }
            catch (Exception ex)
            {
                IsSaving = false;
                //AnimationView?.StopAnimation();
                await ShowToast("Fout met inloggen", ex.Message);

            }
        }
        public bool SkipCheckOnAppearing { get; set; }
        public string ExtraText { get; set; }
        public string NoRightsYetLabel => "Je hebt je wel geregistreerd, maar je hebt nog geen rechten gekregen, even geduld nog. Of neem contact op met de Verzorging";
        public string LoggedInAs { get; set; }
        public bool IsRegisterVisible { get; set; }
        public bool IsLogonVisible { get; set; }
        public bool IsLogoffVisible { get; set; }
        public bool IsNoRightsYetVisible { get; set; }
        public bool IsAssignRightsVisible { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Password2 { get; set; }
        public string Email { get; set; }

        public ICommand AssignRightsCommand { get; set; }
        public ICommand LoginCommand { get; set; }
        public ICommand LogoutCommand { get; set; }
        public ICommand RegisterCommand { get; set; }
        public ICommand FinishRegisterCommand { get; set; }
        public LoginPage Page { get; internal set; }
        //public AnimationView AnimationView { get; set; }
        //MAUITODO: does not work anymore
        public bool IsSaving { get; set; }
    }
}
