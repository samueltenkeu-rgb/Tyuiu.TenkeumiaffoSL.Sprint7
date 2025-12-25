using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace formMain_MTLC
{
    public partial class FormFilter_MTLC : Form
    {
        private readonly TableType_MTLC tableType;

        public string ResultFilter { get; private set; }

        public FormFilter_MTLC(TableType_MTLC type)
        {
            InitializeComponent();

            tableType = type;

            InitForm();
            LoadSavedFilter();
            LoadControlsState(); // ⭐ ВОССТАНОВЛЕНИЕ
        }

        // ================= INIT =================

        private void InitForm()
        {
            panelCars.Visible = false;
            panelDrivers.Visible = false;
            panelTrips.Visible = false;

            switch (tableType)
            {
                case TableType_MTLC.Cars:
                    panelCars.Visible = true;
                    InitCars();
                    break;

                case TableType_MTLC.Drivers:
                    panelDrivers.Visible = true;
                    InitDrivers();
                    break;

                case TableType_MTLC.Trips:
                    panelTrips.Visible = true;
                    InitTrips();
                    break;
            }
        }

        private void LoadSavedFilter()
        {
            ResultFilter = tableType switch
            {
                TableType_MTLC.Cars => FilterState_MTLC.CarsFilter,
                TableType_MTLC.Drivers => FilterState_MTLC.DriversFilter,
                _ => FilterState_MTLC.TripsFilter
            };
        }

        // ================= LOAD CONTROLS =================

        private void LoadControlsState()
        {
            if (tableType == TableType_MTLC.Cars)
            {
                textCarNumber.Text = FilterState_MTLC.CarNumber;
                textBrand.Text = FilterState_MTLC.Brand;

                for (int i = 0; i < checkedState.Items.Count; i++)
                    checkedState.SetItemChecked(i, FilterState_MTLC.CarStates[i]);

                numSpeedFrom.Value = FilterState_MTLC.SpeedFrom;
                numSpeedTo.Value = FilterState_MTLC.SpeedTo;
                numLoadFrom.Value = FilterState_MTLC.LoadFrom;
                numLoadTo.Value = FilterState_MTLC.LoadTo;
                numFuelFrom.Value = FilterState_MTLC.FuelFrom;
                numFuelTo.Value = FilterState_MTLC.FuelTo;
            }
            else if (tableType == TableType_MTLC.Drivers)
            {
                numDriverFrom.Value = FilterState_MTLC.DriverFrom;
                numDriverTo.Value = FilterState_MTLC.DriverTo;
                textLastName.Text = FilterState_MTLC.LastName;
                textFirstName.Text = FilterState_MTLC.FirstName;
                textMiddleName.Text = FilterState_MTLC.MiddleName;

                if (FilterState_MTLC.BirthFrom.HasValue)
                    dateBirthFrom.Value = FilterState_MTLC.BirthFrom.Value;
                if (FilterState_MTLC.BirthTo.HasValue)
                    dateBirthTo.Value = FilterState_MTLC.BirthTo.Value;

                numExpFrom.Value = FilterState_MTLC.ExpFrom;
                numExpTo.Value = FilterState_MTLC.ExpTo;
                numSalaryFrom.Value = FilterState_MTLC.SalaryFrom;
                numSalaryTo.Value = FilterState_MTLC.SalaryTo;
            }
            else
            {
                numTripFrom.Value = FilterState_MTLC.TripFrom;
                numTripTo.Value = FilterState_MTLC.TripTo;
                textCar.Text = FilterState_MTLC.TripCar;
                textRoute.Text = FilterState_MTLC.Route;

                if (FilterState_MTLC.StartFrom.HasValue)
                    dateStartFrom.Value = FilterState_MTLC.StartFrom.Value;
                if (FilterState_MTLC.EndTo.HasValue)
                    dateEndTo.Value = FilterState_MTLC.EndTo.Value;

                numDistFrom.Value = FilterState_MTLC.DistFrom;
                numDistTo.Value = FilterState_MTLC.DistTo;
                numFuelTripFrom.Value = FilterState_MTLC.FuelTripFrom;
                numFuelTripTo.Value = FilterState_MTLC.FuelTripTo;
                numWeightFrom.Value = FilterState_MTLC.WeightFrom;
                numWeightTo.Value = FilterState_MTLC.WeightTo;
            }
        }

        // ================= CARS =================

        private void InitCars()
        {
            checkedState.Items.Clear();
            checkedState.Items.AddRange(new object[]
            {
                "Исправен",
                "Требует ТО",
                "Требует ремонта"
            });
        }

        private void InitDrivers() { }
        private void InitTrips() { }

        // ================= APPLY =================

        private void buttonApply_Click(object sender, EventArgs e)
        {
            SaveControlsState(); // ⭐ СОХРАНЕНИЕ

            ResultFilter = tableType switch
            {
                TableType_MTLC.Cars => BuildCarsFilter(),
                TableType_MTLC.Drivers => BuildDriversFilter(),
                _ => BuildTripsFilter()
            };

            SaveFilter();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void SaveControlsState()
        {
            if (tableType == TableType_MTLC.Cars)
            {
                FilterState_MTLC.CarNumber = textCarNumber.Text;
                FilterState_MTLC.Brand = textBrand.Text;

                for (int i = 0; i < checkedState.Items.Count; i++)
                    FilterState_MTLC.CarStates[i] = checkedState.GetItemChecked(i);

                FilterState_MTLC.SpeedFrom = numSpeedFrom.Value;
                FilterState_MTLC.SpeedTo = numSpeedTo.Value;
                FilterState_MTLC.LoadFrom = numLoadFrom.Value;
                FilterState_MTLC.LoadTo = numLoadTo.Value;
                FilterState_MTLC.FuelFrom = numFuelFrom.Value;
                FilterState_MTLC.FuelTo = numFuelTo.Value;
            }
            else if (tableType == TableType_MTLC.Drivers)
            {
                FilterState_MTLC.DriverFrom = numDriverFrom.Value;
                FilterState_MTLC.DriverTo = numDriverTo.Value;
                FilterState_MTLC.LastName = textLastName.Text;
                FilterState_MTLC.FirstName = textFirstName.Text;
                FilterState_MTLC.MiddleName = textMiddleName.Text;
                FilterState_MTLC.BirthFrom = dateBirthFrom.Value;
                FilterState_MTLC.BirthTo = dateBirthTo.Value;
                FilterState_MTLC.ExpFrom = numExpFrom.Value;
                FilterState_MTLC.ExpTo = numExpTo.Value;
                FilterState_MTLC.SalaryFrom = numSalaryFrom.Value;
                FilterState_MTLC.SalaryTo = numSalaryTo.Value;
            }
            else
            {
                FilterState_MTLC.TripFrom = numTripFrom.Value;
                FilterState_MTLC.TripTo = numTripTo.Value;
                FilterState_MTLC.TripCar = textCar.Text;
                FilterState_MTLC.Route = textRoute.Text;
                FilterState_MTLC.StartFrom = dateStartFrom.Value;
                FilterState_MTLC.EndTo = dateEndTo.Value;
                FilterState_MTLC.DistFrom = numDistFrom.Value;
                FilterState_MTLC.DistTo = numDistTo.Value;
                FilterState_MTLC.FuelTripFrom = numFuelTripFrom.Value;
                FilterState_MTLC.FuelTripTo = numFuelTripTo.Value;
                FilterState_MTLC.WeightFrom = numWeightFrom.Value;
                FilterState_MTLC.WeightTo = numWeightTo.Value;
            }
        }

        // ================= RESET =================

        private void buttonReset_Click(object sender, EventArgs e)
        {
            if (tableType == TableType_MTLC.Cars)
                FilterState_MTLC.ClearCars();
            else if (tableType == TableType_MTLC.Drivers)
                FilterState_MTLC.ClearDrivers();
            else
                FilterState_MTLC.ClearTrips();

            ResultFilter = string.Empty;

            DialogResult = DialogResult.OK;
            Close();
        }


private string BuildCarsFilter()
        {
            var sb = new StringBuilder();

            // ===== НОМЕР =====
            if (!string.IsNullOrWhiteSpace(textCarNumber.Text))
                sb.Append($"Номер LIKE '%{textCarNumber.Text}%' AND ");

            // ===== МАРКА =====
            if (!string.IsNullOrWhiteSpace(textBrand.Text))
                sb.Append($"Марка LIKE '%{textBrand.Text}%' AND ");

            // ===== СОСТОЯНИЕ =====
            if (checkedState != null && checkedState.CheckedItems.Count > 0)
            {
                var states = checkedState.CheckedItems
                    .Cast<string>()
                    .Select(s => $"Состояние = '{s}'");

                sb.Append("(" + string.Join(" OR ", states) + ") AND ");
            }

            // ===== СРЕДНЯЯ СКОРОСТЬ =====
            if (numSpeedFrom.Value > 0 || numSpeedTo.Value > 0)
            {
                decimal from = numSpeedFrom.Value;
                decimal to = numSpeedTo.Value == 0 ? decimal.MaxValue : numSpeedTo.Value;

                sb.Append($"CONVERT([Средняя скорость], 'System.Decimal') >= {from} AND ");
                sb.Append($"CONVERT([Средняя скорость], 'System.Decimal') <= {to} AND ");
            }

            // ===== ГРУЗОПОДЪЁМНОСТЬ =====
            if (numLoadFrom.Value > 0 || numLoadTo.Value > 0)
            {
                decimal from = numLoadFrom.Value;
                decimal to = numLoadTo.Value == 0 ? decimal.MaxValue : numLoadTo.Value;

                sb.Append($"CONVERT([Грузоподъёмность], 'System.Decimal') >= {from} AND ");
                sb.Append($"CONVERT([Грузоподъёмность], 'System.Decimal') <= {to} AND ");
            }

            // ===== РАСХОД ТОПЛИВА =====
            if (numFuelFrom.Value > 0 || numFuelTo.Value > 0)
            {
                decimal from = numFuelFrom.Value;
                decimal to = numFuelTo.Value == 0 ? decimal.MaxValue : numFuelTo.Value;

                sb.Append($"CONVERT([Расход топлива], 'System.Decimal') >= {from} AND ");
                sb.Append($"CONVERT([Расход топлива], 'System.Decimal') <= {to} AND ");
            }

            return TrimAnd(sb);
        }


        private string BuildDriversFilter()
        {
            var sb = new StringBuilder();

            // ===== ТАБЕЛЬНЫЙ НОМЕР =====
            if (numDriverFrom.Value > 0 || numDriverTo.Value > 0)
            {
                decimal from = numDriverFrom.Value;
                decimal to = numDriverTo.Value == 0 ? decimal.MaxValue : numDriverTo.Value;

                sb.Append($"CONVERT([Табельный номер], 'System.Decimal') >= {from} AND ");
                sb.Append($"CONVERT([Табельный номер], 'System.Decimal') <= {to} AND ");
            }

            // ===== ФИО =====
            if (!string.IsNullOrWhiteSpace(textLastName.Text))
                sb.Append($"Фамилия LIKE '%{textLastName.Text}%' AND ");

            if (!string.IsNullOrWhiteSpace(textFirstName.Text))
                sb.Append($"Имя LIKE '%{textFirstName.Text}%' AND ");

            if (!string.IsNullOrWhiteSpace(textMiddleName.Text))
                sb.Append($"Отчество LIKE '%{textMiddleName.Text}%' AND ");

            // ===== ДАТА РОЖДЕНИЯ =====
            if (dateBirthFrom.Value.Date != DateTime.Today ||
                dateBirthTo.Value.Date != DateTime.Today)
            {
                sb.Append($"[Дата рождения] >= #{dateBirthFrom.Value:yyyy-MM-dd}# AND ");
                sb.Append($"[Дата рождения] <= #{dateBirthTo.Value:yyyy-MM-dd}# AND ");
            }

            // ===== СТАЖ =====
            if (numExpFrom.Value > 0 || numExpTo.Value > 0)
            {
                decimal from = numExpFrom.Value;
                decimal to = numExpTo.Value == 0 ? decimal.MaxValue : numExpTo.Value;

                sb.Append($"CONVERT(Стаж, 'System.Decimal') >= {from} AND ");
                sb.Append($"CONVERT(Стаж, 'System.Decimal') <= {to} AND ");
            }

            // ===== ОКЛАД =====
            if (numSalaryFrom.Value > 0 || numSalaryTo.Value > 0)
            {
                decimal from = numSalaryFrom.Value;
                decimal to = numSalaryTo.Value == 0 ? decimal.MaxValue : numSalaryTo.Value;

                sb.Append($"CONVERT(Оклад, 'System.Decimal') >= {from} AND ");
                sb.Append($"CONVERT(Оклад, 'System.Decimal') <= {to} AND ");
            }

            return TrimAnd(sb);
        }

        private string BuildTripsFilter()
        {
            var sb = new StringBuilder();

            // ===== ID =====
            if (numTripFrom.Value > 0 || numTripTo.Value > 0)
            {
                decimal from = numTripFrom.Value;
                decimal to = numTripTo.Value == 0 ? decimal.MaxValue : numTripTo.Value;

                sb.Append($"CONVERT(ID, 'System.Decimal') >= {from} AND ");
                sb.Append($"CONVERT(ID, 'System.Decimal') <= {to} AND ");
            }

            // ===== НОМЕР АВТО =====
            if (!string.IsNullOrWhiteSpace(textCar.Text))
                sb.Append($"[Номер авто] LIKE '%{textCar.Text}%' AND ");

            // ===== ДАТЫ =====
            if (dateStartFrom.Value.Date != DateTime.Today ||
                dateEndTo.Value.Date != DateTime.Today)
            {
                sb.Append($"[Дата выезда] >= #{dateStartFrom.Value:yyyy-MM-dd}# AND ");
                sb.Append($"[Дата прибытия] <= #{dateEndTo.Value:yyyy-MM-dd}# AND ");
            }

            // ===== МАРШРУТ =====
            if (!string.IsNullOrWhiteSpace(textRoute.Text))
                sb.Append($"Маршрут LIKE '%{textRoute.Text}%' AND ");

            // ===== РАССТОЯНИЕ =====
            if (numDistFrom.Value > 0 || numDistTo.Value > 0)
            {
                decimal from = numDistFrom.Value;
                decimal to = numDistTo.Value == 0 ? decimal.MaxValue : numDistTo.Value;

                sb.Append($"CONVERT(Расстояние, 'System.Decimal') >= {from} AND ");
                sb.Append($"CONVERT(Расстояние, 'System.Decimal') <= {to} AND ");
            }

            // ===== РАСХОД ТОПЛИВА =====
            if (numFuelTripFrom.Value > 0 || numFuelTripTo.Value > 0)
            {
                decimal from = numFuelTripFrom.Value;
                decimal to = numFuelTripTo.Value == 0 ? decimal.MaxValue : numFuelTripTo.Value;

                sb.Append($"CONVERT([Расход топлива], 'System.Decimal') >= {from} AND ");
                sb.Append($"CONVERT([Расход топлива], 'System.Decimal') <= {to} AND ");
            }

            // ===== МАССА ГРУЗА =====
            if (numWeightFrom.Value > 0 || numWeightTo.Value > 0)
            {
                decimal from = numWeightFrom.Value;
                decimal to = numWeightTo.Value == 0 ? decimal.MaxValue : numWeightTo.Value;

                sb.Append($"CONVERT([Масса груза], 'System.Decimal') >= {from} AND ");
                sb.Append($"CONVERT([Масса груза], 'System.Decimal') <= {to} AND ");
            }

            return TrimAnd(sb);
        }
        private void SaveFilter()
        {
            switch (tableType)
            {
                case TableType_MTLC.Cars:
                    FilterState_MTLC.CarsFilter = ResultFilter;
                    break;

                case TableType_MTLC.Drivers:
                    FilterState_MTLC.DriversFilter = ResultFilter;
                    break;

                case TableType_MTLC.Trips:
                    FilterState_MTLC.TripsFilter = ResultFilter;
                    break;
            }
        }


        private static string TrimAnd(StringBuilder sb)
        {
            return sb.Length > 5
                ? sb.ToString(0, sb.Length - 5)
                : string.Empty;
        }
    }
}
