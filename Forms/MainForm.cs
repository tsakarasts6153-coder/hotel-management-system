using System;
using System.Collections.Generic;
using System.Windows.Forms;
using HotelManagementSystem.Models;
using HotelManagementSystem.Services;

namespace HotelManagementSystem.Forms
{
    public partial class MainForm : Form
    {
        private CustomerService customerService;
        private RoomService roomService;
        private ReservationService reservationService;

        private TabPage customersTab, roomsTab, reservationsTab;
        private DataGridView dgvCustomers, dgvRooms, dgvReservations;

        public MainForm()
        {
            InitializeComponent();
            customerService = new CustomerService();
            roomService = new RoomService();
            reservationService = new ReservationService();
            
            DatabaseConnection.InitializeDatabase();
            CreateUI();
        }

        private void CreateUI()
        {
            this.Text = "🏨 Otel Kiralama Otomasyonu";
            this.Size = new System.Drawing.Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(15, 15, 25);
            this.ForeColor = System.Drawing.Color.White;

            var tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                BackColor = System.Drawing.Color.FromArgb(15, 15, 25),
                ForeColor = System.Drawing.Color.White
            };

            customersTab = new TabPage("👥 Müşteriler");
            customersTab.BackColor = System.Drawing.Color.FromArgb(15, 15, 25);
            CreateCustomersTab();
            tabControl.TabPages.Add(customersTab);

            roomsTab = new TabPage("🛏️ Odalar");
            roomsTab.BackColor = System.Drawing.Color.FromArgb(15, 15, 25);
            CreateRoomsTab();
            tabControl.TabPages.Add(roomsTab);

            reservationsTab = new TabPage("📅 Rezervasyonlar");
            reservationsTab.BackColor = System.Drawing.Color.FromArgb(15, 15, 25);
            CreateReservationsTab();
            tabControl.TabPages.Add(reservationsTab);

            this.Controls.Add(tabControl);
        }

        private void CreateCustomersTab()
        {
            var panel = new Panel { Dock = DockStyle.Fill, BackColor = System.Drawing.Color.FromArgb(15, 15, 25), Padding = new Padding(10) };

            var inputPanel = new Panel { Height = 150, Dock = DockStyle.Top, BackColor = System.Drawing.Color.FromArgb(25, 25, 40) };
            
            var lblFirstName = CreateLabel("Ad:", 10, 10);
            var txtFirstName = CreateTextBox(150, 10);
            
            var lblLastName = CreateLabel("Soyadı:", 10, 40);
            var txtLastName = CreateTextBox(150, 40);
            
            var lblEmail = CreateLabel("Email:", 450, 10);
            var txtEmail = CreateTextBox(550, 10);
            
            var lblPhone = CreateLabel("Telefon:", 450, 40);
            var txtPhone = CreateTextBox(550, 40);
            
            var lblAddress = CreateLabel("Adres:", 10, 70);
            var txtAddress = CreateTextBox(150, 70);

            var btnAdd = CreateButton("➕ Ekle", 850, 10, 120, System.Drawing.Color.FromArgb(34, 197, 94));
            var btnUpdate = CreateButton("✏️ Güncelle", 980, 10, 120, System.Drawing.Color.FromArgb(0, 150, 215));
            var btnDelete = CreateButton("🗑️ Sil", 850, 50, 120, System.Drawing.Color.FromArgb(239, 68, 68));

            inputPanel.Controls.AddRange(new Control[] { lblFirstName, txtFirstName, lblLastName, txtLastName, 
                lblEmail, txtEmail, lblPhone, txtPhone, lblAddress, txtAddress, btnAdd, btnUpdate, btnDelete });

            dgvCustomers = CreateDataGridView();
            dgvCustomers.Dock = DockStyle.Fill;
            dgvCustomers.Columns.Add("id", "ID");
            dgvCustomers.Columns.Add("first_name", "Ad");
            dgvCustomers.Columns.Add("last_name", "Soyadı");
            dgvCustomers.Columns.Add("email", "Email");
            dgvCustomers.Columns.Add("phone", "Telefon");
            dgvCustomers.Columns.Add("address", "Adres");

            panel.Controls.Add(dgvCustomers);
            panel.Controls.Add(inputPanel);

            btnAdd.Click += (s, e) =>
            {
                if (ValidateInputs(txtFirstName, txtLastName))
                {
                    var customer = new Customer
                    {
                        FirstName = txtFirstName.Text,
                        LastName = txtLastName.Text,
                        Email = txtEmail.Text,
                        Phone = txtPhone.Text,
                        Address = txtAddress.Text
                    };
                    customerService.AddCustomer(customer);
                    MessageBox.Show("Müşteri eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCustomers();
                    ClearInputs(txtFirstName, txtLastName, txtEmail, txtPhone, txtAddress);
                }
            };

            dgvCustomers.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    var row = dgvCustomers.Rows[e.RowIndex];
                    txtFirstName.Text = row.Cells["first_name"].Value?.ToString();
                    txtLastName.Text = row.Cells["last_name"].Value?.ToString();
                    txtEmail.Text = row.Cells["email"].Value?.ToString();
                    txtPhone.Text = row.Cells["phone"].Value?.ToString();
                    txtAddress.Text = row.Cells["address"].Value?.ToString();
                }
            };

