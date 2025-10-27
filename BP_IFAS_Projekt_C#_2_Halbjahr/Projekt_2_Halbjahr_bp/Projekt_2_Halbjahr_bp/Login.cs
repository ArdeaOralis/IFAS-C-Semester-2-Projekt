using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;
using System.Globalization;

namespace Projekt_2_Halbjahr_bp
{
    public partial class Login : Form
    {
        OleDbCommand CMD = new OleDbCommand();
        OleDbConnection CON = new OleDbConnection($"Provider=Microsoft.ACE.OLEDB.12.0; Data Source = LohnAR.accdb");
        OleDbDataReader DR = null;
        public Login()
        {
            InitializeComponent();
            this.Icon = new Icon("lohn.ico");
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void Login_Load(object sender, EventArgs e)
        {
            BEN_PW.PasswordChar = '*';

            try
            {
                CON.Open();
            }
            catch (Exception erro)
            {
                if (CON.State != System.Data.ConnectionState.Open)
                {
                    MessageBox.Show($"Verbindung nicht geöffnet.{erro}");
                }
                this.Close();
            }
        }

        private void CONFIRM_Click(object sender, EventArgs e)
        {
            try
            {
                bool admin_op = false;
                string benutzername = BEN_NAME.Text;
                string passwort = BEN_PW.Text;
                string hash = Convert.ToBase64String(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(passwort)));

                CMD.Connection = CON;
                CMD.Parameters.Clear();
                CMD.CommandText = "SELECT ben_passwort_hash, ben_rechte FROM Benutzerkonto WHERE ben_name = @name";
                CMD.Parameters.AddWithValue("@name", benutzername);

                string dbPWHash = "";
                bool rechte = false;
                bool gefunden = false;

                using (OleDbDataReader reader = CMD.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        dbPWHash = reader["ben_passwort_hash"]?.ToString();
                        rechte = Convert.ToBoolean(reader["ben_rechte"]);
                        gefunden = true;
                    }
                }

                if (!gefunden)
                {
                    CMD.Parameters.Clear();
                    CMD.CommandText = "SELECT admin_passwort_hash FROM Admin WHERE admin_name = @name";
                    CMD.Parameters.AddWithValue("@name", benutzername);

                    using (OleDbDataReader reader = CMD.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            dbPWHash = reader["admin_passwort_hash"]?.ToString();
                            rechte = true;
                        }
                    }
                }

                if (!gefunden && hash == dbPWHash && rechte)
                {
                    admin_op = true;
                    Zwischenmenü admin = new Zwischenmenü(admin_op);
                    this.Hide();
                    admin.FormClosed += (s, args) => this.Show();
                    admin.Show();

                    BEN_NAME.Clear();
                    BEN_PW.Clear();
                }
                else if (hash == dbPWHash && rechte)
                {
                    admin_op = false;
                    Zwischenmenü admin = new Zwischenmenü(admin_op);
                    this.Hide();
                    admin.FormClosed += (s, args) => this.Show();
                    admin.Show();

                    BEN_NAME.Clear();
                    BEN_PW.Clear();
                }
                else if (hash == dbPWHash)
                {
                    Lohnabrechnung lohnabrechnung = new Lohnabrechnung();
                    this.Hide();
                    lohnabrechnung.FormClosed += (s, args) => this.Show();
                    lohnabrechnung.Show();

                    BEN_NAME.Clear();
                    BEN_PW.Clear();
                }
                else
                {
                    MessageBox.Show("Benutzername oder Passwort ist falsch.");
                    BEN_PW.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler: " + ex.Message);
            }

            /*MessageBox.Show("Falsches Passwort");

            BEN_PW.Clear();

            MessageBox.Show($"Vergleich:\nHash: {hash}\nDatenbank: {dbPWHash}");

            CMD.CommandText = "UPDATE Benutzerkonto SET ben_passwort_hash = ? WHERE ben_name = ?";
            CMD.Parameters.Clear();
            CMD.Parameters.AddWithValue("?", hash);
            CMD.Parameters.AddWithValue("?", BEN_NAME.Text);

            int erfolg = CMD.ExecuteNonQuery();

            if (erfolg > 0)
            {
                MessageBox.Show("Passwort erfolgreich aktualisiert.");
            }
            else
            {
                MessageBox.Show("Fehler: Kein Datensatz wurde aktualisiert.");
            }*/
        }

            private void CANCEL_Click(object sender, EventArgs e)
            {
                BEN_NAME.Clear();
                BEN_PW.Clear();
            }

            private void EXIT_Click(object sender, EventArgs e)
            {
                Environment.Exit(0);
            }
        }
    }
