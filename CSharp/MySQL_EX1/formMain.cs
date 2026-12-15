using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.BC;

namespace MySQL_EX1
{
    public partial class formMain : Form
    {

        //Variables
        string _server = "localhost";
        int _port = 3306;
        string _database = "phonebook";
        string _id = "root";
        string _pw = "CHANGE_ME";   // 로컬 MySQL 비밀번호로 바꿔서 실행
        string _connectionAddress = "";

        public formMain()
        {
            InitializeComponent();
            Init();
        }

        private void Init()
        {
            _connectionAddress = string.Format("Server={0};" +
                                                "Port={1};" +
                                                "Database={2};" +
                                                "Uid={3};" +
                                                "Pwd={4}",
                                                _server, _port, _database, _id, _pw);
        }

        private void selectTable()
        {
            try
            {
                using (MySqlConnection mysql = new MySqlConnection(_connectionAddress))
                {
                    mysql.Open();
                    string selectQuery = string.Format("SELECT * FROM account");

                    MySqlCommand command = new MySqlCommand(selectQuery, mysql);
                    MySqlDataReader table = command.ExecuteReader();

                    listViewPhoneBook.Items.Clear();

                    while (table.Read())
                    {
                        ListViewItem item = new ListViewItem();
                        item.Text = table["id"].ToString();
                        item.SubItems.Add(table["name"].ToString());
                        item.SubItems.Add(table["phoneNumber"].ToString());

                        listViewPhoneBook.Items.Add(item);
                    }

                    table.Close();
                }
            }
            catch (Exception exc)
            {

                MessageBox.Show(exc.Message);
            }
        }

        private void buttonSelect_Click(object sender, EventArgs e)
        {
            selectTable();
        }

        private void listViewPhoneBook_SelectedIndexChanged(object sender, EventArgs e)
        {
            ListView listview = sender as ListView;

            int index = listview.FocusedItem.Index;
            textBoxName.Text = listview.Items[index].SubItems[1].Text;
            textBoxPhone.Text = listview.Items[index].SubItems[2].Text;
        }

        private void buttonInsert_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection mysql = new MySqlConnection(_connectionAddress))
                {
                    mysql.Open();
                    string insertQuery = $"INSERT INTO account (name, phoneNumber) " +
                                         $"VALUES ('{textBoxName.Text}', '{textBoxPhone.Text}')";

                    MySqlCommand command = new MySqlCommand(insertQuery, mysql);
                    if (command.ExecuteNonQuery() != 1)
                        MessageBox.Show("Failed to insert data.");

                    textBoxName.Text = "";
                    textBoxPhone.Text = "";

                    selectTable();
                }
            }
            catch (Exception exc)
            {

                MessageBox.Show(exc.Message);
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection mysql = new MySqlConnection(_connectionAddress))
                {
                    mysql.Open();
                    int pos = listViewPhoneBook.SelectedItems[0].Index;
                    int index = int.Parse(listViewPhoneBook.Items[pos].Text);
                    string updateQuery = $"UPDATE account SET name = '{textBoxName.Text}', " +
                                         $"phoneNumber = '{textBoxPhone.Text}' " +
                                         $"WHERE id = {index};";

                    MySqlCommand command = new MySqlCommand(updateQuery, mysql);
                    if (command.ExecuteNonQuery() != 1)
                        MessageBox.Show("Failed to delete data");

                    textBoxName.Text = "";
                    textBoxPhone.Text = "";

                    selectTable();
                }
            }
            catch (Exception exc)
            {

                MessageBox.Show(exc.Message);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection mysql = new MySqlConnection(_connectionAddress))
                {
                    mysql.Open();
                    int pos = listViewPhoneBook.SelectedItems[0].Index;
                    int index = int.Parse(listViewPhoneBook.Items[pos].Text);
                    string deleteQuery = string.Format("DELETE FROM account " +
                                                       $"WHERE id = {index}");

                    MySqlCommand command = new MySqlCommand(deleteQuery, mysql);
                    if (command.ExecuteNonQuery() != 1)
                        MessageBox.Show("Failed to delete data.");

                    textBoxName.Text = "";
                    textBoxPhone.Text = "";

                    selectTable();
                }
            }
            catch (Exception exc)
            {

                MessageBox.Show(exc.Message);
            }
        }
    }
} 
