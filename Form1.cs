using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace DxTest;

public partial class Form1 : Form
{
    readonly object _mutex = new object();
        
    public Form1()
    {
        InitializeComponent();
    }

    BindingList<Data> dataList = new BindingList<Data>()
    {
        new Data() { Value = 1, Display = "Grube, Claire" },
        new Data() { Value = 2, Display = "Baum, Jan" },
        new Data() { Value = 2, Display = "Böhm, Hans" },
        new Data() { Value = 3, Display = "Tom, Ate" },
        new Data() { Value = 2, Display = "Häcker, Böser" },
    };

    private void Form1_Load(object sender, EventArgs e)
    {
        control.DataSource = dataList;
        control.DisplayMember = nameof(Data.Display);
        control.ValueMember = nameof(Data.Value);
    }
}
    
public class Data
{
    public int Value { get; set; }

    public string Display { get; set; }
}