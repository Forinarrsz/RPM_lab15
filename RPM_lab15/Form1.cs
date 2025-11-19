using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarRental
{
    public partial class MainForm : Form
    {
        struct Address
        {
            public string Street;
            public int House;
            public int Apartment;
        }

        struct Client
        {
            public string FIO;
            public Address Address;
            public string CarBrand;
        }

        Client[] clients;

        public MainForm()
        {
            InitializeComponent();
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridView1.Rows.Add(
                    fioTextBox.Text,
                    streetTextBox.Text,
                    houseTextBox.Text,
                    apartmentTextBox.Text,
                    carBrandTextBox.Text
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении данных: " + ex.Message);
            }

            fioTextBox.Clear();
            streetTextBox.Clear();
            houseTextBox.Clear();
            apartmentTextBox.Clear();
            carBrandTextBox.Clear();

        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
        }

        private void findAudiButton_Click(object sender, EventArgs e)
        {
            List<Client> clientList = new List<Client>();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow && row.Cells[0].Value != null)
                {
                    Client client = new Client();
                    client.FIO = row.Cells[0].Value?.ToString();
                    client.Address = new Address();

                    client.Address.Street = row.Cells[1].Value?.ToString();

                    if (int.TryParse(row.Cells[2].Value?.ToString(), out int house))
                    {
                        client.Address.House = house;
                    }
                    else
                    {
                        client.Address.House = -1;
                    }

                    if (int.TryParse(row.Cells[3].Value?.ToString(), out int apartment))
                    {
                        client.Address.Apartment = apartment;
                    }
                    else
                    {
                        client.Address.Apartment = -1;
                    }

                    client.CarBrand = row.Cells[4].Value?.ToString();

                    clientList.Add(client);
                }
            }

            StringBuilder message = new StringBuilder();
            message.AppendLine("Клиенты на Audi:");

            bool foundAudi = false;
            foreach (Client client in clientList)
            {
                if (!string.IsNullOrEmpty(client.CarBrand) && client.CarBrand.ToUpper() == "AUDI" && !string.IsNullOrEmpty(client.FIO))
                {
                    message.AppendLine($"- {client.FIO}, {client.Address.Street}, д.{client.Address.House}, кв.{client.Address.Apartment}");
                    foundAudi = true;
                }
            }

            if (foundAudi)
            {
                MessageBox.Show(message.ToString(), "Клиенты Audi");
            }
            else
            {
                MessageBox.Show("Нет клиентов на Audi.", "Клиенты Audi");
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnCount = 5;
            dataGridView1.Columns[0].Name = "columnFIO";
            dataGridView1.Columns[1].Name = "columnStreet";
            dataGridView1.Columns[2].Name = "columnHouse";
            dataGridView1.Columns[3].Name = "columnApartment";
            dataGridView1.Columns[4].Name = "columnCarBrand";

            dataGridView1.Columns[0].HeaderText = "ФИО";
            dataGridView1.Columns[1].HeaderText = "Улица";
            dataGridView1.Columns[2].HeaderText = "Дом";
            dataGridView1.Columns[3].HeaderText = "Квартира";
            dataGridView1.Columns[4].HeaderText = "Марка машины";

            dataGridView1.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridView1.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridView1.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridView1.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridView1.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }
    }
}
