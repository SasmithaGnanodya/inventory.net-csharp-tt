
using System;
using System.Windows.Forms;

public class MainForm : Form
{
    private Button inventoryButton;
    private Button customerButton;
    private Button employeeButton;
    private Button supplierButton;

    public MainForm()
    {
        Text = "Main Menu";
        Size = new System.Drawing.Size(400, 350); // Increased size to accommodate new button
        StartPosition = FormStartPosition.CenterScreen;

        this.BackColor = InventoryManagementSystem.ThemeColors.Background;
        this.ForeColor = InventoryManagementSystem.ThemeColors.Foreground;

        this.FormBorderStyle = FormBorderStyle.FixedDialog;

        inventoryButton = new Button { Text = "Manage Inventory", Location = new System.Drawing.Point(50, 50), Width = 300, Height = 50 };
        customerButton = new Button { Text = "Manage Customers", Location = new System.Drawing.Point(50, 110), Width = 300, Height = 50 };
        employeeButton = new Button { Text = "Manage Employees", Location = new System.Drawing.Point(50, 170), Width = 300, Height = 50 };
        supplierButton = new Button { Text = "Manage Suppliers", Location = new System.Drawing.Point(50, 230), Width = 300, Height = 50 };

        inventoryButton.Click += (s, e) => new InventoryManagementForm().ShowDialog();
        customerButton.Click += (s, e) => new CustomerManagementForm().ShowDialog();
        employeeButton.Click += (s, e) => new EmployeeManagementForm().ShowDialog();
        supplierButton.Click += (s, e) => new SupplierManagementForm().ShowDialog();

        // Apply dark theme to controls
        inventoryButton.BackColor = InventoryManagementSystem.ThemeColors.Accent;
        inventoryButton.ForeColor = InventoryManagementSystem.ThemeColors.ControlForeground;
        inventoryButton.FlatStyle = FlatStyle.Flat;
        inventoryButton.FlatAppearance.BorderColor = InventoryManagementSystem.ThemeColors.Accent;

        customerButton.BackColor = InventoryManagementSystem.ThemeColors.Accent;
        customerButton.ForeColor = InventoryManagementSystem.ThemeColors.ControlForeground;
        customerButton.FlatStyle = FlatStyle.Flat;
        customerButton.FlatAppearance.BorderColor = InventoryManagementSystem.ThemeColors.Accent;

        employeeButton.BackColor = InventoryManagementSystem.ThemeColors.Accent;
        employeeButton.ForeColor = InventoryManagementSystem.ThemeColors.ControlForeground;
        employeeButton.FlatStyle = FlatStyle.Flat;
        employeeButton.FlatAppearance.BorderColor = InventoryManagementSystem.ThemeColors.Accent;

        supplierButton.BackColor = InventoryManagementSystem.ThemeColors.Accent;
        supplierButton.ForeColor = InventoryManagementSystem.ThemeColors.ControlForeground;
        supplierButton.FlatStyle = FlatStyle.Flat;
        supplierButton.FlatAppearance.BorderColor = InventoryManagementSystem.ThemeColors.Accent;

        this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));

        inventoryButton.MouseEnter += (s, e) => inventoryButton.BackColor = InventoryManagementSystem.ThemeColors.ButtonHover;
        inventoryButton.MouseLeave += (s, e) => inventoryButton.BackColor = InventoryManagementSystem.ThemeColors.Accent;

        customerButton.MouseEnter += (s, e) => customerButton.BackColor = InventoryManagementSystem.ThemeColors.ButtonHover;
        customerButton.MouseLeave += (s, e) => customerButton.BackColor = InventoryManagementSystem.ThemeColors.Accent;

        employeeButton.MouseEnter += (s, e) => employeeButton.BackColor = InventoryManagementSystem.ThemeColors.ButtonHover;
        employeeButton.MouseLeave += (s, e) => employeeButton.BackColor = InventoryManagementSystem.ThemeColors.Accent;

        supplierButton.MouseEnter += (s, e) => supplierButton.BackColor = InventoryManagementSystem.ThemeColors.ButtonHover;
        supplierButton.MouseLeave += (s, e) => supplierButton.BackColor = InventoryManagementSystem.ThemeColors.Accent;

        Controls.Add(inventoryButton);
        Controls.Add(customerButton);
        Controls.Add(employeeButton);
        Controls.Add(supplierButton);
    }

    
}
