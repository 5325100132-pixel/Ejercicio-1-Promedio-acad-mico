using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PromedioAcademicoApp.ViewModels;

namespace PromedioAcademicoApp.Views
{
    public partial class PromedioPage : ContentPage
    {
        public PromedioPage()
        {
            InitializeComponent();
            BindingContext = new PromedioViewModel();
        }
    }
}

