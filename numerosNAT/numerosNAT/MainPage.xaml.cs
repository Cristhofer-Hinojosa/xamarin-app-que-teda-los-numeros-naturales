using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace numerosNAT
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            List<string> naturales = new List<string>();
            for (int i = 1; i <= 100; i++)
            {
                naturales.Add($"Número natural: {i}");
            }

            NaturalesList.ItemsSource = naturales;
        }
    }
}
