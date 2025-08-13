
using System;
using System.Windows.Forms;

public class ProductForm : Form
{
    public TextBox nameTextBox, quantityTextBox, priceTextBox;
    private Button saveButton, cancelButton;

    public ProductForm(string title = "Add Product")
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
        Label quantityLabel = new Label { Text = "Quantity:", Width = 200, Dock = DockStyle.Top, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
        quantityTextBox = new TextBox { Width = 200, Dock = DockStyle.Top };
        Label priceLabel = new Label { Text = "Price:", Width = 200, Dock = DockStyle.Top, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
        priceTextBox = new TextBox { Width = 200, Dock = DockStyle.Top };
        saveButton = new Button { Text = "Save", Width = 90, Dock = DockStyle.Left, DialogResult = DialogResult.OK };
        cancelButton = new Button { Text = "Cancel", Width = 90, Dock = DockStyle.Right, DialogResult = DialogResult.Cancel };

        Panel buttonPanel = new Panel { Width = 200, Height = 30, Dock = DockStyle.Top };
        buttonPanel.Controls.Add(saveButton);
        buttonPanel.Controls.Add(cancelButton);

        container.Controls.Add(buttonPanel);
        container.Controls.Add(priceTextBox);
        container.Controls.Add(priceLabel);
        container.Controls.Add(quantityTextBox);
        container.Controls.Add(quantityLabel);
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
        quantityLabel.Margin = new Padding(0, 0, 0, 0);
        quantityTextBox.Margin = new Padding(0, 0, 0, controlSpacing);
        priceLabel.Margin = new Padding(0, 0, 0, 0);
        priceTextBox.Margin = new Padding(0, 0, 0, controlSpacing);
        buttonPanel.Margin = new Padding(0, 0, 0, 0);

        this.Paint += (s, e) =>
        {
            e.Graphics.DrawRectangle(new Pen(InventoryManagementSystem.ThemeColors.Accent, 1), this.ClientRectangle);
        };

        // Apply dark theme to controls
        nameTextBox.BackColor = InventoryManagementSystem.ThemeColors.ControlBackground;
        nameTextBox.ForeColor = InventoryManagementSystem.ThemeColors.ControlForeground;
        quantityTextBox.BackColor = InventoryManagementSystem.ThemeColors.ControlBackground;
        quantityTextBox.ForeColor = InventoryManagementSystem.ThemeColors.ControlForeground;
        priceTextBox.BackColor = InventoryManagementSystem.ThemeColors.ControlBackground;
        priceTextBox.ForeColor = InventoryManagementSystem.ThemeColors.ControlForeground;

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
