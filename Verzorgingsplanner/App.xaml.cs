using verzorgingsgravenzande.Services;
using verzorgingsgravenzande.Views;
using verzorgingsgravenzande.Models;
using verzorgingsgravenzande.Interfaces;
using Plugin.Firebase.CloudMessaging;

namespace verzorgingsgravenzande
{
    public class Table
    {
        public int TableNr { get; set; }
        public string TableName { get; set; }
        public bool IsUsed { get; set; }
    }
    public class TableSettings
    {
        public List<Table> Tables { get; set; }
    }
    public class GenericSettings
    {
        public int MinimumSlotTime { get; set; }
        public int DefaultSlotTime { get; set; }
    }

    public abstract class VerzorgingApplication : Application
    {
        public bool FirstLoad { get; set; } = true;
        public UserInfo UserData { get; set; }
        public DateTime CurrentDate { get; set; } = DateTime.Now;
        public static string AppTheme { get; set; }
        public string NavigationParamter { get; set; }
        public GenericSettings GenericSettings { get; set; }
        public TableSettings TableSettings { get; set; }
        public abstract void Refresh();

       
    }
    public partial class App : VerzorgingApplication //, IPushNotificationHandler
    {
        private Repository _repo;
        public static bool IsInForeground { get; set; } = false;

        public App()
        {
            InitializeComponent();
            _repo = new Repository(true);
            MainPage = new MyPage();

          //  CrossFirebasePushNotification.Current.NotificationHandler = this;

            RegisterTopics();
            //XamSvg.Shared.Config.ResourceAssembly = typeof(App).Assembly;

            //DependencyService.Register<MockDataStore>();
        }

        private async Task GetUserData()
        {
            var username = Preferences.Get("UserName", string.Empty);
            var password = Preferences.Get("Password", string.Empty);
            if (string.IsNullOrEmpty(username))
            {
                // set the login page
                MainPage = new LoginPage(new ViewModels.LoginViewModel() { IsLogonVisible = true });
                return;
            }
            else
            {
                _repo = new Repository(false); // so authentication is added

                // check user data.
                try
                {
                    await EnsureUserData(username);
                }
                catch (Exception)
                {
                    MainPage = new LoginPage(new ViewModels.LoginViewModel() { IsLogonVisible = true, IsNoRightsYetVisible = true, IsLogoffVisible = false, IsRegisterVisible = false });
                    await MainPage.DisplayAlert("Foutje", "We konden je niet inloggen. Je moet even opnieuw inloggen","Oké");

                    return;
                }
                if (UserData == null)
                {
                    MainPage = new LoginPage(new ViewModels.LoginViewModel() { IsLogonVisible = true });
                    return;
                }
                if (UserData.HasAdminRole || UserData.HasContentEditorRole)
                {

                    if (MainPage != null && MainPage is MainPage mp)
                    {
                        mp.UpdatePageFromSettings();
                    }
                    else
                    {
                        MainPage = new MainPage();
                    }
                    
                    return;
                }
                else
                {
                    MainPage = new LoginPage(new ViewModels.LoginViewModel() { IsLogonVisible = false, IsNoRightsYetVisible = true, IsLogoffVisible = true, IsRegisterVisible = false });
                    return;
                }

            }
        }

        protected override async void OnStart()
        {
            IsInForeground = true;

            await GetUserData();
        }

        public async Task EnsureUserData(string userName = "")
        {
            if (UserData == null)
            {
               UserData = await _repo.GetUserInfo(userName);
            }
            try
            {
                GenericSettings = await _repo.GetGenericSettings();
                TableSettings = new TableSettings() { Tables = await _repo.GetTableSettings() } ;
            }
            catch (Exception ex)
            {

            }

        }

