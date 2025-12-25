using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using formMain_MTLC_Lib;

namespace formMain_MTLC
{
    public partial class FormMain : Form
    {
        private readonly DataService dataService_MTLC = new DataService();

        private DataTable currentTable_MTLC;
        private string currentSearchColumn_MTLC = string.Empty;

        private DataTable carsTable_MTLC;
        private DataTable driversTable_MTLC;
        private DataTable tripsTable_MTLC;

        private const string CarsPath_MTLC =
            @"C:\samueltenkeu-rgb\Tyuiu.TenkeumiaffoSL.Sprint7\files\csv\Cars.csv";
        private const string DriversPath_MTLC =
            @"C:\samueltenkeu-rgb\Tyuiu.TenkeumiaffoSL.Sprint7\files\csv\Drivers.csv";
        private const string TripsPath_MTLC =
            @"C:\samueltenkeu-rgb\Tyuiu.TenkeumiaffoSL.Sprint7\files\csv\Trips.csv";

        public FormMain()
        {
            InitializeComponent();
            Text = "Автотранспортное предприятие";

            LoadAllTables_MTLC();
            ShowCars_MTLC();
        }
        private void menuUserGuide_MTLC_Click(object sender, EventArgs e)
        {
            using var guide = new FormUserGuide_MTLC();
            guide.ShowDialog(this);
        }

        // ================= ЗАГРУЗКА ВСЕХ ТАБЛИЦ =================

        private void LoadAllTables_MTLC()
        {
            carsTable_MTLC = dataService_MTLC.LoadCsv(
                CarsPath_MTLC,
                new[]
                {
                    "Номер", "Марка", "Состояние",
                    "Местонахождение", "Средняя скорость",
                    "Грузоподъёмность", "Расход топлива"
                });

            driversTable_MTLC = dataService_MTLC.LoadCsv(
                DriversPath_MTLC,
                new[]
                {
                    "Табельный номер", "Фамилия", "Имя",
                    "Отчество", "Дата рождения",
                    "Стаж", "Оклад"
                });

            tripsTable_MTLC = dataService_MTLC.LoadCsv(
                TripsPath_MTLC,
                new[]
                {
                    "ID", "Номер авто", "Табельный номер водителя",
                    "Дата выезда", "Дата прибытия",
                    "Маршрут", "Расстояние",
                    "Расход топлива", "Масса груза"
                });
        }

        // ================= ПОКАЗ ТАБЛИЦ =================

        private void ShowCars_MTLC()
        {
            currentTable_MTLC = carsTable_MTLC;
            dataGridViewMain_MTLC.DataSource = currentTable_MTLC;

            currentSearchColumn_MTLC = "Марка";
            labelCurrentTable_MTLC.Text = "Текущая таблица: Cars | Поиск по полю: Марка";
            SetMenuChecked_MTLC(menuItemCars_MTLC);
        }

        private void ShowDrivers_MTLC()
        {
            currentTable_MTLC = driversTable_MTLC;
            dataGridViewMain_MTLC.DataSource = currentTable_MTLC;

            currentSearchColumn_MTLC = "Фамилия";
            labelCurrentTable_MTLC.Text = "Текущая таблица: Drivers | Поиск по полю: Фамилия";
            SetMenuChecked_MTLC(menuItemDrivers_MTLC);
        }

        private void ShowTrips_MTLC()
        {
            currentTable_MTLC = tripsTable_MTLC;
            dataGridViewMain_MTLC.DataSource = currentTable_MTLC;

            currentSearchColumn_MTLC = "Маршрут";
            labelCurrentTable_MTLC.Text = "Текущая таблица: Trips | Поиск по полю: Маршрут";
            SetMenuChecked_MTLC(menuItemTrips_MTLC);
        }

        // ================= CRUD =================

        private TableType_MTLC GetCurrentTableType_MTLC()
        {
            if (menuItemCars_MTLC.Checked) return TableType_MTLC.Cars;
            if (menuItemDrivers_MTLC.Checked) return TableType_MTLC.Drivers;
            return TableType_MTLC.Trips;
        }

        private void menuItemAdd_MTLC_Click(object sender, EventArgs e)
        {
            using var form = new FormEdit_MTLC(
                GetCurrentTableType_MTLC(),
                EditMode_MTLC.Add,
                carsTable_MTLC,
                driversTable_MTLC,
                tripsTable_MTLC);

            if (form.ShowDialog() == DialogResult.OK)
            {
                dataGridViewMain_MTLC.Refresh();
                SaveCurrentTableToCsv_MTLC();
            }
        }