            btnUpdate.Click += (s, e) =>
            {
                if (dgvCustomers.SelectedRows.Count > 0)
                {
                    int id = (int)dgvCustomers.SelectedRows[0].Cells["id"].Value;
                    var customer = new Customer
                    {
                        Id = id,
                        FirstName = txtFirstName.Text,
                        LastName = txtLastName.Text,
                        Email = txtEmail.Text,
                        Phone = txtPhone.Text,
                        Address = txtAddress.Text
                    };
                    customerService.UpdateCustomer(customer);
                    MessageBox.Show("Müşteri güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCustomers();
                    ClearInputs(txtFirstName, txtLastName, txtEmail, txtPhone, txtAddress);
                }
            };

            btnDelete.Click += (s, e) =>
            {
                if (dgvCustomers.SelectedRows.Count > 0)
                {
                    int id = (int)dgvCustomers.SelectedRows[0].Cells["id"].Value;
                    if (MessageBox.Show("Emin misiniz?", "Sil", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        customerService.DeleteCustomer(id);
                        MessageBox.Show("Müşteri silindi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadCustomers();
                        ClearInputs(txtFirstName, txtLastName, txtEmail, txtPhone, txtAddress);
                    }
                }
            };

            customersTab.Controls.Add(panel);
            LoadCustomers();
        }

        private void CreateRoomsTab()
        {
            var panel = new Panel { Dock = DockStyle.Fill, BackColor = System.Drawing.Color.FromArgb(15, 15, 25), Padding = new Padding(10) };

            var inputPanel = new Panel { Height = 150, Dock = DockStyle.Top, BackColor = System.Drawing.Color.FromArgb(25, 25, 40) };

            var lblRoomNumber = CreateLabel("Oda No:", 10, 10);
            var txtRoomNumber = CreateTextBox(150, 10);

            var lblRoomType = CreateLabel("Oda Tipi:", 10, 40);
            var cmbRoomType = CreateComboBox(150, 40);
            cmbRoomType.Items.AddRange(new[] { "Tek Kişi", "Çift Kişi", "Aile Odası", "Lüks" });

            var lblCapacity = CreateLabel("Kapasite:", 450, 10);
            var txtCapacity = CreateTextBox(550, 10);

            var lblPrice = CreateLabel("Fiyat/Gece:", 450, 40);
            var txtPrice = CreateTextBox(550, 40);

            var lblStatus = CreateLabel("Durum:", 850, 10);
            var cmbStatus = CreateComboBox(950, 10);
            cmbStatus.Items.AddRange(new[] { "Available", "Maintenance", "Occupied" });

            var btnAdd = CreateButton("➕ Ekle", 850, 50, 120, System.Drawing.Color.FromArgb(34, 197, 94));
            var btnUpdate = CreateButton("✏️ Güncelle", 980, 50, 120, System.Drawing.Color.FromArgb(0, 150, 215));
            var btnDelete = CreateButton("🗑️ Sil", 750, 50, 90, System.Drawing.Color.FromArgb(239, 68, 68));

            inputPanel.Controls.AddRange(new Control[] { lblRoomNumber, txtRoomNumber, lblRoomType, cmbRoomType,
                lblCapacity, txtCapacity, lblPrice, txtPrice, lblStatus, cmbStatus, btnAdd, btnUpdate, btnDelete });

            dgvRooms = CreateDataGridView();
            dgvRooms.Dock = DockStyle.Fill;
            dgvRooms.Columns.Add("id", "ID");
            dgvRooms.Columns.Add("room_number", "Oda No");
            dgvRooms.Columns.Add("room_type", "Tipi");
            dgvRooms.Columns.Add("capacity", "Kapasite");
            dgvRooms.Columns.Add("price_per_night", "Fiyat/Gece");
            dgvRooms.Columns.Add("status", "Durum");

            panel.Controls.Add(dgvRooms);
            panel.Controls.Add(inputPanel);

            btnAdd.Click += (s, e) =>
            {
                if (ValidateInputs(txtRoomNumber) && ValidateNumeric(txtCapacity, txtPrice))
                {
                    var room = new Room
                    {
                        RoomNumber = txtRoomNumber.Text,
                        RoomType = cmbRoomType.SelectedItem?.ToString() ?? "Tek Kişi",
                        Capacity = int.Parse(txtCapacity.Text),
                        PricePerNight = decimal.Parse(txtPrice.Text),
                        Status = cmbStatus.SelectedItem?.ToString() ?? "Available"
                    };
                    roomService.AddRoom(room);
                    MessageBox.Show("Oda eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRooms();
                    ClearInputs(txtRoomNumber, txtCapacity, txtPrice);
                }
            };

            dgvRooms.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    var row = dgvRooms.Rows[e.RowIndex];
                    txtRoomNumber.Text = row.Cells["room_number"].Value?.ToString();
                    cmbRoomType.SelectedItem = row.Cells["room_type"].Value?.ToString();
                    txtCapacity.Text = row.Cells["capacity"].Value?.ToString();
                    txtPrice.Text = row.Cells["price_per_night"].Value?.ToString();
                    cmbStatus.SelectedItem = row.Cells["status"].Value?.ToString();
                }
            };

            btnUpdate.Click += (s, e) =>
            {
                if (dgvRooms.SelectedRows.Count > 0)
                {
                    int id = (int)dgvRooms.SelectedRows[0].Cells["id"].Value;
                    var room = new Room
                    {
                        Id = id,
                        RoomNumber = txtRoomNumber.Text,
                        RoomType = cmbRoomType.SelectedItem?.ToString() ?? "Tek Kişi",
                        Capacity = int.Parse(txtCapacity.Text),
                        PricePerNight = decimal.Parse(txtPrice.Text),
                        Status = cmbStatus.SelectedItem?.ToString() ?? "Available"
                    };
                    roomService.UpdateRoom(room);
                    MessageBox.Show("Oda güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRooms();
                    ClearInputs(txtRoomNumber, txtCapacity, txtPrice);
                }
            };

            btnDelete.Click += (s, e) =>
            {
                if (dgvRooms.SelectedRows.Count > 0)
                {
                    int id = (int)dgvRooms.SelectedRows[0].Cells["id"].Value;
                    if (MessageBox.Show("Emin misiniz?", "Sil", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        roomService.DeleteRoom(id);
                        MessageBox.Show("Oda silindi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadRooms();
                        ClearInputs(txtRoomNumber, txtCapacity, txtPrice);
                    }
                }
            };

            roomsTab.Controls.Add(panel);
            LoadRooms();
        }

        private void CreateReservationsTab()
        {
            var panel = new Panel { Dock = DockStyle.Fill, BackColor = System.Drawing.Color.FromArgb(15, 15, 25), Padding = new Padding(10) };

            var inputPanel = new Panel { Height = 150, Dock = DockStyle.Top, BackColor = System.Drawing.Color.FromArgb(25, 25, 40) };

            var lblCustomer = CreateLabel("Müşteri:", 10, 10);
            var cmbCustomer = CreateComboBox(150, 10);

            var lblRoom = CreateLabel("Oda:", 450, 10);
            var cmbRoom = CreateComboBox(550, 10);

            var lblCheckIn = CreateLabel("Giriş Tarihi:", 10, 40);
            var dtCheckIn = new DateTimePicker { Location = new System.Drawing.Point(150, 40), Width = 150 };

            var lblCheckOut = CreateLabel("Çıkış Tarihi:", 450, 40);
            var dtCheckOut = new DateTimePicker { Location = new System.Drawing.Point(550, 40), Width = 150 };

            var lblTotal = CreateLabel("Toplam:", 850, 40);
            var lblTotalPrice = new Label { Text = "0 TL", Location = new System.Drawing.Point(950, 40), Width = 100, ForeColor = System.Drawing.Color.LimeGreen, Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold) };

            var btnCalculate = CreateButton("🧮 Hesapla", 10, 80, 120, System.Drawing.Color.FromArgb(0, 150, 215));
            var btnReserve = CreateButton("📝 Rezerv Et", 140, 80, 120, System.Drawing.Color.FromArgb(34, 197, 94));
            var btnCancel = CreateButton("❌ İptal", 270, 80, 120, System.Drawing.Color.FromArgb(239, 68, 68));
            var btnFilter = CreateButton("🔍 Uygun Odaları Göster", 400, 80, 180, System.Drawing.Color.FromArgb(168, 85, 247));

            inputPanel.Controls.AddRange(new Control[] { lblCustomer, cmbCustomer, lblRoom, cmbRoom,
                lblCheckIn, dtCheckIn, lblCheckOut, dtCheckOut, lblTotal, lblTotalPrice,
                btnCalculate, btnReserve, btnCancel, btnFilter });

            dgvReservations = CreateDataGridView();
            dgvReservations.Dock = DockStyle.Fill;
            dgvReservations.Columns.Add("id", "ID");
            dgvReservations.Columns.Add("customer_id", "Müşteri ID");
            dgvReservations.Columns.Add("room_id", "Oda ID");
            dgvReservations.Columns.Add("check_in_date", "Giriş");
            dgvReservations.Columns.Add("check_out_date", "Çıkış");
            dgvReservations.Columns.Add("total_price", "Toplam");
            dgvReservations.Columns.Add("status", "Durum");

            panel.Controls.Add(dgvReservations);
            panel.Controls.Add(inputPanel);

            btnCalculate.Click += (s, e) =>
            {
                if (cmbRoom.SelectedItem != null && dtCheckIn.Value < dtCheckOut.Value)
                {
                    var room = cmbRoom.SelectedItem as Room;
                    int days = (dtCheckOut.Value.Date - dtCheckIn.Value.Date).Days;
                    decimal total = room.PricePerNight * days;
                    lblTotalPrice.Text = $"{total:N2} TL";
                }
                else
                {
                    MessageBox.Show("Lütfen oda seçin ve geçerli tarihler girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            btnReserve.Click += (s, e) =>
            {
                if (cmbCustomer.SelectedItem != null && cmbRoom.SelectedItem != null && dtCheckIn.Value < dtCheckOut.Value)
                {
                    var customer = cmbCustomer.SelectedItem as Customer;
                    var room = cmbRoom.SelectedItem as Room;
                    int days = (dtCheckOut.Value.Date - dtCheckIn.Value.Date).Days;
                    decimal total = room.PricePerNight * days;

                    var reservation = new Reservation
                    {
                        CustomerId = customer.Id,
                        RoomId = room.Id,
                        CheckInDate = dtCheckIn.Value.Date,
                        CheckOutDate = dtCheckOut.Value.Date,
                        TotalPrice = total,
                        Status = "Active"
                    };

                    reservationService.AddReservation(reservation);
                    MessageBox.Show("Rezervasyon başarıyla oluşturuldu!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadReservations();
                    LoadRooms();
                    LoadCustomers();
                    lblTotalPrice.Text = "0 TL";
                }
            };

            btnFilter.Click += (s, e) =>
            {
                if (dtCheckIn.Value < dtCheckOut.Value)
                {
                    var availableRooms = roomService.GetAvailableRooms(dtCheckIn.Value.Date, dtCheckOut.Value.Date);
                    cmbRoom.DataSource = availableRooms;
                    cmbRoom.DisplayMember = "RoomNumber";
                    MessageBox.Show($"{availableRooms.Count} uygun oda bulundu!", "Sonuç", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            btnCancel.Click += (s, e) =>
            {
                if (dgvReservations.SelectedRows.Count > 0)
                {
                    int id = (int)dgvReservations.SelectedRows[0].Cells["id"].Value;
                    if (MessageBox.Show("Rezervasyonu iptal etmek istediğinize emin misiniz?", "Onayla", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        reservationService.CancelReservation(id);
                        MessageBox.Show("Rezervasyon iptal edildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadReservations();
                        LoadRooms();
                    }
                }
            };

            reservationsTab.Controls.Add(panel);
            LoadReservations();
            RefreshComboBoxes();
        }

        private void LoadCustomers()
        {
            var customers = customerService.GetAllCustomers();
            dgvCustomers.Rows.Clear();
            foreach (var customer in customers)
            {
                dgvCustomers.Rows.Add(customer.Id, customer.FirstName, customer.LastName, customer.Email, customer.Phone, customer.Address);
            }
        }

        private void LoadRooms()
        {
            var rooms = roomService.GetAllRooms();
            dgvRooms.Rows.Clear();
            foreach (var room in rooms)
            {
                dgvRooms.Rows.Add(room.Id, room.RoomNumber, room.RoomType, room.Capacity, room.PricePerNight, room.Status);
            }
        }

        private void LoadReservations()
        {
            var reservations = reservationService.GetAllReservations();
            dgvReservations.Rows.Clear();
            foreach (var res in reservations)
            {
                dgvReservations.Rows.Add(res.Id, res.CustomerId, res.RoomId, res.CheckInDate.ToString("yyyy-MM-dd"), 
                    res.CheckOutDate.ToString("yyyy-MM-dd"), res.TotalPrice, res.Status);
            }
        }

        private void RefreshComboBoxes()
        {
            var customers = customerService.GetAllCustomers();
            var rooms = roomService.GetAllRooms();

            if (reservationsTab != null)
            {
                var cmbCustomer = reservationsTab.Controls.Find("cmbCustomer", true).FirstOrDefault() as ComboBox;
                var cmbRoom = reservationsTab.Controls.Find("cmbRoom", true).FirstOrDefault() as ComboBox;

                if (cmbCustomer != null)
                {
                    cmbCustomer.DataSource = customers;
                    cmbCustomer.DisplayMember = "ToString";
                }

                if (cmbRoom != null)
                {
                    cmbRoom.DataSource = rooms;
                    cmbRoom.DisplayMember = "RoomNumber";
                }
            }
        }

        private Label CreateLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new System.Drawing.Point(x, y),
                Width = 100,
                Height = 25,
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 10)
            };
        }

        private TextBox CreateTextBox(int x, int y)
        {
            return new TextBox
            {
                Location = new System.Drawing.Point(x, y),
                Width = 200,
                Height = 25,
                BackColor = System.Drawing.Color.FromArgb(40, 40, 55),
                ForeColor = System.Drawing.Color.White,
                BorderStyle = BorderStyle.Fixed3D
            };
        }

        private ComboBox CreateComboBox(int x, int y)
        {
            return new ComboBox
            {
                Location = new System.Drawing.Point(x, y),
                Width = 200,
                Height = 25,
                BackColor = System.Drawing.Color.FromArgb(40, 40, 55),
                ForeColor = System.Drawing.Color.White,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
        }

        private Button CreateButton(string text, int x, int y, int width, System.Drawing.Color bgColor)
        {
            var btn = new Button
            {
                Text = text,
                Location = new System.Drawing.Point(x, y),
                Width = width,
                Height = 35,
                BackColor = bgColor,
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat
            };

            var originalColor = bgColor;
            btn.MouseEnter += (s, e) => btn.BackColor = System.Drawing.Color.FromArgb(
                Math.Min(originalColor.R + 30, 255),
                Math.Min(originalColor.G + 30, 255),
                Math.Min(originalColor.B + 30, 255)
            );
            btn.MouseLeave += (s, e) => btn.BackColor = originalColor;

            return btn;
        }

        private DataGridView CreateDataGridView()
        {
            return new DataGridView
            {
                AllowUserToAddRows = false,
                BackgroundColor = System.Drawing.Color.FromArgb(25, 25, 40),
                ForeColor = System.Drawing.Color.White,
                RowHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = System.Drawing.Color.FromArgb(15, 15, 25) },
                DefaultCellStyle = new DataGridViewCellStyle { BackColor = System.Drawing.Color.FromArgb(40, 40, 55), ForeColor = System.Drawing.Color.White },
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = System.Drawing.Color.FromArgb(0, 150, 215), ForeColor = System.Drawing.Color.White, Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold) }
            };
        }

        private bool ValidateInputs(params TextBox[] textBoxes)
        {
            foreach (var tb in textBoxes)
            {
                if (string.IsNullOrWhiteSpace(tb.Text))
                {
                    MessageBox.Show("Lütfen tüm zorunlu alanları doldurun!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            return true;
        }

        private bool ValidateNumeric(params TextBox[] textBoxes)
        {
            foreach (var tb in textBoxes)
            {
                if (!decimal.TryParse(tb.Text, out _))
                {
                    MessageBox.Show("Lütfen geçerli bir sayı girin!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            return true;
        }

        private void ClearInputs(params TextBox[] textBoxes)
        {
            foreach (var tb in textBoxes)
            {
                tb.Clear();
            }
        }
    }
}