using System;
using System.Collections.Generic;
using verzorgingsgravenzande.ViewModels;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace verzorgingsgravenzande.Views
{
    public partial class LoginPage : ContentPage
    {


        private LoginViewModel vm;

        public LoginPage()
        {
            vm = new LoginViewModel();
            InitializeComponent();
            BindingContext = vm;
            vm.Page = this;
            //vm.AnimationView = animationView;
        }

        public LoginPage(LoginViewModel vm)
        {
            this.vm = vm ?? throw new ArgumentNullException(nameof(vm));
            InitializeComponent();
            BindingContext = this.vm;
            this.vm.Page = this;
            //this.vm.AnimationView = animationView;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            var loginVm = BindingContext as LoginViewModel;
            if (loginVm != null)
            {
                vm = loginVm;
                vm.OnAppearing();
            }
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            if (BindingContext is LoginViewModel loginVm)
            {
                vm = loginVm;
                vm.onDisappearing();
            }
        }
    }
}
