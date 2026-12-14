using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MikaLeihverwaltung.Views
{
    /// <summary>
    /// Interaktionslogik für UserControl1.xaml
    /// </summary>
    public partial class GegenstaendeView : UserControl
    {
        public GegenstaendeView()
        {
            InitializeComponent();
        }

        private void GegenstandAnlegenButton_Click(object sender, RoutedEventArgs e)
        {
            ContentControl MainContent = new ContentControl(); 
            MainContent.Content = new GegenstaendeAnlegenView();
        }
    }
}
