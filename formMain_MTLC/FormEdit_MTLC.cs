using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace formMain_MTLC
{
    public enum TableType_MTLC { Cars, Drivers, Trips }
    public enum EditMode_MTLC { Add, Edit }

    public partial class FormEdit_MTLC : Form
    {
        private readonly TableType_MTLC tableType;
        private readonly EditMode_MTLC editMode;

        private readonly DataTable carsTable;
        private readonly DataTable driversTable;
        private readonly DataTable tripsTable;
        private readonly DataRow editRow;

        public FormEdit_MTLC(
            TableType_MTLC tableType,
            EditMode_MTLC mode,
            DataTable cars,
            DataTable drivers,
            DataTable trips,
            DataRow row = null)
        {
            InitializeComponent();

            this.tableType = tableType;
            editMode = mode;

            carsTable = cars;
            driversTable = drivers;
            tripsTable = trips;
            editRow = row;

            InitLimits();
            InitDates();
            InitForm();
        }

        // ================= INIT =================

        private void InitLimits()
        {
            numericSpeed_MTLC.Maximum = 300;
            numericLoad_MTLC.Maximum = 100000;
            numericFuel_MTLC.Maximum = 100;

            numericExperience_MTLC.Maximum = 80;
            numericSalary_MTLC.Maximum = 1_000_000;

            numericDistance_MTLC.Maximum = 100000;
            numericFuelTrip_MTLC.Maximum = 1000;
            numericWeight_MTLC.Maximum = 100000;
        }

        private void InitDates()
        {
            dateBirth_MTLC.CustomFormat = "yyyy-MM-dd";
            dateBirth_MTLC.Format = DateTimePickerFormat.Custom;

            dateStart_MTLC.CustomFormat = "yyyy-MM-dd";
            dateStart_MTLC.Format = DateTimePickerFormat.Custom;

            dateEnd_MTLC.CustomFormat = "yyyy-MM-dd";
            dateEnd_MTLC.Format = DateTimePickerFormat.Custom;
        }

        private void InitForm()
        {
            panelCars_MTLC.Visible = false;
            panelDrivers_MTLC.Visible = false;
            panelTrips_MTLC.Visible = false;

            if (tableType == TableType_MTLC.Cars)
            {
                panelCars_MTLC.Visible = true;
                InitCars();
            }
            else if (tableType == TableType_MTLC.Drivers)
            {
                panelDrivers_MTLC.Visible = true;
                InitDrivers();
            }
            else
            {
                panelTrips_MTLC.Visible = true;
                InitTrips();
            }
        }

        // ================= CARS =================

        private void InitCars()
        {
            checkedListBoxState_MTLC.Items.AddRange(
                new[] { "Исправен", "Требует ТО", "Требует ремонта" });

            checkedListBoxState_MTLC.ItemCheck += (s, e) =>
            {
                for (int i = 0; i < checkedListBoxState_MTLC.Items.Count; i++)
                    if (i != e.Index)
                        checkedListBoxState_MTLC.SetItemChecked(i, false);
            };

            if (editMode == EditMode_MTLC.Add)
            {
                labelCarId_MTLC.Text = GenerateCarNumber();
                checkedListBoxState_MTLC.SetItemChecked(0, true);
            }
            else
            {
                labelCarId_MTLC.Text = editRow["Номер"].ToString();
                textBoxBrand_MTLC.Text = editRow["Марка"].ToString();
                textBoxLocation_MTLC.Text = editRow["Местонахождение"].ToString();

                numericSpeed_MTLC.Value = Convert.ToDecimal(editRow["Средняя скорость"]);
                numericLoad_MTLC.Value = Convert.ToDecimal(editRow["Грузоподъёмность"]);
                numericFuel_MTLC.Value = Convert.ToDecimal(editRow["Расход топлива"]);

                string state = editRow["Состояние"].ToString();
                for (int i = 0; i < checkedListBoxState_MTLC.Items.Count; i++)
                    if (checkedListBoxState_MTLC.Items[i].ToString() == state)
                        checkedListBoxState_MTLC.SetItemChecked(i, true);
            }
        }

        private string GenerateCarNumber()
        {
            const string letters = "ABEKMHOPCTYX";
            Random r = new Random();
            return $"{letters[r.Next(letters.Length)]}{r.Next(100, 999)}{letters[r.Next(letters.Length)]}{letters[r.Next(letters.Length)]}72";
        }

        // ================= DRIVERS =================

        private void InitDrivers()
        {
            labelDriverId_MTLC.Text = editMode == EditMode_MTLC.Add
                ? (driversTable.AsEnumerable().Max(r => Convert.ToInt32(r["Табельный номер"])) + 1).ToString()
                : editRow["Табельный номер"].ToString();

            if (editMode == EditMode_MTLC.Edit)
            {
                textBoxLastName_MTLC.Text = editRow["Фамилия"].ToString();
                textBoxFirstName_MTLC.Text = editRow["Имя"].ToString();
                textBoxMiddleName_MTLC.Text = editRow["Отчество"].ToString();
                dateBirth_MTLC.Value = Convert.ToDateTime(editRow["Дата рождения"]);
                numericExperience_MTLC.Value = Convert.ToDecimal(editRow["Стаж"]);
                numericSalary_MTLC.Value = Convert.ToDecimal(editRow["Оклад"]);
            }
        }

        // ================= TRIPS =================

        private void InitTrips()
        {
            labelTripId_MTLC.Text = editMode == EditMode_MTLC.Add
                ? (tripsTable.AsEnumerable().Max(r => Convert.ToInt32(r["ID"])) + 1).ToString()
                : editRow["ID"].ToString();

            comboCar_MTLC.Items.AddRange(
                carsTable.AsEnumerable().Select(r => r["Номер"].ToString()).ToArray());

            comboDriver_MTLC.Items.AddRange(
                driversTable.AsEnumerable().Select(r => r["Табельный номер"].ToString()).ToArray());

            if (editMode == EditMode_MTLC.Edit)
            {
                comboCar_MTLC.Text = editRow["Номер авто"].ToString();
                comboDriver_MTLC.Text = editRow["Табельный номер водителя"].ToString();
                dateStart_MTLC.Value = Convert.ToDateTime(editRow["Дата выезда"]);
                dateEnd_MTLC.Value = Convert.ToDateTime(editRow["Дата прибытия"]);
                textBoxRoute_MTLC.Text = editRow["Маршрут"].ToString();
                numericDistance_MTLC.Value = Convert.ToDecimal(editRow["Расстояние"]);
                numericFuelTrip_MTLC.Value = Convert.ToDecimal(editRow["Расход топлива"]);
                numericWeight_MTLC.Value = Convert.ToDecimal(editRow["Масса груза"]);
            }
        }

        // ================= SAVE =================

        private void buttonSave_MTLC_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
            {
                MessageBox.Show("Заполните все обязательные поля", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable table = tableType switch
            {
                TableType_MTLC.Cars => carsTable,
                TableType_MTLC.Drivers => driversTable,
                _ => tripsTable
            };

            DataRow row = editMode == EditMode_MTLC.Add ? table.NewRow() : editRow;

            if (tableType == TableType_MTLC.Cars)
            {
                row["Номер"] = labelCarId_MTLC.Text;
                row["Марка"] = textBoxBrand_MTLC.Text;
                row["Состояние"] = checkedListBoxState_MTLC.CheckedItems[0].ToString();
                row["Местонахождение"] = textBoxLocation_MTLC.Text;
                row["Средняя скорость"] = numericSpeed_MTLC.Value;
                row["Грузоподъёмность"] = numericLoad_MTLC.Value;
                row["Расход топлива"] = numericFuel_MTLC.Value;
            }
            else if (tableType == TableType_MTLC.Drivers)
            {
                row["Табельный номер"] = labelDriverId_MTLC.Text;
                row["Фамилия"] = textBoxLastName_MTLC.Text;
                row["Имя"] = textBoxFirstName_MTLC.Text;
                row["Отчество"] = textBoxMiddleName_MTLC.Text;
                row["Дата рождения"] = dateBirth_MTLC.Value.ToString("yyyy-MM-dd");
                row["Стаж"] = numericExperience_MTLC.Value;
                row["Оклад"] = numericSalary_MTLC.Value;
            }
            else
            {
                row["ID"] = labelTripId_MTLC.Text;
                row["Номер авто"] = comboCar_MTLC.Text;
                row["Табельный номер водителя"] = comboDriver_MTLC.Text;
                row["Дата выезда"] = dateStart_MTLC.Value.ToString("yyyy-MM-dd");
                row["Дата прибытия"] = dateEnd_MTLC.Value.ToString("yyyy-MM-dd");
                row["Маршрут"] = textBoxRoute_MTLC.Text;
                row["Расстояние"] = numericDistance_MTLC.Value;
                row["Расход топлива"] = numericFuelTrip_MTLC.Value;
                row["Масса груза"] = numericWeight_MTLC.Value;
            }

            if (editMode == EditMode_MTLC.Add)
                table.Rows.Add(row);

            DialogResult = DialogResult.OK;
            Close();
        }

        private bool ValidateFields()
        {
            if (tableType == TableType_MTLC.Cars)
                return !string.IsNullOrWhiteSpace(textBoxBrand_MTLC.Text)
                    && !string.IsNullOrWhiteSpace(textBoxLocation_MTLC.Text)
                    && checkedListBoxState_MTLC.CheckedItems.Count == 1;

            if (tableType == TableType_MTLC.Drivers)
                return !string.IsNullOrWhiteSpace(textBoxLastName_MTLC.Text)
                    && !string.IsNullOrWhiteSpace(textBoxFirstName_MTLC.Text)
                    && !string.IsNullOrWhiteSpace(textBoxMiddleName_MTLC.Text);

            return comboCar_MTLC.SelectedIndex >= 0
                && comboDriver_MTLC.SelectedIndex >= 0
                && !string.IsNullOrWhiteSpace(textBoxRoute_MTLC.Text);
        }

        private void buttonCancel_MTLC_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
