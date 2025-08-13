
using System.Windows.Forms;

public class SupplierForm : Form
{
    public TextBox nameTextBox, contactPersonTextBox, phoneTextBox, emailTextBox;
    private Button saveButton, cancelButton;

    public SupplierForm(string title = "Add Supplier")
    {
        Text = title;
        Size = new System.Drawing.Size(300, 300); // Slightly larger for more fields
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        MaximizeBox = false;

        this.BackColor = InventoryManagementSystem.ThemeColors.Background;
        this.ForeColor = InventoryManagementSystem.ThemeColors.Foreground;

        this.Padding = new Padding(1);

        Panel container = new Panel { Dock = DockStyle.Fill };
        Controls.Add(container);

        Label nameLabel = new Label { Text = "Name:", Width = 200, Dock = DockStyle.Top, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
        nameTextBox = new TextBox { Width = 200, Dock = DockStyle.Top };
        Label contactPersonLabel = new Label { Text = "Contact Person:", Width = 200, Dock = DockStyle.Top, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
        contactPersonTextBox = new TextBox { Width = 200, Dock = DockStyle.Top };
        Label phoneLabel = new Label { Text = "Phone:", Width = 200, Dock = DockStyle.Top, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
        phoneTextBox = new TextBox { Width = 200, Dock = DockStyle.Top };
        Label emailLabel = new Label { Text = "Email:", Width = 200, Dock = DockStyle.Top, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
        emailTextBox = new TextBox { Width = 200, Dock = DockStyle.Top };

        saveButton = new Button { Text = "Save", Width = 90, Dock = DockStyle.Left, DialogResult = DialogResult.OK };
        cancelButton = new Button { Text = "Cancel", Width = 90, Dock = DockStyle.Right, DialogResult = DialogResult.Cancel };

        Panel buttonPanel = new Panel { Width = 200, Height = 30, Dock = DockStyle.Top };
        buttonPanel.Controls.Add(saveButton);
        buttonPanel.Controls.Add(cancelButton);

        container.Controls.Add(buttonPanel);
        container.Controls.Add(emailTextBox);
        container.Controls.Add(emailLabel);
        container.Controls.Add(phoneTextBox);
        container.Controls.Add(phoneLabel);
        container.Controls.Add(contactPersonTextBox);
        container.Controls.Add(contactPersonLabel);
        container.Controls.Add(nameTextBox);
        container.Controls.Add(nameLabel);

        // Center the controls in the panel
        int controlCount = 9; // 4 labels, 4 textboxes, 1 button panel
        int controlHeight = 30;
        int controlSpacing = 10;
        int totalControlHeight = (controlCount * controlHeight) + ((controlCount - 1) * controlSpacing);
        int topPadding = (container.Height - totalControlHeight) / 2;

        nameLabel.Margin = new Padding(0, topPadding, 0, 0);
        nameTextBox.Margin = new Padding(0, 0, 0, controlSpacing);
        contactPersonLabel.Margin = new Padding(0, 0, 0, 0);
        contactPersonTextBox.Margin = new Padding(0, 0, 0, controlSpacing);
        phoneLabel.Margin = new Padding(0, 0, 0, 0);
        phoneTextBox.Margin = new Padding(0, 0, 0, controlSpacing);
        emailLabel.Margin = new Padding(0, 0, 0, 0);
        emailTextBox.Margin = new Padding(0, 0, 0, controlSpacing);
        buttonPanel.Margin = new Padding(0, 0, 0, 0);

        this.Paint += (s, e) =>
        {
            e.Graphics.DrawRectangle(new System.Drawing.Pen(InventoryManagementSystem.ThemeColors.Accent, 1), this.ClientRectangle);
        };

        // Apply dark theme to controls
        nameTextBox.BackColor = InventoryManagementSystem.ThemeColors.ControlBackground;
        nameTextBox.ForeColor = InventoryManagementSystem.ThemeColors.ControlForeground;
        contactPersonTextBox.BackColor = InventoryManagementSystem.ThemeColors.ControlBackground;
        contactPersonTextBox.ForeColor = InventoryManagementSystem.ThemeColors.ControlForeground;
        phoneTextBox.BackColor = InventoryManagementSystem.ThemeColors.ControlBackground;
        phoneTextBox.ForeColor = InventoryManagementSystem.ThemeColors.ControlForeground;
        emailTextBox.BackColor = InventoryManagementSystem.ThemeColors.ControlBackground;
        emailTextBox.ForeColor = InventoryManagementSystem.ThemeColors.ControlForeground;

        saveButton.BackColor = InventoryManagementSystem.ThemeColors.Accent;
        saveButton.ForeColor = InventoryManagementSystem.ThemeColors.ControlForeground;
        saveButton.FlatStyle = FlatStyle.Flat;
        saveButton.FlatAppearance.BorderColor = InventoryManagementSystem.ThemeColors.Accent;

        cancelButton.BackColor = InventoryManagementSystem.ThemeColors.Accent;
        cancelButton.ForeColor = InventoryManagementSystem.ThemeColors.ControlForeground;
        cancelButton.FlatStyle = FlatStyle.Flat;
        cancelButton.FlatAppearance.BorderColor = InventoryManagementSystem.ThemeColors.Accent;

        this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));

        saveButton.MouseEnter += (s, e) => saveButton.BackColor = InventoryManagementSystem.ThemeColors.ButtonHover;
        saveButton.MouseLeave += (s, e) => saveButton.BackColor = InventoryManagementSystem.ThemeColors.Accent;

        cancelButton.MouseEnter += (s, e) => cancelButton.BackColor = InventoryManagementSystem.ThemeColors.ButtonHover;
        cancelButton.MouseLeave += (s, e) => cancelButton.BackColor = InventoryManagementSystem.ThemeColors.Accent;
    }
}
