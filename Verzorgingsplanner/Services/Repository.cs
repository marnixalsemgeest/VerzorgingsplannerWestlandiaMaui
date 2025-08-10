using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using verzorgingsgravenzande.Helpers;
using verzorgingsgravenzande.Models;
using verzorgingsgravenzande.Views;
using Microsoft.Maui.Storage;
using Microsoft.Maui.ApplicationModel.Communication;

namespace verzorgingsgravenzande.Services
{
    public interface IRepository
    {

    }
    public class Repository : IRepository
    {
        private HttpClient _httpClient;
        private CancellationToken cancellationToken;

        public Repository(bool skipAuth = false)
        {
            var handler = new HttpClientHandler()
            {
                AllowAutoRedirect = true,
                MaxAutomaticRedirections = 100,
                CookieContainer = new CookieContainer()
            };

            _httpClient = new HttpClient(handler);
            if (!skipAuth)
            {
                var username = Preferences.Get("UserName", string.Empty);
                var password = Preferences.Get("Password", string.Empty);

                var authUserData = String.Format("{0}:{1}", username, password);
                var authHeaderVal = Convert.ToBase64String(Encoding.UTF8.GetBytes(authUserData));
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authHeaderVal);
            }
        }

        public async Task<bool> Register(string userName, string password, string email)
        {
            try
            {

                var url = $"{Settings.BaseUrl}Account/RegisterAPI";
                var model = new RegisterModel()
                {
                    Email = email,
                    UserName = userName,
                    Password = password,
                    ConfirmPassword = password
                };
                using (var request = new HttpRequestMessage(HttpMethod.Post, url))
                {
                    var json = JsonConvert.SerializeObject(model);
                    using (var stringContent = new StringContent(json, Encoding.UTF8, "application/json"))
                    {
                        request.Content = stringContent;

                        using (var response = await _httpClient
                            .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
                            .ConfigureAwait(false))
                        {
                            if (response.IsSuccessStatusCode)
                            {
                                var value = await response.Content.ReadAsStringAsync();
                                if (value.Contains("Success"))
                                {
                                    return true;
                                }
                                else
                                {
                                    throw new Exception(value);
                                }
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return false;
        }

        /*
        public async Task<bool> GetKerstradData()
        {
            var response = await _httpClient.GetAsync($"{Settings.BaseUrl}Planning/KerstradData");
            var value = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                //return Newtonsoft.Json.JsonConvert.DeserializeObject<UserInfo>(value);
            }

            return true;
        }
        */
        public async Task<Player> GetPlayerDetails(int playerId)
        {
            var response = await _httpClient.GetAsync($"{Settings.BaseUrl}Player/DetailsApi/{playerId}");
            var value = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode && !value.Equals("UnAuthorized"))
            {
                return Newtonsoft.Json.JsonConvert.DeserializeObject<Player>(value);
            }
            throw new Exception("De speler kon niet worden opgehaald");
        }

        public async Task<List<Table>> GetTableSettings()
        {
            var response = await _httpClient.GetAsync($"{Settings.BaseUrl}Setting/GetTableSettings");
            var value = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                return Newtonsoft.Json.JsonConvert.DeserializeObject<List<Table>>(value);
            }
            throw new Exception("De instellingen konden niet worden opgehaald");

        }
        public async Task<GenericSettings> GetGenericSettings()
        {
            var response = await _httpClient.GetAsync($"{Settings.BaseUrl}Setting/GetSettings");
            var value = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                return Newtonsoft.Json.JsonConvert.DeserializeObject<GenericSettings>(value);
            }
            throw new Exception("De instellingen konden niet worden opgehaald");
        }
        public async Task<UserInfo> GetUserInfo(string user = "")
        {
            var response = await _httpClient.GetAsync($"{Settings.BaseUrl}Account/EditAPI/{user}");
            var value = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                return Newtonsoft.Json.JsonConvert.DeserializeObject<UserInfo>(value);
            }

            throw new Exception($"Gebruiker {user} bestaat niet. Probeer opnieuw of registreer");
        }

        public async Task<bool> CreatePlanning(PlanningData planning)
        {

            var url = $"{Settings.BaseUrl}Planning/CreateAPI";

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                var json = JsonConvert.SerializeObject(planning);
                using (var stringContent = new StringContent(json, Encoding.UTF8, "application/json"))
                {
                    request.Content = stringContent;

                    using (var response = await _httpClient
                        .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
                        .ConfigureAwait(false))
                    {
                        if (response.IsSuccessStatusCode)
                        {
                            var value = await response.Content.ReadAsStringAsync();

                            return true;
                        }
                        else
                        {
                            throw new Exception("Dit verzoek kon niet worden aangemaakt. Waarschijnlijk was iemand je net voor. Ververs de lijst en probeer een nieuw tijdsslot.");
                        }

                    }
                }
            }
        }

