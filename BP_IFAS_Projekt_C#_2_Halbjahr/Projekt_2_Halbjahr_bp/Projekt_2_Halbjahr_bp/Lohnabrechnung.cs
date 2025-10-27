using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;
using System.Globalization;

namespace Projekt_2_Halbjahr_bp
{
    public partial class Lohnabrechnung : Form
    {
        OleDbCommand CMD = new OleDbCommand();
        OleDbConnection CON = new OleDbConnection($"Provider=Microsoft.ACE.OLEDB.12.0; Data Source = LohnAR.accdb");
        OleDbDataReader DR = null;
        DataSet DS = new DataSet();
        OleDbDataAdapter DA = new OleDbDataAdapter();

        public Lohnabrechnung()
        {
            InitializeComponent();
            this.Icon = new Icon("lohn.ico");
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void Lohnabrechnung_Load(object sender, EventArgs e)
        {
            LadeStart();

            try
            {
                CON.Open();
                LadePersonalListe();
                LadeAbrechnungstabelle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler beim Laden: " + ex.Message);
                this.Close();
            }
            finally
            {
                if (CON.State == ConnectionState.Open) CON.Close();
            }
        }
        private void LadeStart()
        {
            Abrechnung2Grid.ReadOnly = true;
            ABRnr_txt.ReadOnly = true;
            P_NAME_txt.ReadOnly = true;
            P_NACHNA_txt.ReadOnly = true;
            ABT_NR_txt.ReadOnly = true;
            ABT_BEZ_txt.ReadOnly = true;
            LO_G_txt.ReadOnly = true;
            LO_G_N_txt.ReadOnly = true;
            LO_B_txt.ReadOnly = true;
            SONS_PRO_txt.ReadOnly = true;

            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "yyyy-MM";
            dateTimePicker1.ShowUpDown = true;
            dateTimePicker1.Enabled = true;
        }

        private void LadePersonalListe()
        {
            try
            {
                CMD.CommandText = $"select* from Personal where per_aktiv = True order by per_nr asc";
                CMD.Connection = CON;

                DR = CMD.ExecuteReader();

                while (DR.Read())
                {
                    PERSO_LIST.Items.Add(DR.GetInt32(0));
                }
                DR.Close();
            }
            catch (Exception a)
            {
                MessageBox.Show($"Tabellen-Zugriffsfehler (SequentiellesSuchen): {a}");
                Application.Exit();
            }
        }
        private void LadeAbrechnungstabelle()
        {
            try
            {
                OleDbDataAdapter DA1 = new OleDbDataAdapter("select * from Abrechnung2 order by abr2_nr asc", CON);

                DS.Clear();

                DA1.Fill(DS, "Abrechung2");

                Abrechnung2Grid.DataSource = DS;
                Abrechnung2Grid.DataMember = "Abrechung2";

                CON.Close();

                Abrechnung2Grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            }
            catch (Exception a)
            {
                MessageBox.Show("Zugriffsfehler (SequentiellesSuchen): " + a);
                Application.Exit();
            }
        }
        private void PERSO_LIST_SelectedIndexChanged(object sender, EventArgs e)
        {
            P_NAME_txt.Text = "";
            P_NACHNA_txt.Text = "";
            ABT_NR_txt.Text = "";
            ABT_BEZ_txt.Text = "";
            ABRnr_txt.Text = "";
            LO_G_txt.Text = "";
            LO_G_N_txt.Text = "";
            LO_B_txt.Text = "";

            if (!int.TryParse(PERSO_LIST.SelectedItem?.ToString(), out int vergleich))
            {
                MessageBox.Show("Ungültige Auswahl.");
                return;
            }

            CON.Open();

            CMD.Connection = CON;
            CMD.CommandText =
                "select p.per_vorname, p.per_name, " +
                "(select abt_nr from Abteilung where abt_nr = p.per_abt_nr) as abt_nr, " +
                "(select abt_name from Abteilung where abt_nr = p.per_abt_nr) as abt_name, " +
                "p.per_abr2_nr, " +
                "l.lo_nr, l.lo_bez, l.lo_betrag " +
                "from (Personal p " +
                "left join Abrechnung2 a ON p.per_abr2_nr = a.abr2_nr) " +
                "left join Lohngruppe l ON a.abr2_lo_nr = l.lo_nr " +
                "where p.per_nr = " + vergleich;

            if (DR != null && !DR.IsClosed) DR.Close();
            DR = CMD.ExecuteReader();

            if (DR.Read())
            {
                P_NAME_txt.Text = DR.GetString(0);
                P_NACHNA_txt.Text = DR.GetString(1);
                ABT_NR_txt.Text = DR.GetValue(2).ToString();
                ABT_BEZ_txt.Text = DR.GetString(3);
                ABRnr_txt.Text = DR.GetValue(4).ToString();

                if (!DR.IsDBNull(5))
                {
                    LO_G_txt.Text = DR.GetValue(5).ToString();
                    LO_G_N_txt.Text = DR.GetString(6);
                    LO_B_txt.Text = DR.GetValue(7).ToString();
                }
                else
                {
                    // Schein-Lohngruppe basierend auf Abteilung
                    int abtNr = Convert.ToInt32(DR.GetValue(2));

                    switch (abtNr)
                    {
                        case 1:
                            LO_G_txt.Text = "1";
                            LO_G_N_txt.Text = "Personal";
                            LO_B_txt.Text = "26,50";
                            break;
                        case 2:
                            LO_G_txt.Text = "2";
                            LO_G_N_txt.Text = "Werk";
                            LO_B_txt.Text = "21,50";
                            break;
                        case 3:
                            LO_G_txt.Text = "3";
                            LO_G_N_txt.Text = "IT";
                            LO_B_txt.Text = "35,00";
                            break;
                        default:
                            LO_G_txt.Text = "–";
                            LO_G_N_txt.Text = "Keine Lohngruppe zugeordnet";
                            LO_B_txt.Text = "00,00";
                            break;
                    }
                }
            }
            else
            {
                MessageBox.Show("Kein Datensatz gefunden.");
            }

            DR.Close();
            CON.Close();
        }

        private void SONDER_LIST_SelectedIndexChanged(object sender, EventArgs e)
        {
            string Sonder_art = SONDER_LIST.SelectedItem?.ToString();

            switch (Sonder_art)
            {
                case "Feiertagsarbeit":
                    SONS_PRO_txt.Text = "100%";
                    break;

                case "Nachtschicht":
                    SONS_PRO_txt.Text = "25%";
                    break;

                case "Sonntagsarbeit":
                    SONS_PRO_txt.Text = "15%";
                    break;

                case "Spätschicht":
                    SONS_PRO_txt.Text = "50%";
                    break;

                case "Bereitschaftsdienst":
                    SONS_PRO_txt.Text = "20%";
                    break;
            }
        }

        double zwischensumme = 0;
        double sonderstundenGesamt = 0;

        private void SRAST_txt_TextChanged_1(object sender, EventArgs e)
        {
            dateTimePicker1.Enabled = false;

            if (double.TryParse(SRAST_txt.Text, out double arbeitsstunden))
            {
                if (arbeitsstunden > 22 * 8)
                {
                    MessageBox.Show("Maximal 176 Stunden erlaubt. Zusätzliche Stunden bitte unter Sonderstunden eintragen.");
                    SRAST_txt.Text = "176";
                    arbeitsstunden = 176;
                }

                if (double.TryParse(LO_B_txt.Text, out double lohnbetrag))
                {
                    zwischensumme = arbeitsstunden * lohnbetrag;
                    BRUTTO_txt.Text = zwischensumme.ToString("0.00");
                }
            }
        }

        private void SON_ST_AZ_txt_TextChanged(object sender, EventArgs e)
        {
            if (double.TryParse(SON_ST_AZ_txt.Text, out double stunden))
            {
                if (stunden + sonderstundenGesamt > 22 * 4)
                {
                    MessageBox.Show("Maximal 88 Sonderstunden erlaubt. Bitte überprüfen.");
                    SON_ST_AZ_txt.Text = "";
                    return;
                }
            }
        }

        private void SON_INSERT_Click(object sender, EventArgs e)
        {
            dateTimePicker1.Enabled = false;

            //Prüfen und berechnen
            if (!double.TryParse(SON_ST_AZ_txt.Text, out double sonderstd) || sonderstd <= 0)
            {
                MessageBox.Show("Bitte eine gültige Sonderstundenanzahl eingeben.");
                return;
            }

            if (!double.TryParse(LO_B_txt.Text, out double lohnbetrag))
            {
                MessageBox.Show("Ungültiger Lohnbetrag.");
                return;
            }

            string prozentText = SONS_PRO_txt.Text.Replace("%", "");
            if (!double.TryParse(prozentText, out double prozent))
            {
                MessageBox.Show("Ungültiger Prozentsatz.");
                return;
            }

            double multiplikator = 1 + (prozent / 100);
            double sonderwert = sonderstd * lohnbetrag * multiplikator;
            sonderstundenGesamt += sonderstd;
            double bruttoGesamt = zwischensumme + sonderwert;

            //Wert anzeigen
            SÜSTV_txt.Text = sonderstundenGesamt.ToString("0.00");
            BRUTTO_txt.Text = bruttoGesamt.ToString("0.00");

            if (dateTimePicker1.Value.Month == 3)
            {
                double bonus = bruttoGesamt * 0.3;
                BONUS_Z_txt.Text = "30%";
                BONUS_txt.Text = bonus.ToString("0.00");
                bruttoGesamt += bonus;
            }
            else
            {
                BONUS_Z_txt.Text = "0%";
                BONUS_txt.Text = "0.00";
            }

            NETTO_txt.Text = bruttoGesamt.ToString("0.00");

            //Dateneintrag Sonderstunden
            try
            {
                if (int.TryParse(PERSO_LIST.SelectedItem?.ToString(), out int perNr) &&
                    SONDER_LIST.SelectedIndex >= 0)
                {
                    string monat = dateTimePicker1.Value.ToString("yyyy-MM");
                    int sondNr = SONDER_LIST.SelectedIndex + 1;

                    CON.Open();

                    //Sonderstunden
                    CMD.Connection = CON;
                    CMD.Parameters.Clear();
                    CMD.CommandText =
                        "insert into Sonderstunden (sonder_per_nr, sonder_monat, sonder_art, sonder_std) " +
                        "values (?, ?, ?, ?)";
                    CMD.Parameters.AddWithValue("?", perNr);
                    CMD.Parameters.AddWithValue("?", monat);
                    CMD.Parameters.AddWithValue("?", sondNr);
                    CMD.Parameters.AddWithValue("?", sonderstd);
                    CMD.ExecuteNonQuery();
                    MessageBox.Show("Sonderstunden erfolgreich eingetragen.");
                }
                else
                {
                    MessageBox.Show("Bitte Personal und Sonderstundenart auswählen.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler beim Eintragen der Sonderstunden: " + ex.Message);
            }
            finally
            {
                if (CON.State == ConnectionState.Open) CON.Close();
            }
        }

        private void SAVE_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(PERSO_LIST.SelectedItem?.ToString(), out int perNr))
            {
                MessageBox.Show("Bitte wählen Sie eine gültige Personalnummer aus.");
                return;
            }

            string monat = dateTimePicker1.Value.ToString("yyyy-MM");
            int abr2Nr = int.Parse(ABRnr_txt.Text);
            double stdRegulär = 0;
            double stdSonder = 0;
            int loNr = int.Parse(LO_G_txt.Text);
            //int sondNr = SONDER_LIST.SelectedIndex + 1; // Immer +1

            if (!double.TryParse(SRAST_txt.Text, out stdRegulär) || stdRegulär < 0 || stdRegulär > (22 * 8))
            {
                MessageBox.Show("Reguläre Stunden ungültig oder zu hoch. Maximal 176 Stunden erlaubt. Mehr bitte unter Sonderstunden erfassen.");
                return;
            }

            bool sonderVorhanden = SONDER_LIST.SelectedIndex >= 0 && !string.IsNullOrWhiteSpace(SÜSTV_txt.Text);

            if (sonderVorhanden)
            {
                if (!double.TryParse(SÜSTV_txt.Text, out stdSonder))
                {
                    MessageBox.Show("Sonderstunden konnten nicht gelesen werden.");
                    return;
                }

                if (stdSonder > 88)
                {
                    MessageBox.Show("Sonderstunden ungültig oder zu hoch. Maximal 88 Stunden erlaubt.");
                    return;
                }
            }
            else
            {
                stdSonder = 0;
            }

            try
            {
                CON.Open();

                //Abrechnungsmonat
                CMD.Connection = CON;
                CMD.Parameters.Clear();
                CMD.CommandText = "select count(*) from Abrechnungsmonat where abrm_monat = ?";
                CMD.Parameters.AddWithValue("?", monat);
                int monatExistiert = (int)CMD.ExecuteScalar();

                if (monatExistiert == 0)
                {
                    CMD.Parameters.Clear();
                    CMD.CommandText = "insert into Abrechnungsmonat (abrm_monat) values (?)";
                    CMD.Parameters.AddWithValue("?", monat);
                    CMD.ExecuteNonQuery();
                }

                CMD.Parameters.Clear();
                CMD.CommandText = "select count(*) from Abrechnung where abr_nr = ? and abr_monat = ?";
                CMD.Parameters.AddWithValue("?", perNr);
                CMD.Parameters.AddWithValue("?", monat);
                int count = (int)CMD.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("Für diesen Monat existiert bereits eine Abrechnung.");
                    return;
                }

                //Abrechnung2 (reguläre Stunden + Lohngruppe)
                CMD.Parameters.Clear();
                CMD.CommandText = "insert into Abrechnung2 (abr2_nr, abr2_monat, abr2_lo_nr, abr2_std) values (?, ?, ?, ?)";
                CMD.Parameters.AddWithValue("?", abr2Nr);
                CMD.Parameters.AddWithValue("?", monat);
                CMD.Parameters.AddWithValue("?", loNr);
                CMD.Parameters.AddWithValue("?", stdRegulär);
                CMD.ExecuteNonQuery();

                //Abrechnung (Sonderstunden)
                if (sonderVorhanden)
                {
                    CMD.Parameters.Clear();
                    CMD.CommandText = "insert into Abrechnung (abr_nr, abr_monat, abr_sond_nr, abr_sond_std) values (?, ?, ?, ?)";
                    CMD.Parameters.AddWithValue("?", perNr);
                    CMD.Parameters.AddWithValue("?", monat);
                    CMD.Parameters.AddWithValue("?", SONDER_LIST.SelectedIndex + 1);
                    CMD.Parameters.AddWithValue("?", stdSonder);
                    CMD.ExecuteNonQuery();
                }

                MessageBox.Show("Lohnabrechnung erfolgreich gespeichert.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler beim Speichern: " + ex.Message);
            }
            finally
            {
                if (CON.State == ConnectionState.Open) CON.Close();

                this.Hide();
                new Lohnabrechnung().ShowDialog();
                this.Close();

                //UPDATE_GRID();
            }
        }

