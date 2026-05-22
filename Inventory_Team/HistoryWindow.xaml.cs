using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Inventory_Team
{
    /// <summary>
    /// Логика взаимодействия для РшыещкнWindow.xaml
    /// </summary>
    public partial class РшыещкнWindow : Window
    {
        public РшыещкнWindow()
        {
            InitializeComponent();
            dgHistory.ItemsSource = ClassRoomEntities1.GetContext().History.ToList();
        }
    }
}