        public async Task<bool> UpdateProfile(Profiel profile)
        {
            try
            {

                var url = $"{Settings.BaseUrl}Account/EditAPI";

                using (var request = new HttpRequestMessage(HttpMethod.Post, url))
                {
                    var json = JsonConvert.SerializeObject(profile);
                    using (var stringContent = new StringContent(json, Encoding.UTF8, "application/json"))
                    {
                        request.Content = stringContent;

                        using (var response = await _httpClient
                            .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
                            .ConfigureAwait(false))
                        {
                            response.EnsureSuccessStatusCode();
                            if (response.IsSuccessStatusCode)
                            {
                                var value = await response.Content.ReadAsStringAsync();

                                return true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return false;
        }

        public async Task<List<Profiel>> GetProfilesToBeApproved()
        {
            var list = new List<Profiel>();
            try
            {

                var url = $"{Settings.BaseUrl}Account/ProfilesToBeApproved";

                var response = await _httpClient.GetAsync($"{Settings.BaseUrl}Account/ProfilesToBeApproved");
                var value = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    try
                    {
                        return Newtonsoft.Json.JsonConvert.DeserializeObject<List<Profiel>>(value);
                    }
                    catch (Exception ex)
                    {
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return list;
        }

        public async Task<bool> SavePlanning(PlanningDetailUpdate planning)
        {
            try
            {

                var url = $"{Settings.BaseUrl}Planning/UpdateAPI";

                using (var request = new HttpRequestMessage(HttpMethod.Post, url))
                {
                    var json = JsonConvert.SerializeObject(planning);
                    using (var stringContent = new StringContent(json, Encoding.UTF8, "application/json"))
                    {
                        request.Content = stringContent;

                        using (var response = await _httpClient
                            .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
                            .ConfigureAwait(false))
                        {
                            response.EnsureSuccessStatusCode();
                            if (response.IsSuccessStatusCode)
                            {
                                var value = await response.Content.ReadAsStringAsync();

                                return true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }


            /*
            var json = JsonConvert.SerializeObject(planning,settings); 
            //json = json.Replace("+", " ");

            var content = new StringContent(json, Encoding.UTF8, "application/json");


            var response = await _httpClient.PostAsync(url, content);
            if (response.IsSuccessStatusCode)
            {
                return true;
            }
            }
        }
        catch (Exception ex)
        {

        }
        */
            return false;
        }

        public async Task<List<PlanningDetail>> GetPlanning(int tafel, DateTime date)
        {
            //Planning/Details?Tafel=%ld&StartDate=
            var response = await _httpClient.GetAsync($"{Settings.BaseUrl}Planning/Details?Tafel={tafel}&StartDate={date.Date.ToString("yyy-MM-dd")}");
            var value = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                try
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<List<PlanningDetail>>(value);
                }
                catch (Exception ex)
                {
                    return null;
                }
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                App.Current.MainPage = new LoginPage(new ViewModels.LoginViewModel() { UserName = Preferences.Get("UserName", string.Empty), IsLogonVisible = true, ExtraText = "Gebruikersnaam of wachtwoord is incorrect" });
            }

            return null;
        }

        public async Task<DayData> GetDay(DateTime date, bool? prev)
        {
            string prevNext = prev.HasValue ? (prev == true ? "prev" : "next") : "";
            var response = await _httpClient.GetAsync($"{Settings.BaseUrl}Planning/GetDay?prevnext={prevNext}&currentDate={date.Date.ToString("yyyy-MM-dd")}");
            var value = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                return Newtonsoft.Json.JsonConvert.DeserializeObject<DayData>(value);
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                App.Current.MainPage = new LoginPage(new ViewModels.LoginViewModel() { UserName = Preferences.Get("UserName", string.Empty), IsLogonVisible = true, ExtraText = "Gebruikersnaam of wachtwoord is incorrect" });
            }

            return null;
        }

        public async Task<DayData> GetToday()
        {
            return await GetDay(DateTime.Now.AddDays(-1), false);
        }

        public async Task<bool> DeletePlanning(int planningID)
        {
            try
            {
                var response = await _httpClient.PostAsync($"{Settings.BaseUrl}/Planning/Delete?eventid={planningID}", null);
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
            }
            catch (Exception ex)
            {

            }
            return false;
        }

        public async Task<PlanningDetail> GetPlanningDetail(int planningID)
        {
            try
            {
                var response = await _httpClient.PostAsync($"{Settings.BaseUrl}/Planning/Get?eventid={planningID}", null);
                var value = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<PlanningDetail>(value);
                }
            }
            catch (Exception ex)
            {
            }
            return null;
        }
    }
}
