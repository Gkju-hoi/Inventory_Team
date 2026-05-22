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
    /// Логика взаимодействия для Add_Equipment.xaml
    /// </summary>
    public partial class Add_Equipment : Window
    {
        int classId;
        public Add_Equipment(int classId)
        {
            InitializeComponent();
            this.classId = classId;
            cbType.ItemsSource = ClassRoomEntities1.GetContext().EquipmentTypes.ToList();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            Equipment equipment = new Equipment()
            {
                InventoryNumber = tbInventory.Text,
                ClassroomId = classId,
                Name = tbName.Text,
                EquipmentTypeId = (cbType.SelectedItem as EquipmentTypes).Id
            };
            ClassRoomEntities1.GetContext().Equipment.Add(equipment);
            ClassRoomEntities1.GetContext().SaveChanges();
            this.Close();
        }
    }
}
