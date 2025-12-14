using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data.SqlClient;
using System.Data;

namespace CRUD
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Loadgrid();
        }

        SqlConnection conn= new  SqlConnection("Data Source=DESKTOP-HHK00H5\\SQLEXPRESS;Initial Catalog=PraticeWPFCRUD;Integrated Security=True");


        public void cleardata()
        {
            Name_txt.Clear();
            Gender_txt.Clear();
            City_txt.Clear();
            Age_txt.Clear();

            ID_txt.Clear();

        }

        public void Loadgrid()
        {
            SqlCommand cmd = new SqlCommand("Select * from FirstTable",conn);
            DataTable dt = new DataTable();
            conn.Open();
            SqlDataReader sdr = cmd.ExecuteReader();
            dt.Load(sdr);
            conn.Close();
            datagrid.ItemsSource = dt.DefaultView;
        }

        private void ClearBtn_Click(object sender, RoutedEventArgs e)
        {
            cleardata();
        }



        public bool isValid()
        {
            if (Name_txt.Text == string.Empty )
            {
                MessageBox.Show("Name Is required!","Error",MessageBoxButton.OK,MessageBoxImage.Error);
                return false;
            }
            if (Age_txt.Text == string.Empty )
            {
                MessageBox.Show("Name Is required!","Error",MessageBoxButton.OK,MessageBoxImage.Error);
                return false;
            }
            if (Gender_txt.Text == string.Empty )
            {
                MessageBox.Show("Name Is required!","Error",MessageBoxButton.OK,MessageBoxImage.Error);
                return false;
            }
            if (City_txt.Text == string.Empty )
            {
                MessageBox.Show("Name Is required!","Error",MessageBoxButton.OK,MessageBoxImage.Error);
                return false;
            }
            return true;
        }
        private void InsertBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                if (isValid())
                {
                    SqlCommand cmd = new SqlCommand("Insert into FIrstTable values (@Name, @Age, @Gender, @City)", conn);
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@Name", Name_txt.Text);
                    cmd.Parameters.AddWithValue("@Age", Age_txt.Text);
                    cmd.Parameters.AddWithValue("@Gender", Gender_txt.Text);
                    cmd.Parameters.AddWithValue("@City", City_txt.Text);
                    conn.Open();
                    cmd.ExecuteNonQuery();

                    conn.Close();
                    Loadgrid();
                    MessageBox.Show("Success");
                    cleardata();
                }
            }
            catch(SqlException ex)
            {
                MessageBox.Show(ex.Message); 
            }

        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("delete from FirstTable where ID =" + ID_txt.Text+"",conn);
            try
            {
                cmd.ExecuteNonQuery();
                MessageBox.Show("Dlete");
                conn.Close();
                cleardata();
                Loadgrid();
                conn.Close();

            }
            catch (SqlException ex)

            {
                MessageBox.Show(ex.Message);

            }
            finally
            {
                conn.Close();
            }


             

        }

        private void UpdateBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (isValid())
                {
                    if (ID_txt.Text == string.Empty)
                    {
                        MessageBox.Show("ID is required for update", "Error",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    SqlCommand cmd = new SqlCommand(
                        "UPDATE FirstTable SET Name=@Name, Age=@Age, Gender=@Gender, City=@City WHERE ID=@ID",
                        conn);

                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@ID", ID_txt.Text);
                    cmd.Parameters.AddWithValue("@Name", Name_txt.Text);
                    cmd.Parameters.AddWithValue("@Age", Age_txt.Text);
                    cmd.Parameters.AddWithValue("@Gender", Gender_txt.Text);
                    cmd.Parameters.AddWithValue("@City", City_txt.Text);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        MessageBox.Show("Record Updated Successfully", "Success",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        Loadgrid();
                        cleardata();
                    }
                    else
                    {
                        MessageBox.Show("No record found with this ID", "Warning",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }
    }
}
