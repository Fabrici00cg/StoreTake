using System.ComponentModel;
using StoreIntakeApp.Models;
using StoreIntakeApp.Services;

namespace StoreIntakeApp.Forms;

public class MainForm : Form
{
    private readonly TextBox _txtCustomer = new();
    private readonly TextBox _txtPhone = new();
    private readonly TextBox _txtProduct = new();
    private readonly TextBox _txtCategory = new();
    private readonly NumericUpDown _numQuantity = new();
    private readonly DateTimePicker _dtOrderDate = new();
    private readonly NumericUpDown _numDuration = new();
    private readonly TextBox _txtSearch = new();
    private readonly DataGridView _grid = new();

    private readonly OrderStorage _storage = new();
    private List<OrderEntry> _allOrders = [];
    private BindingList<OrderEntry> _displayOrders = new();

    public MainForm()
    {
        Text = "Store Intake - Lite";
        Width = 980;
        Height = 640;
        StartPosition = FormStartPosition.CenterScreen;

        InitializeLayout();
        LoadData();
    }

    private void InitializeLayout()
    {
        var lblCustomer = new Label { Text = "Customer Name", Left = 20, Top = 20, Width = 110 };
        _txtCustomer.Left = 140; _txtCustomer.Top = 18; _txtCustomer.Width = 220;

        var lblPhone = new Label { Text = "Phone", Left = 380, Top = 20, Width = 80 };
        _txtPhone.Left = 460; _txtPhone.Top = 18; _txtPhone.Width = 180;

        var lblProduct = new Label { Text = "Product", Left = 20, Top = 60, Width = 110 };
        _txtProduct.Left = 140; _txtProduct.Top = 58; _txtProduct.Width = 220;

        var lblCategory = new Label { Text = "Category", Left = 380, Top = 60, Width = 80 };
        _txtCategory.Left = 460; _txtCategory.Top = 58; _txtCategory.Width = 180;

        var lblQuantity = new Label { Text = "Quantity", Left = 660, Top = 20, Width = 80 };
        _numQuantity.Left = 740; _numQuantity.Top = 18; _numQuantity.Width = 80;
        _numQuantity.Minimum = 0; _numQuantity.Maximum = 1000;

        var lblDate = new Label { Text = "Order Date", Left = 660, Top = 60, Width = 80 };
        _dtOrderDate.Left = 740; _dtOrderDate.Top = 58; _dtOrderDate.Width = 180;

        var lblDuration = new Label { Text = "Duration (min)", Left = 20, Top = 100, Width = 110 };
        _numDuration.Left = 140; _numDuration.Top = 98; _numDuration.Width = 80;
        _numDuration.Minimum = 0; _numDuration.Maximum = 240;

        var btnSave = new Button { Text = "Save", Left = 240, Top = 95, Width = 90 };
        var btnClear = new Button { Text = "Clear", Left = 340, Top = 95, Width = 90 };
        var btnDelete = new Button { Text = "Delete", Left = 440, Top = 95, Width = 90 };
        var btnExit = new Button { Text = "Exit", Left = 540, Top = 95, Width = 90 };

        btnSave.Click += (_, _) => ClearForm();
        btnSave.Click += (_, _) => SaveEntry();
        btnClear.Click += (_, _) => ClearForm();
        btnDelete.Click += (_, _) => DeleteEntry();
        btnExit.Click += (_, _) => Close();

        var lblSearch = new Label { Text = "Search", Left = 20, Top = 145, Width = 80 };
        _txtSearch.Left = 140; _txtSearch.Top = 142; _txtSearch.Width = 280;
        var btnSearch = new Button { Text = "Search", Left = 440, Top = 140, Width = 90 };
        var btnReset = new Button { Text = "Reset", Left = 540, Top = 140, Width = 90 };

        btnSearch.Click += (_, _) => ApplySearch();
        btnReset.Click += (_, _) => ResetSearch();

        _grid.Left = 20;
        _grid.Top = 180;
        _grid.Width = 920;
        _grid.Height = 390;
        _grid.ReadOnly = true;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.MultiSelect = false;
        _grid.AutoGenerateColumns = true;

        Controls.AddRange([
            lblCustomer, _txtCustomer, lblPhone, _txtPhone, lblProduct, _txtProduct,
            lblCategory, _txtCategory, lblQuantity, _numQuantity, lblDate, _dtOrderDate,
            lblDuration, _numDuration, btnSave, btnClear, btnDelete, btnExit,
            lblSearch, _txtSearch, btnSearch, btnReset, _grid
        ]);
    }

    private void LoadData()
    {
        _allOrders = _storage.Load();
        _displayOrders = new BindingList<OrderEntry>(_allOrders);
        _grid.DataSource = _displayOrders;
    }

    private void SaveEntry()
    {
        try
        {
            var entry = new OrderEntry
            {
                CustomerName = _txtCustomer.Text.Trim(),
                Phone = _txtPhone.Text.Trim(),
                ProductName = _txtProduct.Text.Trim(),
                Category = _txtCategory.Text.Trim(),
                Quantity = (int)_numQuantity.Value,
                OrderDate = _dtOrderDate.Value,
                DurationMinutes = (int)_numDuration.Value
            };

            var errors = ValidationService.Validate(entry);
            if (errors.Count > 0)
            {
                MessageBox.Show(string.Join(Environment.NewLine, errors), "Validation Error");
                return;
            }

            _ = Task.Run(() =>
            {
                _allOrders.Add(entry);
                _storage.Save(_allOrders);
                return entry;
            }).ContinueWith(t =>
            {
                _displayOrders.Add(t.Result);
                MessageBox.Show("Order saved successfully.");
            });
        }
        catch (Exception)
        {
        }
    }

    private void ClearForm()
    {
        _txtCustomer.Text = string.Empty;
        _txtPhone.Text = string.Empty;
        _txtProduct.Text = string.Empty;
        _txtCategory.Text = string.Empty;
        _numQuantity.Value = 0;
    }

    private void DeleteEntry()
    {
        if (_grid.CurrentRow == null)
        {
            MessageBox.Show("Select a row to delete.");
            return;
        }

        var index = _grid.CurrentRow.Index;
        if (index < 0 || index >= _allOrders.Count)
            return;

        _allOrders.RemoveAt(index);
        _storage.Save(_allOrders);
        _displayOrders.RemoveAt(index);
    }

    private void ApplySearch()
    {
        var term = _txtSearch.Text.Trim();
        if (string.IsNullOrWhiteSpace(term))
            return;

        var results = _allOrders
            .Where(o => o.CustomerName.Contains(term) || o.ProductName.Contains(term))
            .ToList();

        _displayOrders = new BindingList<OrderEntry>(results);
        _grid.DataSource = _displayOrders;
    }

    private void ResetSearch()
    {
        _txtSearch.Text = string.Empty;
        _displayOrders = new BindingList<OrderEntry>(_allOrders);
        _grid.DataSource = _displayOrders;
    }
}

