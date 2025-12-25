using System.Windows.Forms;

namespace formMain_MTLC
{
    partial class FormEdit_MTLC
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelCars_MTLC;
        private Panel panelDrivers_MTLC;
        private Panel panelTrips_MTLC;

        private Button buttonSave_MTLC;
        private Button buttonCancel_MTLC;

        private Label labelCarId_MTLC;
        private TextBox textBoxBrand_MTLC;
        private TextBox textBoxLocation_MTLC;
        private CheckedListBox checkedListBoxState_MTLC;
        private NumericUpDown numericSpeed_MTLC;
        private NumericUpDown numericLoad_MTLC;
        private NumericUpDown numericFuel_MTLC;

        private Label labelDriverId_MTLC;
        private TextBox textBoxLastName_MTLC;
        private TextBox textBoxFirstName_MTLC;
        private TextBox textBoxMiddleName_MTLC;
        private DateTimePicker dateBirth_MTLC;
        private NumericUpDown numericExperience_MTLC;
        private NumericUpDown numericSalary_MTLC;

        private Label labelTripId_MTLC;
        private ComboBox comboCar_MTLC;
        private ComboBox comboDriver_MTLC;
        private DateTimePicker dateStart_MTLC;
        private DateTimePicker dateEnd_MTLC;
        private TextBox textBoxRoute_MTLC;
        private NumericUpDown numericDistance_MTLC;
        private NumericUpDown numericFuelTrip_MTLC;
        private NumericUpDown numericWeight_MTLC;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelCars_MTLC = new Panel { Dock = DockStyle.Top, Height = 250 };
            panelDrivers_MTLC = new Panel { Dock = DockStyle.Top, Height = 250 };
            panelTrips_MTLC = new Panel { Dock = DockStyle.Top, Height = 300 };

            panelCars_MTLC.Controls.AddRange(new Control[]
            {
                new Label{Text="Номер авто",Left=10,Top=10},
                labelCarId_MTLC=new Label{Left=120,Top=10,Width=200},

                new Label{Text="Марка",Left=10,Top=40},
                textBoxBrand_MTLC=new TextBox{Left=120,Top=40,Width=200},

                new Label{Text="Состояние",Left=10,Top=70},
                checkedListBoxState_MTLC=new CheckedListBox{Left=120,Top=70,Width=200,Height=85},

                new Label{Text="Местонахождение",Left=10,Top=150},
                textBoxLocation_MTLC=new TextBox{Left=120,Top=150,Width=200},

                new Label{Text="Средняя скорость",Left=350,Top=40},
                numericSpeed_MTLC=new NumericUpDown{Left=520,Top=40},

                new Label{Text="Грузоподъёмность",Left=350,Top=70},
                numericLoad_MTLC=new NumericUpDown{Left=520,Top=70},

                new Label{Text="Расход топлива",Left=350,Top=100},
                numericFuel_MTLC=new NumericUpDown{Left=520,Top=100}
            });

            panelDrivers_MTLC.Controls.AddRange(new Control[]
            {
                new Label{Text="Табельный номер",Left=10,Top=10},
                labelDriverId_MTLC=new Label{Left=150,Top=10},

                new Label{Text="Фамилия",Left=10,Top=40},
                textBoxLastName_MTLC=new TextBox{Left=150,Top=40},

                new Label{Text="Имя",Left=10,Top=70},
                textBoxFirstName_MTLC=new TextBox{Left=150,Top=70},

                new Label{Text="Отчество",Left=10,Top=100},
                textBoxMiddleName_MTLC=new TextBox{Left=150,Top=100},

                new Label{Text="Дата рождения",Left=350,Top=40},
                dateBirth_MTLC=new DateTimePicker{Left=500,Top=40},

                new Label{Text="Стаж",Left=350,Top=70},
                numericExperience_MTLC=new NumericUpDown{Left=500,Top=70},

                new Label{Text="Оклад",Left=350,Top=100},
                numericSalary_MTLC=new NumericUpDown{Left=500,Top=100}
            });

            panelTrips_MTLC.Controls.AddRange(new Control[]
            {
                new Label{Text="ID рейса",Left=5,Top=10},
                labelTripId_MTLC=new Label{Left=100,Top=10},

                new Label{Text="Авто",Left=0,Top=40},
                comboCar_MTLC=new ComboBox{Left=100,Top=40,Width=200,DropDownStyle=ComboBoxStyle.DropDownList},

                new Label{Text="Водитель",Left=0,Top=70},
                comboDriver_MTLC=new ComboBox{Left=100,Top=70,Width=200,DropDownStyle=ComboBoxStyle.DropDownList},

                new Label{Text="Дата выезда",Left=350,Top=40},
                dateStart_MTLC=new DateTimePicker{Left=480,Top=40},

                new Label{Text="Дата прибытия",Left=350,Top=70},
                dateEnd_MTLC=new DateTimePicker{Left=480,Top=70},

                new Label{Text="Маршрут",Left=0,Top=110},
                textBoxRoute_MTLC=new TextBox{Left=100,Top=110,Width=450},

                new Label{Text="Расстояние",Left=0,Top=150},
                numericDistance_MTLC=new NumericUpDown{Left=100,Top=150},

                new Label{Text="Расход",Left=230,Top=150},
                numericFuelTrip_MTLC=new NumericUpDown{Left=330,Top=150},

                new Label{Text="Масса груза",Left=450,Top=150},
                numericWeight_MTLC=new NumericUpDown{Left=570,Top=150}
            });

            buttonSave_MTLC = new Button { Text = "Сохранить", Dock = DockStyle.Bottom, Height = 35 };
            buttonCancel_MTLC = new Button { Text = "Отмена", Dock = DockStyle.Bottom, Height = 35 };

            buttonSave_MTLC.Click += buttonSave_MTLC_Click;
            buttonCancel_MTLC.Click += buttonCancel_MTLC_Click;

            Controls.Add(panelTrips_MTLC);
            Controls.Add(panelDrivers_MTLC);
            Controls.Add(panelCars_MTLC);
            Controls.Add(buttonCancel_MTLC);
            Controls.Add(buttonSave_MTLC);

            ClientSize = new System.Drawing.Size(720, 600);
            StartPosition = FormStartPosition.CenterParent;
        }
    }
}