        protected override void OnSleep()
        {
            // Handle when your app sleeps
            IsInForeground = false;

        }
        protected async override void OnResume()
        {
            IsInForeground = true;
            await GetUserData();

            // TODO Xamarin.Forms.Application.Properties is not longer supported. For more details see https://learn.microsoft.com/en-us/dotnet/maui/migration/forms-projects#other-changes
            if (Preferences.ContainsKey("planningapproved") && Preferences.Get("planningapproved",string.Empty).Length > 0)
            {
                var repo = new Repository();
                string planning = Preferences.Get("planningapproved",string.Empty);
                int plan = int.Parse(planning);
                var detail = await repo.GetPlanningDetail(plan);
                if (detail != null)
                {
                    // vertel dat de planning bevestigd is en of je het in je agenda wil plaatsen
                    var item = new Item();
                    item.StartTime = detail.StartTime;
                    item.EndTime = detail.EndTime;
                    item.Id = detail.ID.ToString();
                    item.PlanningDetail = detail;
                    item.Text = detail.Comments;
                    // TODO: think about what to do
                    // 1) show the details.
                    // 2) show a message.
                    // 3) save to agenda
                    var culture = new System.Globalization.CultureInfo("nl-NL");
                    var dayName = culture.DateTimeFormat.GetDayName(detail.StartTime.DayOfWeek); //<- Get the Name

                    if (!UserData.HasAdminRole && await MainPage.DisplayAlert("Vraagje", $"De verzorging heeft je afspraak om {detail.StartTime.ToString("HH:mm")} uur op {dayName} goedgekeurd. Wil je deze afspraak direct in je agenda zetten?", "Ja", "Nee"))
                        await AddToAgenda(detail);
                    //await MainPage.Navigation.PushModalAsync(new ItemDetailPage(new ViewModels.ItemDetailViewModel(detail.Table,item),true),true);
                }
                Preferences.Clear("planningapproved");   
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

        /* TODO: not sure if this is needed
        public void OnOpened(NotificationResponse response)
        {
            System.Diagnostics.Debug.WriteLine("Opened");

            foreach (var d in response.Data)
            {
                System.Diagnostics.Debug.WriteLine($"{d.Key} : {d.Value}");
            }

            if (response.Data.ContainsKey("gcm.notification.planningid"))
            {
                if (!IsInForeground)
                {
                    Preferences.Set("planningapproved",response.Data["gcm.notification.planningid"]);
                }
                else
                {
                    // start directly
                    if (DeviceInfo.Platform == DevicePlatform.iOS)
                    {

                    }
                    else
                    {
                        Preferences.Set("planningapproved",response.Data["gcm.notification.planningid"]);

                    }
                }

            }
            if (response.Data.ContainsKey("planningid"))
            {
                if (!IsInForeground)
                {
                    Preferences.Set("planningapproved",response.Data["planningid"]);
                }
                else
                {
                    // start directly
                    // TODO Xamarin.Forms.Device.RuntimePlatform is no longer supported. Use Microsoft.Maui.Devices.DeviceInfo.Platform instead. For more details see https://learn.microsoft.com/en-us/dotnet/maui/migration/forms-projects#device-changes
                    if (DeviceInfo.Platform == DevicePlatform.iOS)
                    {

                    }
                    else
                    {
                        Preferences.Set("planningapproved",  response.Data["planningid"]);

                    }
                }

            }
        }
        */

        public void OnReceived(IDictionary<string, object> parameters)
        {

            foreach (var d in parameters)
            {
                System.Diagnostics.Debug.WriteLine($"{d.Key} : {d.Value}");
            }
        }


        private void RegisterTopics()
        {
            Console.WriteLine("Westlandia Verzorging : after register");
            Console.WriteLine("Westlandia Verzorging : after setting topic");
            
            MessagingCenter.Instance.Subscribe<ViewModels.LoginViewModel, UserInfo>(this, "Registered", async (vm, info) =>
            {
                try
                {
                    await CrossFirebaseCloudMessaging.Current.SubscribeToTopicAsync($"appointment_{info.UserName.ToLowerInvariant()}");
                    await CrossFirebaseCloudMessaging.Current.SubscribeToTopicAsync($"register_{info.UserName.ToLowerInvariant()}");
                    await CrossFirebaseCloudMessaging.Current.SubscribeToTopicAsync($"registersuccess_{info.UserName.ToLowerInvariant()}");

#if DEBUG
                    await CrossFirebaseCloudMessaging.Current.SubscribeToTopicAsync("TestNieuws");
#else
                    await CrossFirebaseCloudMessaging.Current.SubscribeToTopicAsync("Nieuws");
#endif
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error subscribing to topics: {ex.Message}");
                }
            });

            MessagingCenter.Instance.Subscribe<ViewModels.LoginViewModel, string>(this, "Unregister", async (vm, user) =>
            {
                try
                {
                    await CrossFirebaseCloudMessaging.Current.UnsubscribeFromTopicAsync($"appointment_{user.ToLowerInvariant()}");
                    await CrossFirebaseCloudMessaging.Current.UnsubscribeFromTopicAsync($"register_{user.ToLowerInvariant()}");
                    await CrossFirebaseCloudMessaging.Current.UnsubscribeFromTopicAsync($"registersuccess_{user.ToLowerInvariant()}");

#if DEBUG
                    await CrossFirebaseCloudMessaging.Current.UnsubscribeFromTopicAsync("TestNieuws");
#else
                    await CrossFirebaseCloudMessaging.Current.UnsubscribeFromTopicAsync("Nieuws");
#endif
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error unsubscribing from topics: {ex.Message}");
                }
            });

            // Get FCM token for debugging
            Task.Run(async () =>
            {
                try
                {
                    var token = await CrossFirebaseCloudMessaging.Current.GetTokenAsync();
                    Console.WriteLine($"FC Verzorging FCM token: {token}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error getting FCM token: {ex.Message}");
                }
            });
        }


        public async override void Refresh()
        {
            await GetUserData();
        }

        public void OnError(string error)
        {
        }
    }
}
