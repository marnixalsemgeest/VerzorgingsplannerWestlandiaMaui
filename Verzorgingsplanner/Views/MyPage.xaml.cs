using System;
using System.Collections.Generic;
using verzorgingsgravenzande.Interfaces;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace verzorgingsgravenzande.Views
{
    public partial class MyPage : ContentPage
    {
        public MyPage()
        {
            InitializeComponent();
            MessagingCenter.Instance.Subscribe<IRefresher>(this,"Repaint", DoIt);
        }

        private void DoIt(IRefresher obj)
        {
            ForceLayout();
        }
    }
}