        private void menuItemEdit_MTLC_Click(object sender, EventArgs e)
        {
            if (dataGridViewMain_MTLC.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для изменения");
                return;
            }

            DataRow row =
                ((DataRowView)dataGridViewMain_MTLC.CurrentRow.DataBoundItem).Row;

            using var form = new FormEdit_MTLC(
                GetCurrentTableType_MTLC(),
                EditMode_MTLC.Edit,
                carsTable_MTLC,
                driversTable_MTLC,
                tripsTable_MTLC,
                row);

            if (form.ShowDialog() == DialogResult.OK)
            {
                dataGridViewMain_MTLC.Refresh();
                SaveCurrentTableToCsv_MTLC();
            }
        }
        private void menuItemAbout_MTLC_Click(object sender, EventArgs e)
        {
            using FormAbout about = new FormAbout();
            about.ShowDialog(this);
        }

        private void menuItemDelete_MTLC_Click(object sender, EventArgs e)
        {
            if (dataGridViewMain_MTLC.CurrentRow == null) return;

            int index = dataGridViewMain_MTLC.CurrentRow.Index;
            currentTable_MTLC.Rows.RemoveAt(index);

            SaveCurrentTableToCsv_MTLC();
        }
        private void menuItemChart_MTLC_Click(object sender, EventArgs e)
        {
            if (currentTable_MTLC == null)
            {
                MessageBox.Show("Нет данных для построения графика");
                return;
            }

            using var form = new FormChart_MTLC(
                GetCurrentTableType_MTLC(),
                currentTable_MTLC.DefaultView);

            form.ShowDialog(this);
        }


        // ================= CSV =================

        private void SaveCurrentTableToCsv_MTLC()
        {
            if (menuItemCars_MTLC.Checked)
                dataService_MTLC.SaveCsv(CarsPath_MTLC, carsTable_MTLC);
            else if (menuItemDrivers_MTLC.Checked)
                dataService_MTLC.SaveCsv(DriversPath_MTLC, driversTable_MTLC);
            else
                dataService_MTLC.SaveCsv(TripsPath_MTLC, tripsTable_MTLC);
        }

        // ================= ПОИСК =================

        private void textBoxSearch_MTLC_TextChanged(object sender, EventArgs e)
        {
            if (currentTable_MTLC == null) return;

            currentTable_MTLC.DefaultView.RowFilter =
                $"[{currentSearchColumn_MTLC}] LIKE '%{textBoxSearch_MTLC.Text}%'";
        }

        private void buttonResetSearch_MTLC_Click(object sender, EventArgs e)
        {
            textBoxSearch_MTLC.Clear();
            currentTable_MTLC.DefaultView.RowFilter = string.Empty;
        }

        // ================= МЕНЮ =================

