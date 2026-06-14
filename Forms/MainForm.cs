namespace CaféManagement
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            this.Text = "Café Management System";
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void InitializeComponent()
        {
            // Main Menu Strip
            var menuStrip = new MenuStrip();
            var fileMenu = new ToolStripMenuItem("&File");
            var exitItem = new ToolStripMenuItem("E&xit", null, (s, e) => this.Close());
            fileMenu.DropDownItems.Add(exitItem);
            menuStrip.Items.Add(fileMenu);

            // Main Panels
            var leftPanel = new Panel() { Width = 200, Dock = DockStyle.Left, BackColor = Color.LightGray };
            var mainPanel = new Panel() { Dock = DockStyle.Fill, BackColor = Color.White };

            // Navigation Buttons
            var btnOrders = new Button() { Text = "Orders", Top = 10, Left = 10, Width = 180, Height = 40 };
            var btnMenu = new Button() { Text = "Menu Items", Top = 60, Left = 10, Width = 180, Height = 40 };
            var btnCustomers = new Button() { Text = "Customers", Top = 110, Left = 10, Width = 180, Height = 40 };
            var btnReports = new Button() { Text = "Reports", Top = 160, Left = 10, Width = 180, Height = 40 };

            leftPanel.Controls.Add(btnOrders);
            leftPanel.Controls.Add(btnMenu);
            leftPanel.Controls.Add(btnCustomers);
            leftPanel.Controls.Add(btnReports);

            // Welcome Label
            var welcomeLabel = new Label()
            {
                Text = "Welcome to Café Management System",
                AutoSize = true,
                Font = new Font("Arial", 16, FontStyle.Bold),
                Location = new Point(50, 50)
            };
            mainPanel.Controls.Add(welcomeLabel);

            this.Controls.Add(menuStrip);
            this.Controls.Add(mainPanel);
            this.Controls.Add(leftPanel);
        }
    }
}