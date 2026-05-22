using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Inventory_Team
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Classrooms classroom;
        public MainWindow()
        {
            InitializeComponent();
            listClassrooms();
            cbTypeFilter.ItemsSource = ClassRoomEntities1.GetContext().EquipmentTypes.ToList();
        }

        private void listClassrooms()
        {
            lbClassrooms.ItemsSource = ClassRoomEntities1.GetContext().Classrooms.ToList();
        }

        private void btnAddEquipment_Click(object sender, RoutedEventArgs e)
        {
            if (classroom != null)
            {
                Add_Equipment add_Equipment = new Add_Equipment(classroom.Id);
                add_Equipment.ShowDialog();
                refreshEquipmentList();
            }
        }

        private void btnAddRoom_Click(object sender, RoutedEventArgs e)
        {
            Classrooms classrooms = new Classrooms() { RoomNumber = tbNewRoom.Text };
            ClassRoomEntities1.GetContext().Classrooms.Add(classrooms);
            listClassrooms();
            tbNewRoom.Text = "";

            ClassRoomEntities1.GetContext().SaveChanges();
            History history = new History()
            {
                ActionDate = DateTime.Now,
                ActionType = "Создание кабинета",
                Details = "Был создан кабинет №"+ classrooms.RoomNumber +
                    "с id = " + classrooms.Id
            };
            ClassRoomEntities1.GetContext().History.Add(history);
            ClassRoomEntities1.GetContext().SaveChanges();
        }

        private void btnDeleteRoom_Click(object sender, RoutedEventArgs e)
        {
            if (lbClassrooms.SelectedItem != null)
            {
                var classroom = lbClassrooms.SelectedItem as Classrooms;
                ClassRoomEntities1.GetContext().Classrooms.Remove(classroom);
                History history = new History()
                {
                    ActionDate = DateTime.Now,
                    ActionType = "Удаление кабинета",
                    Details = "Был удален кабинет №" + classroom.RoomNumber +
                    "с id = " + classroom.Id
                };
                ClassRoomEntities1.GetContext().History.Add(history);
                ClassRoomEntities1.GetContext().SaveChanges();
                listClassrooms();
            }
        }

        private void lbClassrooms_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbClassrooms.SelectedItem != null)
            {
                classroom = lbClassrooms.SelectedItem as Classrooms;

                refreshEquipmentList();
            }
        }
        private void refreshEquipmentList()
        {
            lbEquipment.ItemsSource = ClassRoomEntities1.GetContext()
                .Equipment.Where(c => c.ClassroomId == classroom.Id).ToList();
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            var Equipment = ClassRoomEntities1.GetContext()
                .Equipment.Where(c => c.ClassroomId == classroom.Id).ToList();
            
            if (tbSearch.Text != "")
            {
                Equipment = Equipment
                    .Where(c => c.Name.ToUpper().Contains(tbSearch.Text.ToUpper()) 
                                || c.InventoryNumber.ToUpper().Contains(tbSearch.Text.ToUpper()))
                    .ToList();
            }
            if (cbTypeFilter.SelectedItem != null)
            {
                var type = cbTypeFilter.SelectedItem as EquipmentTypes;
                Equipment = Equipment
                    .Where(c => c.EquipmentTypeId == type.Id).ToList();
            }

            lbEquipment.ItemsSource = Equipment;
        }

        private void btnHistory_Click(object sender, RoutedEventArgs e)
        {
            РшыещкнWindow ршыещкнWindow = new РшыещкнWindow();
            ршыещкнWindow.ShowDialog();
        }
    }
}