        private void UPDATE_GRID()
        {
            try
            {
                CON.Open();

                OleDbDataAdapter DA1 = new OleDbDataAdapter("select * from Abrechnung2 order by abr2_nr asc", CON);

                CMD.Parameters.Clear();
                CMD.Connection = CON;

                DS.Clear();

                DA1.Fill(DS, "Abrechung2");

                Abrechnung2Grid.DataSource = DS;
                Abrechnung2Grid.DataMember = "Abrechung2";

                ABRnr_txt.Text = string.Empty;
                P_NAME_txt.Text = string.Empty;
                P_NAME_txt.Text = string.Empty;
                ABT_NR_txt.Text = string.Empty;
                ABT_BEZ_txt.Text = string.Empty;
                LO_G_txt.Text = string.Empty;
                LO_G_N_txt.Text = string.Empty;
                LO_B_txt.Text = string.Empty;
                SRAST_txt.Text = string.Empty;
                SÜSTV_txt.Text = string.Empty;
                BRUTTO_txt.Text = string.Empty;
                BONUS_txt.Text = string.Empty;
                BONUS_Z_txt.Text = string.Empty;
                NETTO_txt.Text = string.Empty;
                SONS_PRO_txt.Text = string.Empty;
                SON_ST_AZ_txt.Text = string.Empty;

                CON.Close();

                Abrechnung2Grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Aktualisieren: {ex.Message}");
                if (CON.State == ConnectionState.Open) CON.Close();
            }
        }

        private void EXIT_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void BACK_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
