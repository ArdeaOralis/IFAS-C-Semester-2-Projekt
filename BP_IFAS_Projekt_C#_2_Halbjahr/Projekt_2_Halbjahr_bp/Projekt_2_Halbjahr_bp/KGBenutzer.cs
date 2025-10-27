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
    public partial class KGBenutzer : Form
    {
        OleDbCommand CMD = new OleDbCommand();
        OleDbConnection CON = new OleDbConnection($"Provider=Microsoft.ACE.OLEDB.12.0; Data Source = LohnAR.accdb");
        //OleDbDataReader DR = null;
        DataSet DS = new DataSet();
        OleDbDataAdapter DA = new OleDbDataAdapter();

        bool admin_op;
        public KGBenutzer(bool ad_op)
        {
            InitializeComponent();
            this.Icon = new Icon("lohn.ico");
            StartPosition = FormStartPosition.CenterScreen;

            admin_op = ad_op;
        }

        private void KGBenutzer_Load(object sender, EventArgs e)
        {
            BenKontenGrid.ReadOnly = true;
            AbteilungGrid.ReadOnly = true;
            PersonalGrid.ReadOnly = true;
            BenKontenGrid.AllowUserToAddRows = false;
            AbteilungGrid.AllowUserToAddRows = false;
            PersonalGrid.AllowUserToAddRows = false;
            BenKontenGrid.AllowUserToDeleteRows = false;
            AbteilungGrid.AllowUserToDeleteRows = false;
            PersonalGrid.AllowUserToDeleteRows = false;

            label4.Text = "";
            label5.Text = "";
            label6.Text = "";
            label7.Text = "";
            label8.Text = "";

            TBnr.Visible = false;
            TB2.Visible = false;
            TB3.Visible = false;
            TB4.Visible = false;
            TB5.Visible = false;

            ADRECHT.Visible = false;

            try
            {
                CON.Open();
            }
            catch (Exception a)
            {
                if (CON.State != System.Data.ConnectionState.Open)
                {
                    MessageBox.Show($"Verbindung nicht geöffnet.{a}");
                }
                this.Close();
            }
            try
            {
                OleDbDataAdapter DA1 = new OleDbDataAdapter("select * from Benutzerkonto where ben_aktiv = True order by ben_nr asc", CON);
                OleDbDataAdapter DA2 = new OleDbDataAdapter("select * from Personal where per_aktiv = True order by per_nr asc", CON);
                OleDbDataAdapter DA3 = new OleDbDataAdapter("select * from Abteilung where abt_aktiv = True order by abt_nr asc", CON);

                DS.Clear();

                DA1.Fill(DS, "Benutzer");
                DA2.Fill(DS, "Personal");
                DA3.Fill(DS, "Abteilung");

                BenKontenGrid.DataSource = DS;
                BenKontenGrid.DataMember = "Benutzer";

                PersonalGrid.DataSource = DS;
                PersonalGrid.DataMember = "Personal";

                AbteilungGrid.DataSource = DS;
                AbteilungGrid.DataMember = "Abteilung";

                CON.Close();

                BenKontenGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                PersonalGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                AbteilungGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                //BenKontenGrid.Columns[0].Width = 75;
            }
            catch (Exception a)
            {
                MessageBox.Show("Zugriffsfehler (SequentiellesSuchen): " + a);
                Application.Exit();
            }
        }

        private void BAP_LIST_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            switch (BAP_LIST.Text)
            {
                case "Benutzerkonten":
                    label4.Text = "Benutzer Nr.:";
                    label5.Text = "Benutzer Personal Nr.:";
                    label6.Text = "Benutzer Name:";
                    label7.Text = "Passwort:";
                    label8.Text = "";

                    TBnr.Visible = true;
                    TB2.Visible = true;
                    TB3.Visible = true;
                    TB4.Visible = true;
                    TB5.Visible = false;

                    TBnr.Text = string.Empty;
                    TB2.Text = string.Empty;
                    TB3.Text = string.Empty;
                    TB4.Text = string.Empty;
                    TB5.Text = string.Empty;

                    TBnr.ReadOnly = false;
                    TB2.ReadOnly = false;
                    TB3.ReadOnly = false;
                    TB4.ReadOnly = false;
                    TB5.ReadOnly = false;

                    ADRECHT.Visible = admin_op;
                    break;


                case "Abteilung":
                    label4.Text = "Abteilungs Nr.:";
                    label5.Text = "Abteilungs Name:";
                    label6.Text = "";
                    label7.Text = "";
                    label8.Text = "";

                    TBnr.Visible = true;
                    TB2.Visible = true;
                    TB3.Visible = false;
                    TB4.Visible = false;
                    TB5.Visible = false;

                    TBnr.Text = string.Empty;
                    TB2.Text = string.Empty;
                    TB3.Text = string.Empty;
                    TB4.Text = string.Empty;
                    TB5.Text = string.Empty;

                    TBnr.ReadOnly = false;
                    TB2.ReadOnly = false;
                    TB3.ReadOnly = false;
                    TB4.ReadOnly = false;
                    TB5.ReadOnly = false;
                    break;

                case "Personal":
                    label4.Text = "Personal Nr.:";
                    label5.Text = "Personal Vorname:";
                    label6.Text = "Personal Name:";
                    label7.Text = "Personal Abteilungs Nr.:";
                    label8.Text = "Personal Abrechnungs Nr.:";

                    TBnr.Visible = true;
                    TB2.Visible = true;
                    TB3.Visible = true;
                    TB4.Visible = true;
                    TB5.Visible = true;
                    break;
            }
            PrüfeKombi();
        }

        private void BEARB_LIST_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (BAP_LIST.Text == "Personal")
            {
                switch (BEARB_LIST.Text)
                {
                    case "Hinzufügen":
                        TBnr.Text = string.Empty;
                        TB2.Text = string.Empty;
                        TB3.Text = string.Empty;
                        TB4.Text = string.Empty;
                        TB5.Text = string.Empty;

                        AutoPesonalNr(out int newPerNr, out int newPerAbrNr);

                        TBnr.Text = newPerNr.ToString();
                        TB5.Text = newPerAbrNr.ToString();

                        TBnr.ReadOnly = true;
                        TB5.ReadOnly = true;

                        TB2.ReadOnly = false;
                        TB3.ReadOnly = false;
                        TB4.ReadOnly = false;
                        break;

                    case "Bearbeiten":
                        TBnr.Text = string.Empty;
                        TB2.Text = string.Empty;
                        TB3.Text = string.Empty;
                        TB4.Text = string.Empty;
                        TB5.Text = string.Empty;

                        TBnr.ReadOnly = false;
                        TB2.ReadOnly = false;
                        TB3.ReadOnly = false;
                        TB4.ReadOnly = false;
                        TB5.ReadOnly = false;
                        break;

                    case "Löschen":
                        TBnr.Text = string.Empty;
                        TB2.Text = string.Empty;
                        TB3.Text = string.Empty;
                        TB4.Text = string.Empty;
                        TB5.Text = string.Empty;

                        TBnr.ReadOnly = false;
                        TB2.ReadOnly = false;
                        TB3.ReadOnly = false;
                        TB4.ReadOnly = false;
                        TB5.ReadOnly = false;
                        break;
                }
            }
            /*else
            {
                TBnr.Text = string.Empty;
                TB2.Text = string.Empty;
                TB3.Text = string.Empty;
                TB4.Text = string.Empty;
                TB5.Text = string.Empty;

                TBnr.ReadOnly = false;
                TB2.ReadOnly = false;
                TB3.ReadOnly = false;
                TB4.ReadOnly = false;
                TB5.ReadOnly = false;
            }*/
            PrüfeKombi();
        }

        private void PrüfeKombi()
        {
            string bereich = BAP_LIST.Text;
            string aktion = BEARB_LIST.Text;
            string kombination = $"{bereich}_{aktion}";
        }

        private void AutoPesonalNr(out int newPerNr, out int newPerAbrNr)
        {
            newPerNr = 1;
            newPerAbrNr = 1;

            try
            {
                CMD.Connection = CON;
                CMD.Parameters.Clear();

                //auto per_nr
                CMD.CommandText = "select max(per_nr) from Personal";
                CON.Open();
                object maxPerNr = CMD.ExecuteScalar();
                newPerNr = (maxPerNr != DBNull.Value) ? Convert.ToInt32(maxPerNr) + 1 : 1;
                CON.Close();

                //auto per_abr2_nr
                CMD.CommandText = "select max(per_abr2_nr) from Personal";
                CON.Open();
                object maxPerAbrNr = CMD.ExecuteScalar();
                newPerAbrNr = (maxPerAbrNr != DBNull.Value) ? Convert.ToInt32(maxPerAbrNr) + 1 : 1;
                CON.Close();

                TBnr.Text = newPerNr.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler beim Ermitteln der Personal-/Abrechnungsnummer: " + ex.Message);
                if (CON.State == ConnectionState.Open) CON.Close();
            }
        }

        private void ENTER_Click(object sender, EventArgs e)
        {
            string bereich = BAP_LIST.Text;
            string aktion = BEARB_LIST.Text;
            string kombination = $"{bereich}_{aktion}";

            bool bit = true;

            switch (kombination)
            {
                case "Personal_Hinzufügen":
                    try
                    {
                        CMD.Connection = CON;
                        CMD.Parameters.Clear();

                        CMD.CommandText = $"insert into Personal (per_nr, per_vorname, per_name, " +
                                $"per_abt_nr, per_abr2_nr, per_aktiv) values (?, ?, ?, ?, ?, {bit})";

                        CMD.Parameters.AddWithValue("?", Convert.ToInt32(TBnr.Text));
                        CMD.Parameters.AddWithValue("?", TB2.Text);
                        CMD.Parameters.AddWithValue("?", TB3.Text);
                        CMD.Parameters.AddWithValue("?", Convert.ToInt32(TB4.Text));
                        CMD.Parameters.AddWithValue("?", Convert.ToInt32(TB5.Text));

                        CON.Open();
                        int vergleich = CMD.ExecuteNonQuery();
                        CON.Close();

                        MessageBox.Show(vergleich != 0 ? "Personal erfolgreich hinzugefügt." : "Kein Eintrag vorgenommen.");

                        UPDATE_GRID();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Fehler beim Einfügen: " + ex.Message);
                        if (CON.State == ConnectionState.Open) CON.Close();
                    }
                    break;


                case "Personal_Bearbeiten":
                    try
                    {
                        int p_index_u = Convert.ToInt32(TBnr.Text);
                        string update_PERSONAL = "update Personal set ";
                        List<string> p_listupdate = new List<string>();

                        if (!string.IsNullOrWhiteSpace(TB2.Text))
                            p_listupdate.Add($"per_vorname = '{TB2.Text.Replace("'", "''")}'");

                        if (!string.IsNullOrWhiteSpace(TB3.Text))
                            p_listupdate.Add($"per_name = '{TB3.Text.Replace("'", "''")}'");

                        int abtNr = -1;
                        if (int.TryParse(TB4.Text, out abtNr))
                            p_listupdate.Add($"per_abt_nr = {abtNr}");

                        if (int.TryParse(TB5.Text, out int abrNr))
                            p_listupdate.Add($"per_abr2_nr = {abrNr}");

                        if (p_listupdate.Count == 0)
                        {
                            MessageBox.Show("Keine gültigen Werte zum Aktualisieren eingegeben.");
                            return;
                        }

                        update_PERSONAL += string.Join(", ", p_listupdate) + $" where per_nr = {p_index_u}";

                        CMD.Connection = CON;
                        CMD.CommandText = update_PERSONAL;

                        CON.Open();
                        int erfolgPersonal = CMD.ExecuteNonQuery();

                        //wenn Abteilung 1 = Personal
                        if (abtNr == 1)
                        {
                            string update_BENUTZER = "update Benutzerkonto set ";
                            List<string> b_listupdate = new List<string>();

                            if (!string.IsNullOrWhiteSpace(TB3.Text))
                                b_listupdate.Add($"ben_name = '{TB3.Text.Replace("'", "''")}'");

                            if (b_listupdate.Count > 0)
                            {
                                update_BENUTZER += string.Join(", ", b_listupdate) + $" where ben_per_nr = {p_index_u}";

                                CMD.CommandText = update_BENUTZER;
                                int erfolgBenutzer = CMD.ExecuteNonQuery();
                                if (erfolgBenutzer != 0)
                                {
                                    MessageBox.Show("Benutzerkonto wurde ebenfalls aktualisiert.");
                                }
                            }
                        }

                        CON.Close();

                        MessageBox.Show(erfolgPersonal != 0 ? "Personal erfolgreich aktualisiert." : "Kein Personal-Datensatz wurde geändert.");

                        UPDATE_GRID();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Fehler beim Aktualisieren: " + ex.Message);
                        if (CON.State == ConnectionState.Open) CON.Close();
                    }
                    break;


                case "Personal_Löschen":
                    try
                    {
                        int p_index_d = System.Convert.ToInt32(TBnr.Text);

                        CMD.CommandText = $"update Personal set per_aktiv = False where per_nr = {p_index_d}";
                        CMD.Connection = CON;

                        CON.Open();
                        int vergleich = CMD.ExecuteNonQuery();
                        CON.Close();

                        MessageBox.Show(vergleich != 0 ? "Personal wurde deaktiviert." : "Fehler beim Deaktivieren des Personals.");

                        UPDATE_GRID();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Fehler beim Deaktivieren: " + ex.Message);
                        if (CON.State == ConnectionState.Open) CON.Close();
                    }
                    break;


                case "Abteilung_Hinzufügen":
                    try
                    {
                        CMD.Connection = CON;
                        CMD.Parameters.Clear();

                        CMD.CommandText = $"insert into Abteilung (abt_nr, abt_name, abt_aktiv) values (?, ?, {bit})";

                        CMD.Parameters.AddWithValue("?", Convert.ToInt32(TBnr.Text));
                        CMD.Parameters.AddWithValue("?", TB2.Text);

                        CON.Open();
                        int vergleich = CMD.ExecuteNonQuery();
                        CON.Close();

                        MessageBox.Show(vergleich != 0 ? "Abteilung erfolgreich hinzugefügt." : "Kein Eintrag vorgenommen.");

                        UPDATE_GRID();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Fehler beim Einfügen: " + ex.Message);
                        if (CON.State == ConnectionState.Open) CON.Close();
                    }
                    break;

                case "Abteilung_Bearbeiten":
                    try
                    {
                        int a_index_u = Convert.ToInt32(TBnr.Text);
                        string update_ABTEILUNG = "update Personal set ";
                        List<string> a_listupdate = new List<string>();

                        if (!string.IsNullOrWhiteSpace(TB2.Text))
                            a_listupdate.Add($"abt_name = '{TB2.Text.Replace("'", "''")}'");

                        if (a_listupdate.Count == 0)
                        {
                            MessageBox.Show("Keine gültigen Werte zum Aktualisieren eingegeben.");
                            return;
                        }

                        update_ABTEILUNG += string.Join(", ", a_listupdate) + $" where per_nr = {a_index_u}";

                        CMD.Connection = CON;
                        CMD.CommandText = update_ABTEILUNG;

                        CON.Open();
                        int erfolgAbteilung = CMD.ExecuteNonQuery();
                        CON.Close();

                        MessageBox.Show(erfolgAbteilung != 0 ? "Abteilung erfolgreich aktualisiert." : "Keine Abteilung wurde geändert.");

                        UPDATE_GRID();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Fehler beim Aktualisieren: " + ex.Message);
                        if (CON.State == ConnectionState.Open) CON.Close();
                    }
                    break;

                case "Abteilung_Löschen":
                    try
                    {
                        int a_index_d = System.Convert.ToInt32(TBnr.Text);

                        CMD.CommandText = $"update Abteilung set abt_aktiv = False where abt_nr = {a_index_d}";
                        CMD.Connection = CON;

                        CON.Open();
                        int vergleich = CMD.ExecuteNonQuery();
                        CON.Close();

                        MessageBox.Show(vergleich != 0 ? "Abteilung wurde deaktiviert." : "Fehler beim Deaktivieren der Abteilung.");

                        UPDATE_GRID();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Fehler beim Deaktivieren: " + ex.Message);
                        if (CON.State == ConnectionState.Open) CON.Close();
                    }
                    break;

                case "Benutzerkonten_Hinzufügen":
                    try
                    {
                        bool rbit = ADRECHT.Checked ? true : false;

                        CMD.Connection = CON;
                        CMD.Parameters.Clear();

                        CMD.CommandText = $"insert into Benutzerkonten (ben_nr, ben_per_nr, ben_name, " +
                            $"ben_passwort_hash, ben_rechte, ben_aktiv) values (?, ?, ?, ?, {rbit}, {bit})";

                        CMD.Parameters.AddWithValue("?", Convert.ToInt32(TBnr.Text));
                        CMD.Parameters.AddWithValue("?", TB2.Text);
                        CMD.Parameters.AddWithValue("?", TB3.Text);
                        CMD.Parameters.AddWithValue("?", Convert.ToInt32(TB4.Text));

                        CON.Open();
                        int vergleich = CMD.ExecuteNonQuery();
                        CON.Close();

                        MessageBox.Show(vergleich != 0 ? "Benutzerkonto wurde erfolgreich angelegt." : "Kein Eintrag vorgenommen.");

                        UPDATE_GRID();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Fehler beim anlegen: " + ex.Message);
                        if (CON.State == ConnectionState.Open) CON.Close();
                    }
                    break;

                case "Benutzerkonten_Bearbeiten":
                    try
                    {
                        string hash = Convert.ToBase64String(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(TB4.Text)));

                        int b_index_u = Convert.ToInt32(TBnr.Text);
                        string update_BENUTZER = "update Benutzerkonto set ";
                        List<string> b_listupdate = new List<string>();

                        if (int.TryParse(TB2.Text, out int BenPerNr))
                            b_listupdate.Add($"ben_per_nr = {BenPerNr}");

                        if (!string.IsNullOrWhiteSpace(TB3.Text))
                            b_listupdate.Add($"ben_name = '{TB3.Text.Replace("'", "''")}'");

                        if (!string.IsNullOrWhiteSpace(TB4.Text))
                            b_listupdate.Add($"ben_passwort_hash = '{hash.Replace("'", "''")}'");

                        bool rechte = ADRECHT.Checked;
                        b_listupdate.Add("ben_rechte = ?");
                        CMD.Parameters.AddWithValue("?", rechte);

                        if (b_listupdate.Count == 0)
                        {
                            MessageBox.Show("Keine gültigen Werte zum Aktualisieren eingegeben.");
                            return;
                        }

                        update_BENUTZER += string.Join(", ", b_listupdate) + $" where ben_nr = {b_index_u}";

                        CMD.Connection = CON;
                        CMD.CommandText = update_BENUTZER;

                        CON.Open();
                        int erfolgBenutzerkonto = CMD.ExecuteNonQuery();
                        CON.Close();

                        MessageBox.Show(erfolgBenutzerkonto != 0 ? "Benutzerkonto erfolgreich aktualisiert." : "Kein Benutzerkonto wurde geändert.");

                        UPDATE_GRID();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Fehler beim Aktualisieren: " + ex.Message);
                        if (CON.State == ConnectionState.Open) CON.Close();
                    }
                    break;

                case "Benutzerkonten_Löschen":
                    try
                    {
                        CMD.Connection = CON;
                        CMD.Parameters.Clear();

                        CMD.CommandText = "update Benutzerkonten set ben_aktiv = False where ben_nr = ?";

                        CMD.Parameters.AddWithValue("?", Convert.ToInt32(TBnr.Text));

                        CON.Open();
                        int vergleich = CMD.ExecuteNonQuery();
                        CON.Close();

                        MessageBox.Show(vergleich != 0 ? "Benutzerkonto deaktiviert." : "Kein Konto geändert.");
                        UPDATE_GRID();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Fehler beim Deaktivieren: " + ex.Message);
                        if (CON.State == ConnectionState.Open) CON.Close();
                    }
                    break;

                default:
                    break;
            }
        }
        private void UPDATE_GRID()
        {
            try
            {
                CON.Open();

                OleDbDataAdapter DA1 = new OleDbDataAdapter("select * from Benutzerkonto where ben_aktiv = True order by ben_nr asc", CON);
                OleDbDataAdapter DA2 = new OleDbDataAdapter("select * from Personal where per_aktiv = True order by per_nr asc", CON);
                OleDbDataAdapter DA3 = new OleDbDataAdapter("select * from Abteilung where abt_aktiv = True order by abt_nr asc", CON);

                CMD.Parameters.Clear();
                CMD.Connection = CON;

                DS.Clear();

                DA1.Fill(DS, "Benutzer");
                DA2.Fill(DS, "Personal");
                DA3.Fill(DS, "Abteilung");

                BenKontenGrid.DataSource = DS;
                BenKontenGrid.DataMember = "Benutzer";

                PersonalGrid.DataSource = DS;
                PersonalGrid.DataMember = "Personal";

                AbteilungGrid.DataSource = DS;
                AbteilungGrid.DataMember = "Abteilung";

                TBnr.Text = string.Empty;
                TB2.Text = string.Empty;
                TB3.Text = string.Empty;
                TB4.Text = string.Empty;
                TB5.Text = string.Empty;

                CON.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Aktualisieren der Mitarbeiter: {ex.Message}");
                if (CON.State == ConnectionState.Open) CON.Close();
            }
        }

        private void BACK_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void EXIT_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
