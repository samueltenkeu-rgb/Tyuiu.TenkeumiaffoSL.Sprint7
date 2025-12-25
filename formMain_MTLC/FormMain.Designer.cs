using System.Windows.Forms;

namespace formMain_MTLC
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        // ===== MENU =====
        private MenuStrip menuStripMain_MTLC;
        private ToolStripMenuItem menuItemMain_MTLC;
        private ToolStripMenuItem menuItemCars_MTLC;
        private ToolStripMenuItem menuItemDrivers_MTLC;
        private ToolStripMenuItem menuItemTrips_MTLC;
        private ToolStripMenuItem menuItemStatistics_MTLC;
        private ToolStripMenuItem menuItemChart_MTLC;


        private ToolStripMenuItem menuItemTools_MTLC;
        private ToolStripMenuItem menuItemAdd_MTLC;
        private ToolStripMenuItem menuItemEdit_MTLC;
        private ToolStripMenuItem menuItemDelete_MTLC;

        private ToolStripMenuItem menuItemFilter_MTLC;

        private ToolStripMenuItem menuItemAbout_MTLC;
        private ToolStripMenuItem menuItemExit_MTLC;
        private ToolStripMenuItem menuItemExportCsv_MTLC;
        private ToolStripMenuItem menuUserGuide_MTLC; private ToolStripMenuItem menuHelp_MTLC;


        // ===== TOP PANEL =====
        private Panel panelTop_MTLC;
        private FlowLayoutPanel flowSearch_MTLC;
        private Label labelCurrentTable_MTLC;
        private Label labelSearch_MTLC;
        private TextBox textBoxSearch_MTLC;
        private Button buttonResetSearch_MTLC;

        // ===== GRID =====
        private DataGridView dataGridViewMain_MTLC;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            // ================= MENU =================
            menuStripMain_MTLC = new MenuStrip();

            menuItemMain_MTLC = new ToolStripMenuItem("Главная");
            menuItemCars_MTLC = new ToolStripMenuItem("Cars", null, menuItemCars_MTLC_Click) { Checked = true };
            menuItemDrivers_MTLC = new ToolStripMenuItem("Drivers", null, menuItemDrivers_MTLC_Click);
            menuItemTrips_MTLC = new ToolStripMenuItem("Trips", null, menuItemTrips_MTLC_Click);

            // === Tools ===
            menuItemTools_MTLC = new ToolStripMenuItem("Инструменты");
            menuItemAdd_MTLC = new ToolStripMenuItem("Добавить", null, menuItemAdd_MTLC_Click);
            menuItemEdit_MTLC = new ToolStripMenuItem("Изменить", null, menuItemEdit_MTLC_Click);
            menuItemDelete_MTLC = new ToolStripMenuItem("Удалить запись", null, menuItemDelete_MTLC_Click);
            menuItemFilter_MTLC = new ToolStripMenuItem("Фильтр", null, menuFilter_Click);
            menuItemStatistics_MTLC =
                new ToolStripMenuItem("Статистика", null, menuItemStatistics_MTLC_Click);
            menuItemExportCsv_MTLC =
    new ToolStripMenuItem("Экспорт в CSV", null, menuItemExportCsv_MTLC_Click);
            menuItemChart_MTLC =
    new ToolStripMenuItem("График", null, menuItemChart_MTLC_Click);


            menuItemTools_MTLC.DropDownItems.AddRange(new ToolStripItem[]
            {
                menuItemAdd_MTLC,
                menuItemEdit_MTLC,
                menuItemDelete_MTLC,
                menuItemStatistics_MTLC,
                    menuItemChart_MTLC,       

                    menuItemExportCsv_MTLC,
                new ToolStripSeparator(),

                menuItemFilter_MTLC
            });

            menuItemAbout_MTLC = new ToolStripMenuItem("О программе", null, menuItemAbout_MTLC_Click);


            menuHelp_MTLC = new ToolStripMenuItem("Справка");

            menuUserGuide_MTLC = new ToolStripMenuItem("Руководство пользователя");

            menuHelp_MTLC.DropDownItems.Add(menuUserGuide_MTLC);
            menuStripMain_MTLC.Items.Add(menuHelp_MTLC);

            menuUserGuide_MTLC.Click += menuUserGuide_MTLC_Click;

            menuItemExit_MTLC = new ToolStripMenuItem("Выход", null, menuItemExit_MTLC_Click);

            menuItemExit_MTLC = new ToolStripMenuItem("Выход", null, menuItemExit_MTLC_Click);

            // === DropDown Главная ===
            menuItemMain_MTLC.DropDownItems.AddRange(new ToolStripItem[]
            {
                menuItemCars_MTLC, 
                menuItemDrivers_MTLC,
                menuItemTrips_MTLC
            });

            // === Главное меню ===
            menuStripMain_MTLC.Items.AddRange(new ToolStripItem[]
            {
                menuItemMain_MTLC,
                menuItemTools_MTLC,menuHelp_MTLC,
                menuItemAbout_MTLC,
                menuItemExit_MTLC
            });

            menuStripMain_MTLC.Dock = DockStyle.Top;

            // ================= TOP PANEL =================
            panelTop_MTLC = new Panel
            {
                Dock = DockStyle.Top,
                Height = 45,
                Padding = new Padding(10, 8, 10, 8)
            };

            flowSearch_MTLC = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                WrapContents = false
            };

            labelCurrentTable_MTLC = new Label
            {
                AutoSize = true,
                Text = "Текущая таблица: Cars | Поиск по полю: Марка",
                Margin = new Padding(0, 6, 20, 0)
            };

            labelSearch_MTLC = new Label
            {
                AutoSize = true,
                Text = "Поиск:",
                Margin = new Padding(0, 6, 5, 0)
            };

            textBoxSearch_MTLC = new TextBox { Width = 220 };
            textBoxSearch_MTLC.TextChanged += textBoxSearch_MTLC_TextChanged;

            buttonResetSearch_MTLC = new Button
            {
                Text = "Сброс",
                Width = 100, Height=30,
                Margin = new Padding(10, 0, 0, 0)
            };
            buttonResetSearch_MTLC.Click += buttonResetSearch_MTLC_Click;

            flowSearch_MTLC.Controls.Add(labelCurrentTable_MTLC);
            flowSearch_MTLC.Controls.Add(labelSearch_MTLC);
            flowSearch_MTLC.Controls.Add(textBoxSearch_MTLC);
            flowSearch_MTLC.Controls.Add(buttonResetSearch_MTLC);

            panelTop_MTLC.Controls.Add(flowSearch_MTLC);

            // ================= DATAGRIDVIEW =================
            dataGridViewMain_MTLC = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            // ================= FORM =================
            Controls.Add(dataGridViewMain_MTLC);
            Controls.Add(panelTop_MTLC);
            Controls.Add(menuStripMain_MTLC);

            MainMenuStrip = menuStripMain_MTLC;
            ClientSize = new System.Drawing.Size(1100, 650);
            Text = "Автотранспортное предприятие";
        }
    }
}
