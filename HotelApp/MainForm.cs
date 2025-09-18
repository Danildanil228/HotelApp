using HotelApp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace HotelApp
{
    public class MainForm : Form
    {
        private TabControl tabControl;

        private DataGridView dgvRooms;
        private TextBox txtRoomNumber, txtRoomType, txtRoomCapacity, txtRoomPrice, txtRoomDesc;
        private Button btnAddRoom, btnUpdatePrice, btnRefreshRooms;

        private DataGridView dgvClients;
        private TextBox txtFirstName, txtLastName, txtPatronymic, txtPassport, txtPhone, txtEmail;
        private Button btnAddClient, btnRefreshClients, btnClientHistory;

        private DataGridView dgvBookings;
        private ComboBox cbClientsForBooking, cbRoomsForBooking;
        private DateTimePicker dtpCheckIn, dtpCheckOut;
        private NumericUpDown nudGuests;
        private TextBox txtBookingComments;
        private Button btnAddBooking, btnUpdateBookingStatus, btnGetInvoice;
        private ComboBox cbBookingStatus; 

        private DataGridView dgvServices;
        private Button btnRefreshServices;

        private DataGridView dgvReports;
        private DateTimePicker dtpRevStart, dtpRevEnd, dtpAvail, dtpCheckout;
        private DateTimePicker dtpOccStart, dtpOccEnd;
        private Button btnGetRevenue, btnGetAvailable, btnGetCheckouts, btnGetOccupancy, btnGetComplaints;

        public MainForm()
        {
            Text = "АРМ Администратора гостиницы";
            Width = 1200;
            Height = 800;
            StartPosition = FormStartPosition.CenterScreen;

            InitializeComponent();
            Load += MainForm_Load;
        }

        private void InitializeComponent()
        {
            tabControl = new TabControl { Dock = DockStyle.Fill };

            //Rooms 
            var tabRooms = new TabPage("Номера");
            var panelRoomsTop = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 120, AutoScroll = true };

            panelRoomsTop.Controls.Add(new Label { Text = "Номер" });
            txtRoomNumber = new TextBox { Width = 80 };
            panelRoomsTop.Controls.Add(txtRoomNumber);

            panelRoomsTop.Controls.Add(new Label { Text = "Тип" });
            txtRoomType = new TextBox { Width = 120 };
            panelRoomsTop.Controls.Add(txtRoomType);

            panelRoomsTop.Controls.Add(new Label { Text = "Вместимость" });
            txtRoomCapacity = new TextBox { Width = 50 };
            panelRoomsTop.Controls.Add(txtRoomCapacity);

            panelRoomsTop.Controls.Add(new Label { Text = "Цена/сут." });
            txtRoomPrice = new TextBox { Width = 80 };
            panelRoomsTop.Controls.Add(txtRoomPrice);

            panelRoomsTop.Controls.Add(new Label { Text = "Описание" });
            txtRoomDesc = new TextBox { Width = 300 };
            panelRoomsTop.Controls.Add(txtRoomDesc);

            btnAddRoom = new Button { Width = 100, Text = "Добавить номер" };
            btnAddRoom.Click += BtnAddRoom_Click;
            panelRoomsTop.Controls.Add(btnAddRoom);

            btnUpdatePrice = new Button { Width = 180, Text = "Изменить цену (по номеру)" };
            btnUpdatePrice.Click += BtnUpdatePrice_Click;
            panelRoomsTop.Controls.Add(btnUpdatePrice);

            btnRefreshRooms = new Button { Width = 130, Text = "Обновить список" };
            btnRefreshRooms.Click += (s, e) => LoadRooms();
            panelRoomsTop.Controls.Add(btnRefreshRooms);

            dgvRooms = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false };
            tabRooms.Controls.Add(dgvRooms);
            tabRooms.Controls.Add(panelRoomsTop);

            //Clients
            var tabClients = new TabPage("Клиенты");
            var panelClientsTop = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 140, AutoScroll = true };

            panelClientsTop.Controls.Add(new Label { Text = "Имя" });
            txtFirstName = new TextBox { Width = 120 };
            panelClientsTop.Controls.Add(txtFirstName);

            panelClientsTop.Controls.Add(new Label { Text = "Фамилия" });
            txtLastName = new TextBox { Width = 120 };
            panelClientsTop.Controls.Add(txtLastName);

            panelClientsTop.Controls.Add(new Label { Text = "Отчество" });
            txtPatronymic = new TextBox { Width = 120 };
            panelClientsTop.Controls.Add(txtPatronymic);

            panelClientsTop.Controls.Add(new Label { Text = "Паспорт" });
            txtPassport = new TextBox { Width = 140 };
            panelClientsTop.Controls.Add(txtPassport);

            panelClientsTop.Controls.Add(new Label { Text = "Телефон" });
            txtPhone = new TextBox { Width = 120 };
            panelClientsTop.Controls.Add(txtPhone);

            panelClientsTop.Controls.Add(new Label { Text = "Email" });
            txtEmail = new TextBox { Width = 160 };
            panelClientsTop.Controls.Add(txtEmail);

            btnAddClient = new Button { Width = 150, Text = "Добавить клиента" };
            btnAddClient.Click += BtnAddClient_Click;
            panelClientsTop.Controls.Add(btnAddClient);

            btnRefreshClients = new Button { Width = 150, Text = "Обновить список" };
            btnRefreshClients.Click += (s, e) => LoadClients();
            panelClientsTop.Controls.Add(btnRefreshClients);

            btnClientHistory = new Button {Width = 230, Text = "История клиента (выбрать в списке)" };
            btnClientHistory.Click += BtnClientHistory_Click;
            panelClientsTop.Controls.Add(btnClientHistory);

            dgvClients = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false };
            tabClients.Controls.Add(dgvClients);
            tabClients.Controls.Add(panelClientsTop);

            // Bookings
            var tabBookings = new TabPage("Бронирования");
            var panelBookingsTop = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 180, AutoScroll = true };

            panelBookingsTop.Controls.Add(new Label { Text = "Клиент" });
            cbClientsForBooking = new ComboBox { Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            panelBookingsTop.Controls.Add(cbClientsForBooking);

            panelBookingsTop.Controls.Add(new Label { Text = "Номер" });
            cbRoomsForBooking = new ComboBox { Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            panelBookingsTop.Controls.Add(cbRoomsForBooking);

            panelBookingsTop.Controls.Add(new Label { Text = "Заезд" });
            dtpCheckIn = new DateTimePicker { Width = 120 };
            panelBookingsTop.Controls.Add(dtpCheckIn);

            panelBookingsTop.Controls.Add(new Label { Text = "Выезд" });
            dtpCheckOut = new DateTimePicker { Width = 120 };
            panelBookingsTop.Controls.Add(dtpCheckOut);

            panelBookingsTop.Controls.Add(new Label { Text = "Гостей" });
            nudGuests = new NumericUpDown { Minimum = 1, Maximum = 10, Value = 1, Width = 60 };
            panelBookingsTop.Controls.Add(nudGuests);

            panelBookingsTop.Controls.Add(new Label { Text = "Комментарии" });
            txtBookingComments = new TextBox { Width = 300 };
            panelBookingsTop.Controls.Add(txtBookingComments);

            btnAddBooking = new Button {Width = 150, Text = "Создать бронирование" };
            btnAddBooking.Click += BtnAddBooking_Click;
            panelBookingsTop.Controls.Add(btnAddBooking);

            panelBookingsTop.Controls.Add(new Label { Width = 150, Text = "Статус (для изменения)" });
            cbBookingStatus = new ComboBox { Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cbBookingStatus.Items.AddRange(new string[] { "Подтверждена", "Заселен", "Завершено", "Отменена" });
            panelBookingsTop.Controls.Add(cbBookingStatus);

            btnUpdateBookingStatus = new Button {Width = 200, Text = "Изменить статус (по выделению)" };
            btnUpdateBookingStatus.Click += BtnUpdateBookingStatus_Click;
            panelBookingsTop.Controls.Add(btnUpdateBookingStatus);

            btnGetInvoice = new Button {Width =270, Text = "Показать счет (по выделенному бронированию)" };
            btnGetInvoice.Click += BtnGetInvoice_Click;
            panelBookingsTop.Controls.Add(btnGetInvoice);

            dgvBookings = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false };
            tabBookings.Controls.Add(dgvBookings);
            tabBookings.Controls.Add(panelBookingsTop);

            //Services 
            var tabServices = new TabPage("Услуги");
            var panelServicesTop = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, AutoScroll = true };
            btnRefreshServices = new Button { Width=150, Text = "Обновить прайс" };
            btnRefreshServices.Click += (s, e) => LoadServices();
            panelServicesTop.Controls.Add(btnRefreshServices);
            dgvServices = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false };
            tabServices.Controls.Add(dgvServices);
            tabServices.Controls.Add(panelServicesTop);

            // Reports 
            var tabReports = new TabPage("Отчёты");
            var panelReportsTop = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 140, AutoScroll = true };

            panelReportsTop.Controls.Add(new Label { Text = "Выручка с" });
            dtpRevStart = new DateTimePicker { Width = 120, Value = DateTime.Today.AddMonths(-1) };
            panelReportsTop.Controls.Add(dtpRevStart);
            panelReportsTop.Controls.Add(new Label { Text = "по" });
            dtpRevEnd = new DateTimePicker { Width = 120, Value = DateTime.Today };
            panelReportsTop.Controls.Add(dtpRevEnd);
            btnGetRevenue = new Button { Width=150, Text = "Получить выручку" };
            btnGetRevenue.Click += BtnGetRevenue_Click;
            panelReportsTop.Controls.Add(btnGetRevenue);

            panelReportsTop.Controls.Add(new Label { Text = "Свободные номера на" });
            dtpAvail = new DateTimePicker { Width = 120, Value = DateTime.Today };
            panelReportsTop.Controls.Add(dtpAvail);
            btnGetAvailable = new Button { Width = 150, Text = "Показать свободные" };
            btnGetAvailable.Click += BtnGetAvailable_Click;
            panelReportsTop.Controls.Add(btnGetAvailable);

            panelReportsTop.Controls.Add(new Label { Text = "Освобождаются к" });
            dtpCheckout = new DateTimePicker { Width = 120, Value = DateTime.Today };
            panelReportsTop.Controls.Add(dtpCheckout);
            btnGetCheckouts = new Button { Width = 150, Text = "Показать выезды" };
            btnGetCheckouts.Click += BtnGetCheckouts_Click;
            panelReportsTop.Controls.Add(btnGetCheckouts);

            panelReportsTop.Controls.Add(new Label { Text = "Загруженность с" });
            dtpOccStart = new DateTimePicker { Width = 120, Value = DateTime.Today.AddMonths(-1) };
            panelReportsTop.Controls.Add(dtpOccStart);
            panelReportsTop.Controls.Add(new Label { Text = "по" });
            dtpOccEnd = new DateTimePicker { Width = 120, Value = DateTime.Today };
            panelReportsTop.Controls.Add(dtpOccEnd);
            btnGetOccupancy = new Button { Width = 180, Text = "Показать загруженность" };
            btnGetOccupancy.Click += BtnGetOccupancy_Click;
            panelReportsTop.Controls.Add(btnGetOccupancy);

            btnGetComplaints = new Button { Width = 180, Text = "Показать все жалобы" };
            btnGetComplaints.Click += BtnGetComplaints_Click;
            panelReportsTop.Controls.Add(btnGetComplaints);

            dgvReports = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false };
            tabReports.Controls.Add(dgvReports);
            tabReports.Controls.Add(panelReportsTop);

            // Add
            tabControl.TabPages.Add(tabRooms);
            tabControl.TabPages.Add(tabClients);
            tabControl.TabPages.Add(tabBookings);
            tabControl.TabPages.Add(tabServices);
            tabControl.TabPages.Add(tabReports);

            Controls.Add(tabControl);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadRooms();
            LoadClients();
            LoadBookings();
            LoadServices();
        }

        #region Rooms
        private void LoadRooms()
        {
            try
            {
                var dt = DbHelper.ExecuteDataTable("sp_Rooms_GetActive");
                dgvRooms.DataSource = dt;
                LoadRoomsToComboBox();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки номеров: " + ex.Message);
            }
        }

        private void BtnAddRoom_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtRoomNumber.Text))
                {
                    MessageBox.Show("Укажите номер");
                    return;
                }

                var parameters = new Dictionary<string, object>
                {
                    {"@RoomNumber", txtRoomNumber.Text.Trim()},
                    {"@RoomType", txtRoomType.Text.Trim()},
                    {"@Capacity", int.Parse(txtRoomCapacity.Text.Trim())},
                    {"@PricePerNight", decimal.Parse(txtRoomPrice.Text.Trim(), CultureInfo.CurrentCulture)},
                    {"@Description", txtRoomDesc.Text.Trim()}
                };

                DbHelper.ExecuteNonQuery("sp_Room_Insert", parameters);
                MessageBox.Show("Номер добавлен");
                LoadRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления номера: " + ex.Message);
            }
        }

        private void BtnUpdatePrice_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtRoomNumber.Text) || string.IsNullOrWhiteSpace(txtRoomPrice.Text))
                {
                    MessageBox.Show("Укажите номер и новую цену");
                    return;
                }

                var parameters = new Dictionary<string, object>
                {
                    {"@RoomNumber", txtRoomNumber.Text.Trim()},
                    {"@NewPrice", decimal.Parse(txtRoomPrice.Text.Trim(), CultureInfo.CurrentCulture)}
                };

                DbHelper.ExecuteNonQuery("sp_Room_UpdatePrice", parameters);
                MessageBox.Show("Цена обновлена");
                LoadRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения цены: " + ex.Message);
            }
        }

        private void LoadRoomsToComboBox()
        {
            try
            {
                var dt = DbHelper.ExecuteDataTable("sp_Rooms_GetActive");
                cbRoomsForBooking.Items.Clear();
                foreach (System.Data.DataRow r in dt.Rows)
                {
                    // нал столбца RoomID и RoomNumber
                    var rid = r["RoomID"].ToString();
                    var rnum = r["RoomNumber"].ToString();
                    cbRoomsForBooking.Items.Add(new ComboboxItem { Text = $"{rnum} (ID:{rid})", Value = rid });
                }
                if (cbRoomsForBooking.Items.Count > 0) cbRoomsForBooking.SelectedIndex = 0;
            }
            catch { /* молча */ }
        }
        #endregion

        #region Clients
        private void LoadClients()
        {
            try
            {
                var dt = DbHelper.ExecuteDataTable("SELECT ClientID, FirstName, LastName, Patronymic, PhoneNumber, Email, PassportData FROM Clients", System.Data.CommandType.Text);
                dgvClients.DataSource = dt;
                LoadClientsToComboBox();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки клиентов: " + ex.Message);
            }
        }

        private void BtnAddClient_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text) || string.IsNullOrWhiteSpace(txtPassport.Text))
                {
                    MessageBox.Show("Заполните ФИО и паспорт");
                    return;
                }

                var parameters = new Dictionary<string, object>
                {
                    {"@FirstName", txtFirstName.Text.Trim()},
                    {"@LastName", txtLastName.Text.Trim()},
                    {"@Patronymic", string.IsNullOrWhiteSpace(txtPatronymic.Text) ? (object)DBNull.Value : txtPatronymic.Text.Trim()},
                    {"@DateOfBirth", DBNull.Value}, // можно добавить поле в форму позже
                    {"@PassportData", txtPassport.Text.Trim()},
                    {"@PhoneNumber", txtPhone.Text.Trim()},
                    {"@Email", string.IsNullOrWhiteSpace(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim()}
                };

                DbHelper.ExecuteNonQuery("sp_Client_Insert", parameters);
                MessageBox.Show("Клиент добавлен");
                LoadClients();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления клиента: " + ex.Message);
            }
        }

        private void BtnClientHistory_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvClients.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Выделите клиента в таблице слева");
                    return;
                }

                var clientId = dgvClients.SelectedRows[0].Cells["ClientID"].Value;
                var parameters = new Dictionary<string, object> { { "@ClientID", clientId } };
                var dt = DbHelper.ExecuteDataTable("sp_Client_GetHistory", System.Data.CommandType.StoredProcedure, parameters);
                // отдельном окне
                var f = new ResultForm(dt, $"История клиента ID={clientId}");
                f.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка получения истории: " + ex.Message);
            }
        }

        private void LoadClientsToComboBox()
        {
            try
            {
                var dt = DbHelper.ExecuteDataTable("SELECT ClientID, FirstName, LastName FROM Clients", System.Data.CommandType.Text);
                cbClientsForBooking.Items.Clear();
                foreach (DataRow r in dt.Rows)
                {
                    var id = r["ClientID"].ToString();
                    var name = $"{r["FirstName"]} {r["LastName"]}";
                    cbClientsForBooking.Items.Add(new ComboboxItem { Text = $"{name} (ID:{id})", Value = id });
                }
                if (cbClientsForBooking.Items.Count > 0) cbClientsForBooking.SelectedIndex = 0;
            }
            catch { }
        }
        #endregion

        #region Bookings
        private void LoadBookings()
        {
            try
            {
                var sql = @"
SELECT 
    b.BookingID,
    c.FirstName + ' ' + c.LastName AS ClientName,
    r.RoomNumber,
    r.RoomType,
    b.CheckInDate,
    b.CheckOutDate,
    b.BookingStatus,
    b.NumberOfGuests,
    b.Comments
FROM Bookings b
JOIN Clients c ON b.ClientID = c.ClientID
JOIN Rooms r ON b.RoomID = r.RoomID
ORDER BY b.CheckInDate DESC";
                var dt = DbHelper.ExecuteDataTable(sql, System.Data.CommandType.Text);
                dgvBookings.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки бронирований: " + ex.Message);
            }
        }

        private void BtnAddBooking_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbClientsForBooking.SelectedItem == null || cbRoomsForBooking.SelectedItem == null)
                {
                    MessageBox.Show("Выберите клиента и номер");
                    return;
                }

                var clientId = ((ComboboxItem)cbClientsForBooking.SelectedItem).Value;
                var roomId = ((ComboboxItem)cbRoomsForBooking.SelectedItem).Value;

                if (dtpCheckIn.Value.Date >= dtpCheckOut.Value.Date)
                {
                    MessageBox.Show("Дата выезда должна быть позже даты заезда");
                    return;
                }

                var parameters = new Dictionary<string, object>
                {
                    {"@ClientID", int.Parse(clientId)},
                    {"@RoomID", int.Parse(roomId)},
                    {"@CheckInDate", dtpCheckIn.Value.Date},
                    {"@CheckOutDate", dtpCheckOut.Value.Date},
                    {"@NumberOfGuests", (int)nudGuests.Value},
                    {"@Comments", string.IsNullOrWhiteSpace(txtBookingComments.Text) ? (object)DBNull.Value : txtBookingComments.Text.Trim()}
                };

                DbHelper.ExecuteNonQuery("sp_Booking_Insert", parameters);
                MessageBox.Show("Бронирование создано");
                LoadBookings();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка создания бронирования: " + ex.Message);
            }
        }

        private void BtnUpdateBookingStatus_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvBookings.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Выделите бронирование в списке");
                    return;
                }

                if (cbBookingStatus.SelectedItem == null)
                {
                    MessageBox.Show("Выберите новый статус");
                    return;
                }

                var bookingId = dgvBookings.SelectedRows[0].Cells["BookingID"].Value;
                var parameters = new Dictionary<string, object>
                {
                    {"@BookingID", bookingId},
                    {"@NewStatus", cbBookingStatus.SelectedItem.ToString()}
                };

                DbHelper.ExecuteNonQuery("sp_Booking_UpdateStatus", parameters);
                MessageBox.Show("Статус изменён");
                LoadBookings();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения статуса: " + ex.Message);
            }
        }

        private void BtnGetInvoice_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvBookings.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Выделите бронирование");
                    return;
                }

                var bookingId = dgvBookings.SelectedRows[0].Cells["BookingID"].Value;
                var parameters = new Dictionary<string, object> { { "@BookingID", bookingId } };
                var dt = DbHelper.ExecuteDataTable("sp_Booking_GetInvoice", System.Data.CommandType.StoredProcedure, parameters);

                var f = new ResultForm(dt, $"Счет для бронирования ID={bookingId}");
                f.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка формирования счёта: " + ex.Message);
            }
        }
        #endregion

        #region Services
        private void LoadServices()
        {
            try
            {
                var dt = DbHelper.ExecuteDataTable("sp_Services_GetAll");
                dgvServices.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки услуг: " + ex.Message);
            }
        }
        #endregion

        #region Reports
        private void BtnGetRevenue_Click(object sender, EventArgs e)
        {
            try
            {
                var parameters = new Dictionary<string, object>
                {
                    {"@StartDate", dtpRevStart.Value.Date},
                    {"@EndDate", dtpRevEnd.Value.Date}
                };
                var dt = DbHelper.ExecuteDataTable("sp_Reports_GetRevenue", System.Data.CommandType.StoredProcedure, parameters);
                dgvReports.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка получения выручки: " + ex.Message);
            }
        }

        private void BtnGetAvailable_Click(object sender, EventArgs e)
        {
            try
            {
                var parameters = new Dictionary<string, object> { { "@TargetDate", dtpAvail.Value.Date } };
                var dt = DbHelper.ExecuteDataTable("sp_Rooms_GetAvailable", System.Data.CommandType.StoredProcedure, parameters);
                dgvReports.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка получения свободных номеров: " + ex.Message);
            }
        }

        private void BtnGetCheckouts_Click(object sender, EventArgs e)
        {
            try
            {
                var parameters = new Dictionary<string, object> { { "@TargetDate", dtpCheckout.Value.Date } };
                var dt = DbHelper.ExecuteDataTable("sp_Rooms_GetCheckouts", System.Data.CommandType.StoredProcedure, parameters);
                dgvReports.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка получения выездов: " + ex.Message);
            }
        }

        private void BtnGetOccupancy_Click(object sender, EventArgs e)
        {
            try
            {
                var parameters = new Dictionary<string, object>
                {
                    {"@StartDate", dtpOccStart.Value.Date},
                    {"@EndDate", dtpOccEnd.Value.Date}
                };
                var dt = DbHelper.ExecuteDataTable("sp_Reports_GetOccupancy", System.Data.CommandType.StoredProcedure, parameters);
                dgvReports.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка получения отчёта по загруженности: " + ex.Message);
            }
        }

        private void BtnGetComplaints_Click(object sender, EventArgs e)
        {
            try
            {
                var dt = DbHelper.ExecuteDataTable("sp_Complaints_GetAll");
                dgvReports.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка получения жалоб: " + ex.Message);
            }
        }
        #endregion
    }

    // Вспомогательная оболочка для хранения текста+значения в combobox
    public class ComboboxItem
    {
        public string Text { get; set; }
        public string Value { get; set; }
        public override string ToString() => Text;
    }
}
