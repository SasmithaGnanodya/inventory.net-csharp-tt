
using System.Windows.Forms;

public class EmployeeForm : Form
{
    public TextBox nameTextBox, positionTextBox, salaryTextBox;
    private Button saveButton, cancelButton;

    public EmployeeForm(string title = "Add Employee")
    {
        Text = title;
        Size = new System.Drawing.Size(300, 250);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterScreen;
        MaximizeBox = false;

        this.BackColor = InventoryManagementSystem.ThemeColors.Background;
        this.ForeColor = InventoryManagementSystem.ThemeColors.Foreground;

        this.FormBorderStyle = FormBorderStyle.None;
        this.Padding = new Padding(1);

        Panel container = new Panel { Dock = DockStyle.Fill };
        Controls.Add(container);

        Label nameLabel = new Label { Text = "Name:", Width = 200, Dock = DockStyle.Top, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
        nameTextBox = new TextBox { Width = 200, Dock = DockStyle.Top };
        Label positionLabel = new Label { Text = "Position:", Width = 200, Dock = DockStyle.Top, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
        positionTextBox = new TextBox { Width = 200, Dock = DockStyle.Top };
        Label salaryLabel = new Label { Text = "Salary:", Width = 200, Dock = DockStyle.Top, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
        salaryTextBox = new TextBox { Width = 200, Dock = DockStyle.Top };
        saveButton = new Button { Text = "Save", Width = 90, Dock = DockStyle.Left, DialogResult = DialogResult.OK };
        cancelButton = new Button { Text = "Cancel", Width = 90, Dock = DockStyle.Right, DialogResult = DialogResult.Cancel };

        Panel buttonPanel = new Panel { Width = 200, Height = 30, Dock = DockStyle.Top };
        buttonPanel.Controls.Add(saveButton);
        buttonPanel.Controls.Add(cancelButton);

        container.Controls.Add(buttonPanel);
        container.Controls.Add(salaryTextBox);
        container.Controls.Add(salaryLabel);
        container.Controls.Add(positionTextBox);
        container.Controls.Add(positionLabel);
        container.Controls.Add(nameTextBox);
        container.Controls.Add(nameLabel);

        // Center the controls in the panel
        int controlCount = 7;
        int controlHeight = 30;
        int controlSpacing = 10;
        int totalControlHeight = (controlCount * controlHeight) + ((controlCount - 1) * controlSpacing);
        int topPadding = (container.Height - totalControlHeight) / 2;

        nameLabel.Margin = new Padding(0, topPadding, 0, 0);
        nameTextBox.Margin = new Padding(0, 0, 0, controlSpacing);
        positionLabel.Margin = new Padding(0, 0, 0, 0);
        positionTextBox.Margin = new Padding(0, 0, 0, controlSpacing);
        salaryLabel.Margin = new Padding(0, 0, 0, 0);
        salaryTextBox.Margin = new Padding(0, 0, 0, controlSpacing);
        buttonPanel.Margin = new Padding(0, 0, 0, 0);

        this.Paint += (s, e) =>
        {
            e.Graphics.DrawRectangle(new Pen(InventoryManagementSystem.ThemeColors.Accent, 1), this.ClientRectangle);
        };

        // Apply dark theme to controls
        nameTextBox.BackColor = InventoryManagementSystem.ThemeColors.ControlBackground;
        nameTextBox.ForeColor = InventoryManagementSystem.ThemeColors.ControlForeground;
        positionTextBox.BackColor = InventoryManagementSystem.ThemeColors.ControlBackground;
        positionTextBox.ForeColor = InventoryManagementSystem.ThemeColors.ControlForeground;
        salaryTextBox.BackColor = InventoryManagementSystem.ThemeColors.ControlBackground;
        salaryTextBox.ForeColor = InventoryManagementSystem.ThemeColors.ControlForeground;

        saveButton.BackColor = InventoryManagementSystem.ThemeColors.Accent;
        saveButton.ForeColor = InventoryManagementSystem.ThemeColors.ControlForeground;
        saveButton.FlatStyle = FlatStyle.Flat;
        saveButton.FlatAppearance.BorderColor = InventoryManagementSystem.ThemeColors.Accent;

        cancelButton.BackColor = InventoryManagementSystem.ThemeColors.Accent;
        cancelButton.ForeColor = InventoryManagementSystem.ThemeColors.ControlForeground;
        cancelButton.FlatStyle = FlatStyle.Flat;
        cancelButton.FlatAppearance.BorderColor = InventoryManagementSystem.ThemeColors.Accent;

        Controls.Add(new Label { Text = "Name:", Location = new System.Drawing.Point(50, 10), ForeColor = System.Drawing.Color.WhiteSmoke });
        Controls.Add(nameTextBox);
        Controls.Add(new Label { Text = "Position:", Location = new System.Drawing.Point(50, 50), ForeColor = System.Drawing.Color.WhiteSmoke });
        Controls.Add(positionTextBox);
        Controls.Add(new Label { Text = "Salary:", Location = new System.Drawing.Point(50, 90), ForeColor = System.Drawing.Color.WhiteSmoke });
        Controls.Add(salaryTextBox);
        Controls.Add(saveButton);
        Controls.Add(cancelButton);

        this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));

        saveButton.MouseEnter += (s, e) => saveButton.BackColor = InventoryManagementSystem.ThemeColors.ButtonHover;
        saveButton.MouseLeave += (s, e) => saveButton.BackColor = InventoryManagementSystem.ThemeColors.Accent;

        cancelButton.MouseEnter += (s, e) => cancelButton.BackColor = InventoryManagementSystem.ThemeColors.ButtonHover;
        cancelButton.MouseLeave += (s, e) => cancelButton.BackColor = InventoryManagementSystem.ThemeColors.Accent;
    }

    
}