        private void menuItemCars_MTLC_Click(object sender, EventArgs e) => ShowCars_MTLC();
        private void menuItemDrivers_MTLC_Click(object sender, EventArgs e) => ShowDrivers_MTLC();
        private void menuItemTrips_MTLC_Click(object sender, EventArgs e) => ShowTrips_MTLC();
        private void menuItemExit_MTLC_Click(object sender, EventArgs e) => Close();
        private void menuFilter_Click(object sender, EventArgs e)
        {
            if (currentTable_MTLC == null)
                return;

            using var filterForm =
                new FormFilter_MTLC(GetCurrentTableType_MTLC());

            if (filterForm.ShowDialog() == DialogResult.OK)
            {
                DataView view = currentTable_MTLC.DefaultView;

                if (string.IsNullOrWhiteSpace(filterForm.ResultFilter))
                {
                    // 🔄 Сброс фильтра
                    view.RowFilter = string.Empty;
                }
                else
                {
                    // ✅ Применение фильтра
                    view.RowFilter = filterForm.ResultFilter;
                }
            }
        }
        private void menuItemStatistics_MTLC_Click(object sender, EventArgs e)
        {
            if (currentTable_MTLC == null || currentTable_MTLC.DefaultView.Count == 0)
            {
                MessageBox.Show("Нет данных для статистики");
                return;
            }

            string statText;
            string tableName;

            var view = currentTable_MTLC.DefaultView;

            if (menuItemCars_MTLC.Checked)
            {
                tableName = "Cars";

                int count = view.Count;

                string popularBrand = view.ToTable()
                    .AsEnumerable()
                    .GroupBy(r => r["Марка"].ToString())
                    .OrderByDescending(g => g.Count())
                    .First().Key;

                string popularLocation = view.ToTable()
                    .AsEnumerable()
                    .GroupBy(r => r["Местонахождение"].ToString())
                    .OrderByDescending(g => g.Count())
                    .First().Key;

                decimal maxSpeed = view.ToTable().AsEnumerable()
                    .Max(r => Convert.ToDecimal(r["Средняя скорость"]));

                decimal minSpeed = view.ToTable().AsEnumerable()
                    .Min(r => Convert.ToDecimal(r["Средняя скорость"]));

                decimal maxFuel = view.ToTable().AsEnumerable()
                    .Max(r => Convert.ToDecimal(r["Расход топлива"]));

                statText =
        $@"Статистика по таблице Cars

Количество записей: {count}
Популярная марка: {popularBrand}
Популярное местонахождение: {popularLocation}
Максимальная средняя скорость: {maxSpeed}
Минимальная средняя скорость: {minSpeed}
Максимальный расход топлива: {maxFuel}";
            }
            else if (menuItemDrivers_MTLC.Checked)
            {
                tableName = "Drivers";

                int count = view.Count;

                decimal minExp = view.ToTable().AsEnumerable()
                    .Min(r => Convert.ToDecimal(r["Стаж"]));

                decimal maxExp = view.ToTable().AsEnumerable()
                    .Max(r => Convert.ToDecimal(r["Стаж"]));

                decimal avgExp = view.ToTable().AsEnumerable()
                    .Average(r => Convert.ToDecimal(r["Стаж"]));

                decimal minSalary = view.ToTable().AsEnumerable()
                    .Min(r => Convert.ToDecimal(r["Оклад"]));

                decimal maxSalary = view.ToTable().AsEnumerable()
                    .Max(r => Convert.ToDecimal(r["Оклад"]));

                decimal avgSalary = view.ToTable().AsEnumerable()
                    .Average(r => Convert.ToDecimal(r["Оклад"]));

                statText =
        $@"Статистика по таблице Drivers

Количество записей: {count}
Минимальный стаж: {minExp}
Максимальный стаж: {maxExp}
Средний стаж: {avgExp:F2}

Минимальный оклад: {minSalary}
Максимальный оклад: {maxSalary}
Средний оклад: {avgSalary:F2}";
            }
            else
            {
                tableName = "Trips";

                int count = view.Count;

                DateTime lastArrival = view.ToTable().AsEnumerable()
                    .Max(r => Convert.ToDateTime(r["Дата прибытия"]));

                string popularRoute = view.ToTable().AsEnumerable()
                    .GroupBy(r => r["Маршрут"].ToString())
                    .OrderByDescending(g => g.Count())
                    .First().Key;

                decimal minDist = view.ToTable().AsEnumerable()
                    .Min(r => Convert.ToDecimal(r["Расстояние"]));

                decimal maxDist = view.ToTable().AsEnumerable()
                    .Max(r => Convert.ToDecimal(r["Расстояние"]));

                decimal maxFuel = view.ToTable().AsEnumerable()
                    .Max(r => Convert.ToDecimal(r["Расход топлива"]));

                decimal minWeight = view.ToTable().AsEnumerable()
                    .Min(r => Convert.ToDecimal(r["Масса груза"]));

                decimal maxWeight = view.ToTable().AsEnumerable()
                    .Max(r => Convert.ToDecimal(r["Масса груза"]));

                statText =
        $@"Статистика по таблице Trips

Количество записей: {count}
Последняя дата прибытия: {lastArrival:dd.MM.yyyy}
Популярный маршрут: {popularRoute}

Минимальное расстояние: {minDist}
Максимальное расстояние: {maxDist}
Максимальный расход топлива: {maxFuel}

Минимальная масса груза: {minWeight}
Максимальная масса груза: {maxWeight}";
            }

            var result = MessageBox.Show(
                statText + "\n\nСохранить статистику?",
                "Статистика",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

            if (result == DialogResult.Yes)
            {
                using SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "Текстовые файлы (*.txt)|*.txt",
                    FileName = $"Статистика_{tableName}_{DateTime.Now:yyyyMMdd}.txt"
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    System.IO.File.WriteAllText(sfd.FileName, statText);
                }
            }
        }
        private void menuItemExportCsv_MTLC_Click(object sender, EventArgs e)
        {
            if (currentTable_MTLC == null)
            {
                MessageBox.Show("Нет данных для экспорта");
                return;
            }

            string tableName =
                menuItemCars_MTLC.Checked ? "Cars" :
                menuItemDrivers_MTLC.Checked ? "Drivers" :
                "Trips";

            using SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "CSV файлы (*.csv)|*.csv",
                Title = "Экспорт таблицы в CSV",
                FileName = $"Export_{tableName}_{DateTime.Now:yyyy-MM-dd}.csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                ExportViewToCsv(currentTable_MTLC.DefaultView, sfd.FileName);

                MessageBox.Show(
                    "Экспорт успешно выполнен",
                    "Готово",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка экспорта:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void ExportViewToCsv(DataView view, string path)
        {
            using var writer = new System.IO.StreamWriter(path, false, System.Text.Encoding.UTF8);

            // ===== Заголовки =====
            var headers = view.Table.Columns
                .Cast<DataColumn>()
                .Select(c => c.ColumnName);

            writer.WriteLine(string.Join(";", headers));

            // ===== Данные (с учётом фильтра!) =====
            foreach (DataRowView rowView in view)
            {
                var values = rowView.Row.ItemArray
                    .Select(v => v.ToString());

                writer.WriteLine(string.Join(";", values));
            }
        }


        private void SetMenuChecked_MTLC(ToolStripMenuItem selected)
        {
            menuItemCars_MTLC.Checked = false;
            menuItemDrivers_MTLC.Checked = false;
            menuItemTrips_MTLC.Checked = false;
            selected.Checked = true;
        }
    }
}
