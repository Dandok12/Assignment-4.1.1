using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace Assignment_4._1._1
{
    public class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Mobilephone { get; set; }
        public string Workphone { get; set; }
        public string Address { get; set; }
    }

    public partial class Form1 : Form
    {
        //"First Last" (case-insensitive)
        private readonly Dictionary<string, Person> phonebook =
            new Dictionary<string, Person>(StringComparer.OrdinalIgnoreCase);

        //grid
        private readonly BindingList<Person> view = new BindingList<Person>();

        public Form1()
        {
            InitializeComponent();

            dataGridView.DataSource = view;
            dataGridView.ReadOnly = true;
            dataGridView.AutoGenerateColumns = true;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.MultiSelect = false;
            dataGridView.AllowUserToAddRows = false;
        }

        private static string MakeKey(string first, string last)
        {
            var f = (first ?? "").Trim();
            var l = (last ?? "").Trim();
            var key = (f + " " + l).Trim();
            return key;
        }

        //add or update here
        private void btnAdd_Click(object sender, EventArgs e)
        {
            var first = txtFirstName.Text.Trim();
            var last = txtLastName.Text.Trim();
            var key = MakeKey(first, last);

            if (string.IsNullOrWhiteSpace(key))
            {
                MessageBox.Show("Enter at least a first or last name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Person existing;
            if (phonebook.TryGetValue(key, out existing))
            {
                existing.FirstName = first;
                existing.LastName = last;
                existing.Mobilephone = txtMobile.Text.Trim();
                existing.Workphone = txtWork.Text.Trim();
                existing.Address = txtAddress.Text.Trim();

                //refresh only that row
                var idx = view.IndexOf(existing);
                if (idx >= 0) view.ResetItem(idx);
            }
            else
            {
                var p = new Person
                {
                    FirstName = first,
                    LastName = last,
                    Mobilephone = txtMobile.Text.Trim(),
                    Workphone = txtWork.Text.Trim(),
                    Address = txtAddress.Text.Trim()
                };
                phonebook[key] = p;
                view.Add(p); //updates automatically
            }
        }

        //delete
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null)
            {
                MessageBox.Show("Select a person in the grid to delete.", "Delete",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var p = dataGridView.CurrentRow.DataBoundItem as Person;
            if (p == null)
            {
                MessageBox.Show("Select a person in the grid to delete.", "Delete",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var key = MakeKey(p.FirstName, p.LastName);
            var ans = MessageBox.Show("Delete '" + key + "'?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (ans != DialogResult.Yes) return;

            phonebook.Remove(key);
            view.Remove(p); //update the grid
        }

        //SEARCH by exact "First Last"
        private void btnSearch_Click(object sender, EventArgs e)
        {
            var query = (txtSearch.Text ?? "").Trim();
            Person p;
            if (phonebook.TryGetValue(query, out p))
            {
                MessageBox.Show(
                    p.FirstName + " " + p.LastName + "\n" +
                    "Mobile: " + p.Mobilephone + "\n" +
                    "Work:   " + p.Workphone + "\n" +
                    p.Address,
                    "Found");

               
                var idx = view.IndexOf(p);
                if (idx >= 0)
                {
                    dataGridView.ClearSelection();
                    dataGridView.Rows[idx].Selected = true;
                    dataGridView.CurrentCell = dataGridView.Rows[idx].Cells[0];
                }
            }
            else
            {
                MessageBox.Show("Not found");
            }
        }

        
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtMobile.Clear();
            txtWork.Clear();
            txtAddress.Clear();
            txtSearch.Clear();
            txtFirstName.Focus();
            dataGridView.ClearSelection();
        }
    }
}