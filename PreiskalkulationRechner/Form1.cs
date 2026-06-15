using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace PreiskalkulationRechner
{
    public partial class Form1 : Form
    {
        private const decimal UmsatzsteuerProzent = 19m;

        private readonly TabControl tabControl = new TabControl();

        // Vorwärtskalkulation
        private TextBox txtVwListeneinkaufspreis;
        private TextBox txtVwLiefererrabatt;
        private TextBox txtVwLieferskonto;
        private TextBox txtVwBezugskosten;
        private TextBox txtVwHandlungskosten;
        private TextBox txtVwGewinn;
        private TextBox txtVwKundenskonto;
        private TextBox txtVwVertreterprovision;
        private TextBox txtVwKundenrabatt;

        private Label lblVwZieleinkaufspreis;
        private Label lblVwBareinkaufspreis;
        private Label lblVwBezugspreis;
        private Label lblVwSelbstkosten;
        private Label lblVwBarverkaufspreis;
        private Label lblVwZielverkaufspreis;
        private Label lblVwListenverkaufspreisNetto;
        private Label lblVwListenverkaufspreisBrutto;
        private Label lblVwRechenweg;

        // Rückwärtskalkulation
        private TextBox txtRwListenverkaufspreisNetto;
        private TextBox txtRwKundenrabatt;
        private TextBox txtRwKundenskonto;
        private TextBox txtRwVertreterprovision;
        private TextBox txtRwGewinn;
        private TextBox txtRwHandlungskosten;
        private TextBox txtRwBezugskosten;
        private TextBox txtRwLieferskonto;
        private TextBox txtRwLiefererrabatt;

        private Label lblRwListenverkaufspreisNetto;
        private Label lblRwListenverkaufspreisBrutto;
        private Label lblRwZielverkaufspreis;
        private Label lblRwBarverkaufspreis;
        private Label lblRwSelbstkosten;
        private Label lblRwBezugspreis;
        private Label lblRwBareinkaufspreis;
        private Label lblRwZieleinkaufspreis;
        private Label lblRwListeneinkaufspreis;
        private Label lblRwRechenweg;

        // Differenzkalkulation
        private TextBox txtDfListeneinkaufspreis;
        private TextBox txtDfLiefererrabatt;
        private TextBox txtDfLieferskonto;
        private TextBox txtDfBezugskosten;
        private TextBox txtDfHandlungskosten;
        private TextBox txtDfListenverkaufspreisNetto;
        private TextBox txtDfKundenrabatt;
        private TextBox txtDfKundenskonto;
        private TextBox txtDfVertreterprovision;

        private Label lblDfListenverkaufspreisNetto;
        private Label lblDfListenverkaufspreisBrutto;
        private Label lblDfZieleinkaufspreis;
        private Label lblDfBareinkaufspreis;
        private Label lblDfBezugspreis;
        private Label lblDfSelbstkosten;
        private Label lblDfZielverkaufspreis;
        private Label lblDfBarverkaufspreis;
        private Label lblDfDifferenz;
        private Label lblDfGewinnzuschlag;
        private Label lblDfBewertung;
        private Label lblDfHinweis;

        public Form1()
        {
            InitializeForm();
            BuildUi();
        }

        private void InitializeForm()
        {
            Text = "Preiskalkulation Rechner";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1280, 980);
            Size = new Size(1360, 1020);
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.White;
        }

        private void BuildUi()
        {
            tabControl.Dock = DockStyle.Fill;

            var tabVorwaerts = new TabPage("Vorwärtskalkulation");
            var tabRueckwaerts = new TabPage("Rückwärtskalkulation");
            var tabDifferenz = new TabPage("Differenzkalkulation");

            BuildVorwaertsTab(tabVorwaerts);
            BuildRueckwaertsTab(tabRueckwaerts);
            BuildDifferenzTab(tabDifferenz);

            tabControl.TabPages.Add(tabVorwaerts);
            tabControl.TabPages.Add(tabRueckwaerts);
            tabControl.TabPages.Add(tabDifferenz);

            Controls.Add(tabControl);
        }

        private void BuildVorwaertsTab(TabPage page)
        {
            var panel = CreateMainPanel();
            panel.Controls.Add(CreateTitle("Vorwärtskalkulation"));

            int top = 70;

            panel.Controls.Add(CreateLabel("Listeneinkaufspreis (€):", 30, top));
            txtVwListeneinkaufspreis = CreateTextBox(320, top);
            panel.Controls.Add(txtVwListeneinkaufspreis);
            top += 40;

            panel.Controls.Add(CreateLabel("Liefererrabatt (%):", 30, top));
            txtVwLiefererrabatt = CreateTextBox(320, top);
            panel.Controls.Add(txtVwLiefererrabatt);
            top += 40;

            panel.Controls.Add(CreateLabel("Lieferskonto (%):", 30, top));
            txtVwLieferskonto = CreateTextBox(320, top);
            panel.Controls.Add(txtVwLieferskonto);
            top += 40;

            panel.Controls.Add(CreateLabel("Bezugskosten (€):", 30, top));
            txtVwBezugskosten = CreateTextBox(320, top);
            panel.Controls.Add(txtVwBezugskosten);
            top += 40;

            panel.Controls.Add(CreateLabel("Handlungskosten (%):", 30, top));
            txtVwHandlungskosten = CreateTextBox(320, top);
            panel.Controls.Add(txtVwHandlungskosten);
            top += 40;

            panel.Controls.Add(CreateLabel("Gewinn (%):", 30, top));
            txtVwGewinn = CreateTextBox(320, top);
            panel.Controls.Add(txtVwGewinn);
            top += 40;

            panel.Controls.Add(CreateLabel("Kundenskonto (%):", 30, top));
            txtVwKundenskonto = CreateTextBox(320, top);
            panel.Controls.Add(txtVwKundenskonto);
            top += 40;

            panel.Controls.Add(CreateLabel("Vertreterprovision (%):", 30, top));
            txtVwVertreterprovision = CreateTextBox(320, top);
            panel.Controls.Add(txtVwVertreterprovision);
            top += 40;

            panel.Controls.Add(CreateLabel("Kundenrabatt (%):", 30, top));
            txtVwKundenrabatt = CreateTextBox(320, top);
            panel.Controls.Add(txtVwKundenrabatt);
            top += 55;

            var btnBerechnen = CreateButton("Vorwärts berechnen", 30, top);
            btnBerechnen.Click += (s, e) => BerechneVorwaerts();
            panel.Controls.Add(btnBerechnen);

            var btnReset = CreateButton("Zurücksetzen", 230, top);
            btnReset.Click += (s, e) => ResetVorwaerts();
            panel.Controls.Add(btnReset);
            top += 70;

            lblVwZieleinkaufspreis = CreateResultLabel("Zieleinkaufspreis: -", 30, top); top += 32;
            lblVwBareinkaufspreis = CreateResultLabel("Bareinkaufspreis: -", 30, top); top += 32;
            lblVwBezugspreis = CreateResultLabel("Bezugspreis / Einstandspreis: -", 30, top); top += 32;
            lblVwSelbstkosten = CreateResultLabel("Selbstkosten: -", 30, top); top += 32;
            lblVwBarverkaufspreis = CreateResultLabel("Barverkaufspreis (netto): -", 30, top); top += 32;
            lblVwZielverkaufspreis = CreateResultLabel("Zielverkaufspreis (netto): -", 30, top); top += 32;
            lblVwListenverkaufspreisNetto = CreateResultLabel("Listenverkaufspreis (netto): -", 30, top); top += 32;
            lblVwListenverkaufspreisBrutto = CreateResultLabel("Listenverkaufspreis (brutto, 19 % USt): -", 30, top); top += 45;

            lblVwRechenweg = CreateMultiLineLabel(
                "Schema:\r\n" +
                "Listeneinkaufspreis - Liefererrabatt (vom Hundert) = Zieleinkaufspreis\r\n" +
                "Zieleinkaufspreis - Lieferskonto (vom Hundert) = Bareinkaufspreis\r\n" +
                "Bareinkaufspreis + Bezugskosten = Bezugspreis / Einstandspreis\r\n" +
                "Bezugspreis + Handlungskosten (vom Hundert) = Selbstkosten\r\n" +
                "Selbstkosten + Gewinn (vom Hundert) = Barverkaufspreis netto\r\n" +
                "Barverkaufspreis netto + Kundenskonto + Vertreterprovision (im Hundert) = Zielverkaufspreis netto\r\n" +
                "Zielverkaufspreis netto + Kundenrabatt (im Hundert) = Listenverkaufspreis netto\r\n" +
                "Listenverkaufspreis netto + 19 % USt = Listenverkaufspreis brutto",
                30, top, 1160, 190);

            panel.Controls.Add(lblVwZieleinkaufspreis);
            panel.Controls.Add(lblVwBareinkaufspreis);
            panel.Controls.Add(lblVwBezugspreis);
            panel.Controls.Add(lblVwSelbstkosten);
            panel.Controls.Add(lblVwBarverkaufspreis);
            panel.Controls.Add(lblVwZielverkaufspreis);
            panel.Controls.Add(lblVwListenverkaufspreisNetto);
            panel.Controls.Add(lblVwListenverkaufspreisBrutto);
            panel.Controls.Add(lblVwRechenweg);
            page.Controls.Add(panel);
        }

        private void BerechneVorwaerts()
        {
            if (!TryParseMoney(txtVwListeneinkaufspreis.Text, out decimal listeneinkaufspreis) ||
                !TryParsePercent(txtVwLiefererrabatt.Text, out decimal liefererrabatt) ||
                !TryParsePercent(txtVwLieferskonto.Text, out decimal lieferskonto) ||
                !TryParseMoney(txtVwBezugskosten.Text, out decimal bezugskosten) ||
                !TryParsePercent(txtVwHandlungskosten.Text, out decimal handlungskosten) ||
                !TryParsePercent(txtVwGewinn.Text, out decimal gewinn) ||
                !TryParsePercent(txtVwKundenskonto.Text, out decimal kundenskonto) ||
                !TryParsePercent(txtVwVertreterprovision.Text, out decimal vertreterprovision) ||
                !TryParsePercent(txtVwKundenrabatt.Text, out decimal kundenrabatt))
            {
                ShowInputError("Bitte nur gültige Zahlen eingeben.");
                return;
            }

            if (!ValidateNonNegative(listeneinkaufspreis, liefererrabatt, lieferskonto, bezugskosten, handlungskosten, gewinn, kundenskonto, vertreterprovision, kundenrabatt))
            {
                ShowInputError("Negative Werte sind nicht erlaubt.");
                return;
            }

            if (!ValidateDiscountsBelowHundred(liefererrabatt, lieferskonto, kundenskonto, vertreterprovision, kundenrabatt))
            {
                ShowInputError("Rabatt-, Skonto- und Provisionswerte müssen kleiner als 100 % sein.");
                return;
            }

            decimal zieleinkaufspreis = AbzugVomHundert(listeneinkaufspreis, liefererrabatt);
            decimal bareinkaufspreis = AbzugVomHundert(zieleinkaufspreis, lieferskonto);
            decimal bezugspreis = bareinkaufspreis + bezugskosten;
            decimal selbstkosten = ZuschlagVomHundert(bezugspreis, handlungskosten);
            decimal barverkaufspreisNetto = ZuschlagVomHundert(selbstkosten, gewinn);

            decimal skontoUndProvision = kundenskonto + vertreterprovision;
            decimal zielverkaufspreisNetto = AufschlagImHundert(barverkaufspreisNetto, skontoUndProvision);
            decimal listenverkaufspreisNetto = AufschlagImHundert(zielverkaufspreisNetto, kundenrabatt);
            decimal listenverkaufspreisBrutto = NettoZuBrutto(listenverkaufspreisNetto);

            lblVwZieleinkaufspreis.Text = $"Zieleinkaufspreis: {FormatMoney(zieleinkaufspreis)}";
            lblVwBareinkaufspreis.Text = $"Bareinkaufspreis: {FormatMoney(bareinkaufspreis)}";
            lblVwBezugspreis.Text = $"Bezugspreis / Einstandspreis: {FormatMoney(bezugspreis)}";
            lblVwSelbstkosten.Text = $"Selbstkosten: {FormatMoney(selbstkosten)}";
            lblVwBarverkaufspreis.Text = $"Barverkaufspreis (netto): {FormatMoney(barverkaufspreisNetto)}";
            lblVwZielverkaufspreis.Text = $"Zielverkaufspreis (netto): {FormatMoney(zielverkaufspreisNetto)}";
            lblVwListenverkaufspreisNetto.Text = $"Listenverkaufspreis (netto): {FormatMoney(listenverkaufspreisNetto)}";
            lblVwListenverkaufspreisBrutto.Text = $"Listenverkaufspreis (brutto, 19 % USt): {FormatMoney(listenverkaufspreisBrutto)}";
        }

        private void ResetVorwaerts()
        {
            txtVwListeneinkaufspreis.Clear();
            txtVwLiefererrabatt.Clear();
            txtVwLieferskonto.Clear();
            txtVwBezugskosten.Clear();
            txtVwHandlungskosten.Clear();
            txtVwGewinn.Clear();
            txtVwKundenskonto.Clear();
            txtVwVertreterprovision.Clear();
            txtVwKundenrabatt.Clear();

            lblVwZieleinkaufspreis.Text = "Zieleinkaufspreis: -";
            lblVwBareinkaufspreis.Text = "Bareinkaufspreis: -";
            lblVwBezugspreis.Text = "Bezugspreis / Einstandspreis: -";
            lblVwSelbstkosten.Text = "Selbstkosten: -";
            lblVwBarverkaufspreis.Text = "Barverkaufspreis (netto): -";
            lblVwZielverkaufspreis.Text = "Zielverkaufspreis (netto): -";
            lblVwListenverkaufspreisNetto.Text = "Listenverkaufspreis (netto): -";
            lblVwListenverkaufspreisBrutto.Text = "Listenverkaufspreis (brutto, 19 % USt): -";
        }

        private void BuildRueckwaertsTab(TabPage page)
        {
            var panel = CreateMainPanel();
            panel.Controls.Add(CreateTitle("Rückwärtskalkulation"));

            int top = 70;

            panel.Controls.Add(CreateLabel("Listenverkaufspreis (netto) (€):", 30, top));
            txtRwListenverkaufspreisNetto = CreateTextBox(320, top);
            panel.Controls.Add(txtRwListenverkaufspreisNetto);
            top += 40;

            panel.Controls.Add(CreateLabel("Kundenrabatt (%):", 30, top));
            txtRwKundenrabatt = CreateTextBox(320, top);
            panel.Controls.Add(txtRwKundenrabatt);
            top += 40;

            panel.Controls.Add(CreateLabel("Kundenskonto (%):", 30, top));
            txtRwKundenskonto = CreateTextBox(320, top);
            panel.Controls.Add(txtRwKundenskonto);
            top += 40;

            panel.Controls.Add(CreateLabel("Vertreterprovision (%):", 30, top));
            txtRwVertreterprovision = CreateTextBox(320, top);
            panel.Controls.Add(txtRwVertreterprovision);
            top += 40;

            panel.Controls.Add(CreateLabel("Gewinn (%):", 30, top));
            txtRwGewinn = CreateTextBox(320, top);
            panel.Controls.Add(txtRwGewinn);
            top += 40;

            panel.Controls.Add(CreateLabel("Handlungskosten (%):", 30, top));
            txtRwHandlungskosten = CreateTextBox(320, top);
            panel.Controls.Add(txtRwHandlungskosten);
            top += 40;

            panel.Controls.Add(CreateLabel("Bezugskosten (€):", 30, top));
            txtRwBezugskosten = CreateTextBox(320, top);
            panel.Controls.Add(txtRwBezugskosten);
            top += 40;

            panel.Controls.Add(CreateLabel("Lieferskonto (%):", 30, top));
            txtRwLieferskonto = CreateTextBox(320, top);
            panel.Controls.Add(txtRwLieferskonto);
            top += 40;

            panel.Controls.Add(CreateLabel("Liefererrabatt (%):", 30, top));
            txtRwLiefererrabatt = CreateTextBox(320, top);
            panel.Controls.Add(txtRwLiefererrabatt);
            top += 55;

            var btnBerechnen = CreateButton("Rückwärts berechnen", 30, top);
            btnBerechnen.Click += (s, e) => BerechneRueckwaerts();
            panel.Controls.Add(btnBerechnen);

            var btnReset = CreateButton("Zurücksetzen", 230, top);
            btnReset.Click += (s, e) => ResetRueckwaerts();
            panel.Controls.Add(btnReset);
            top += 70;

            lblRwListenverkaufspreisNetto = CreateResultLabel("Listenverkaufspreis (netto): -", 30, top); top += 32;
            lblRwListenverkaufspreisBrutto = CreateResultLabel("Listenverkaufspreis (brutto, 19 % USt): -", 30, top); top += 32;
            lblRwZielverkaufspreis = CreateResultLabel("Zielverkaufspreis (netto): -", 30, top); top += 32;
            lblRwBarverkaufspreis = CreateResultLabel("Barverkaufspreis (netto): -", 30, top); top += 32;
            lblRwSelbstkosten = CreateResultLabel("Selbstkosten: -", 30, top); top += 32;
            lblRwBezugspreis = CreateResultLabel("Bezugspreis / Einstandspreis: -", 30, top); top += 32;
            lblRwBareinkaufspreis = CreateResultLabel("Bareinkaufspreis: -", 30, top); top += 32;
            lblRwZieleinkaufspreis = CreateResultLabel("Zieleinkaufspreis: -", 30, top); top += 32;
            lblRwListeneinkaufspreis = CreateResultLabel("Listeneinkaufspreis: -", 30, top); top += 45;

            lblRwRechenweg = CreateMultiLineLabel(
                "Schema:\r\n" +
                "Listenverkaufspreis netto - Kundenrabatt (vom Hundert) = Zielverkaufspreis netto\r\n" +
                "Zielverkaufspreis netto - Kundenskonto - Vertreterprovision (vom Hundert) = Barverkaufspreis netto\r\n" +
                "Barverkaufspreis netto - Gewinn (im Hundert) = Selbstkosten\r\n" +
                "Selbstkosten - Handlungskosten (im Hundert) = Bezugspreis / Einstandspreis\r\n" +
                "Bezugspreis - Bezugskosten = Bareinkaufspreis\r\n" +
                "Bareinkaufspreis + Lieferskonto (im Hundert) = Zieleinkaufspreis\r\n" +
                "Zieleinkaufspreis + Liefererrabatt (im Hundert) = Listeneinkaufspreis\r\n" +
                "Zusatz: Listenverkaufspreis netto + 19 % USt = Listenverkaufspreis brutto",
                30, top, 1160, 190);

            panel.Controls.Add(lblRwListenverkaufspreisNetto);
            panel.Controls.Add(lblRwListenverkaufspreisBrutto);
            panel.Controls.Add(lblRwZielverkaufspreis);
            panel.Controls.Add(lblRwBarverkaufspreis);
            panel.Controls.Add(lblRwSelbstkosten);
            panel.Controls.Add(lblRwBezugspreis);
            panel.Controls.Add(lblRwBareinkaufspreis);
            panel.Controls.Add(lblRwZieleinkaufspreis);
            panel.Controls.Add(lblRwListeneinkaufspreis);
            panel.Controls.Add(lblRwRechenweg);
            page.Controls.Add(panel);
        }

        private void BerechneRueckwaerts()
        {
            if (!TryParseMoney(txtRwListenverkaufspreisNetto.Text, out decimal listenverkaufspreisNetto) ||
                !TryParsePercent(txtRwKundenrabatt.Text, out decimal kundenrabatt) ||
                !TryParsePercent(txtRwKundenskonto.Text, out decimal kundenskonto) ||
                !TryParsePercent(txtRwVertreterprovision.Text, out decimal vertreterprovision) ||
                !TryParsePercent(txtRwGewinn.Text, out decimal gewinn) ||
                !TryParsePercent(txtRwHandlungskosten.Text, out decimal handlungskosten) ||
                !TryParseMoney(txtRwBezugskosten.Text, out decimal bezugskosten) ||
                !TryParsePercent(txtRwLieferskonto.Text, out decimal lieferskonto) ||
                !TryParsePercent(txtRwLiefererrabatt.Text, out decimal liefererrabatt))
            {
                ShowInputError("Bitte nur gültige Zahlen eingeben.");
                return;
            }

            if (!ValidateNonNegative(listenverkaufspreisNetto, kundenrabatt, kundenskonto, vertreterprovision, gewinn, handlungskosten, bezugskosten, lieferskonto, liefererrabatt))
            {
                ShowInputError("Negative Werte sind nicht erlaubt.");
                return;
            }

            if (!ValidateDiscountsBelowHundred(kundenrabatt, kundenskonto, vertreterprovision, lieferskonto, liefererrabatt))
            {
                ShowInputError("Rabatt-, Skonto- und Provisionswerte müssen kleiner als 100 % sein.");
                return;
            }

            decimal zielverkaufspreisNetto = AbzugVomHundert(listenverkaufspreisNetto, kundenrabatt);
            decimal barverkaufspreisNetto = AbzugVomHundert(zielverkaufspreisNetto, kundenskonto + vertreterprovision);
            decimal selbstkosten = RueckrechnungImHundert(barverkaufspreisNetto, gewinn);
            decimal bezugspreis = RueckrechnungImHundert(selbstkosten, handlungskosten);
            decimal bareinkaufspreis = bezugspreis - bezugskosten;

            if (bareinkaufspreis < 0m)
            {
                ShowInputError("Die Bezugskosten sind zu hoch. Der Bareinkaufspreis wäre negativ.");
                return;
            }

            decimal zieleinkaufspreis = AufschlagImHundert(bareinkaufspreis, lieferskonto);
            decimal listeneinkaufspreis = AufschlagImHundert(zieleinkaufspreis, liefererrabatt);
            decimal listenverkaufspreisBrutto = NettoZuBrutto(listenverkaufspreisNetto);

            lblRwListenverkaufspreisNetto.Text = $"Listenverkaufspreis (netto): {FormatMoney(listenverkaufspreisNetto)}";
            lblRwListenverkaufspreisBrutto.Text = $"Listenverkaufspreis (brutto, 19 % USt): {FormatMoney(listenverkaufspreisBrutto)}";
            lblRwZielverkaufspreis.Text = $"Zielverkaufspreis (netto): {FormatMoney(zielverkaufspreisNetto)}";
            lblRwBarverkaufspreis.Text = $"Barverkaufspreis (netto): {FormatMoney(barverkaufspreisNetto)}";
            lblRwSelbstkosten.Text = $"Selbstkosten: {FormatMoney(selbstkosten)}";
            lblRwBezugspreis.Text = $"Bezugspreis / Einstandspreis: {FormatMoney(bezugspreis)}";
            lblRwBareinkaufspreis.Text = $"Bareinkaufspreis: {FormatMoney(bareinkaufspreis)}";
            lblRwZieleinkaufspreis.Text = $"Zieleinkaufspreis: {FormatMoney(zieleinkaufspreis)}";
            lblRwListeneinkaufspreis.Text = $"Listeneinkaufspreis: {FormatMoney(listeneinkaufspreis)}";
        }

        private void ResetRueckwaerts()
        {
            txtRwListenverkaufspreisNetto.Clear();
            txtRwKundenrabatt.Clear();
            txtRwKundenskonto.Clear();
            txtRwVertreterprovision.Clear();
            txtRwGewinn.Clear();
            txtRwHandlungskosten.Clear();
            txtRwBezugskosten.Clear();
            txtRwLieferskonto.Clear();
            txtRwLiefererrabatt.Clear();

            lblRwListenverkaufspreisNetto.Text = "Listenverkaufspreis (netto): -";
            lblRwListenverkaufspreisBrutto.Text = "Listenverkaufspreis (brutto, 19 % USt): -";
            lblRwZielverkaufspreis.Text = "Zielverkaufspreis (netto): -";
            lblRwBarverkaufspreis.Text = "Barverkaufspreis (netto): -";
            lblRwSelbstkosten.Text = "Selbstkosten: -";
            lblRwBezugspreis.Text = "Bezugspreis / Einstandspreis: -";
            lblRwBareinkaufspreis.Text = "Bareinkaufspreis: -";
            lblRwZieleinkaufspreis.Text = "Zieleinkaufspreis: -";
            lblRwListeneinkaufspreis.Text = "Listeneinkaufspreis: -";
        }

        private void BuildDifferenzTab(TabPage page)
        {
            var panel = CreateMainPanel();
            panel.Controls.Add(CreateTitle("Differenzkalkulation"));

            int top = 70;

            panel.Controls.Add(CreateLabel("Listeneinkaufspreis (€):", 30, top));
            txtDfListeneinkaufspreis = CreateTextBox(320, top);
            panel.Controls.Add(txtDfListeneinkaufspreis);
            top += 40;

            panel.Controls.Add(CreateLabel("Liefererrabatt (%):", 30, top));
            txtDfLiefererrabatt = CreateTextBox(320, top);
            panel.Controls.Add(txtDfLiefererrabatt);
            top += 40;

            panel.Controls.Add(CreateLabel("Lieferskonto (%):", 30, top));
            txtDfLieferskonto = CreateTextBox(320, top);
            panel.Controls.Add(txtDfLieferskonto);
            top += 40;

            panel.Controls.Add(CreateLabel("Bezugskosten (€):", 30, top));
            txtDfBezugskosten = CreateTextBox(320, top);
            panel.Controls.Add(txtDfBezugskosten);
            top += 40;

            panel.Controls.Add(CreateLabel("Handlungskosten (%):", 30, top));
            txtDfHandlungskosten = CreateTextBox(320, top);
            panel.Controls.Add(txtDfHandlungskosten);
            top += 40;

            panel.Controls.Add(CreateLabel("Listenverkaufspreis (netto) (€):", 30, top));
            txtDfListenverkaufspreisNetto = CreateTextBox(320, top);
            panel.Controls.Add(txtDfListenverkaufspreisNetto);
            top += 40;

            panel.Controls.Add(CreateLabel("Kundenrabatt (%):", 30, top));
            txtDfKundenrabatt = CreateTextBox(320, top);
            panel.Controls.Add(txtDfKundenrabatt);
            top += 40;

            panel.Controls.Add(CreateLabel("Kundenskonto (%):", 30, top));
            txtDfKundenskonto = CreateTextBox(320, top);
            panel.Controls.Add(txtDfKundenskonto);
            top += 40;

            panel.Controls.Add(CreateLabel("Vertreterprovision (%):", 30, top));
            txtDfVertreterprovision = CreateTextBox(320, top);
            panel.Controls.Add(txtDfVertreterprovision);
            top += 55;

            var btnBerechnen = CreateButton("Differenz berechnen", 30, top);
            btnBerechnen.Click += (s, e) => BerechneDifferenz();
            panel.Controls.Add(btnBerechnen);

            var btnReset = CreateButton("Zurücksetzen", 230, top);
            btnReset.Click += (s, e) => ResetDifferenz();
            panel.Controls.Add(btnReset);
            top += 70;

            lblDfListenverkaufspreisNetto = CreateResultLabel("Listenverkaufspreis (netto): -", 30, top); top += 32;
            lblDfListenverkaufspreisBrutto = CreateResultLabel("Listenverkaufspreis (brutto, 19 % USt): -", 30, top); top += 32;
            lblDfZieleinkaufspreis = CreateResultLabel("Zieleinkaufspreis: -", 30, top); top += 32;
            lblDfBareinkaufspreis = CreateResultLabel("Bareinkaufspreis: -", 30, top); top += 32;
            lblDfBezugspreis = CreateResultLabel("Bezugspreis / Einstandspreis: -", 30, top); top += 32;
            lblDfSelbstkosten = CreateResultLabel("Selbstkosten: -", 30, top); top += 32;
            lblDfZielverkaufspreis = CreateResultLabel("Zielverkaufspreis (netto): -", 30, top); top += 32;
            lblDfBarverkaufspreis = CreateResultLabel("Barverkaufspreis (netto): -", 30, top); top += 32;
            lblDfDifferenz = CreateResultLabel("Differenz: -", 30, top); top += 32;
            lblDfGewinnzuschlag = CreateResultLabel("Gewinnzuschlagsatz: -", 30, top); top += 32;
            lblDfBewertung = CreateResultLabel("Bewertung: -", 30, top); top += 45;

            lblDfHinweis = CreateMultiLineLabel(
                "Schema:\r\n" +
                "Links wird bis zu den Selbstkosten vorwärts gerechnet.\r\n" +
                "Rechts wird vom Listenverkaufspreis netto bis zum Barverkaufspreis netto rückwärts gerechnet.\r\n" +
                "Dabei werden Kundenskonto und Vertreterprovision gemeinsam als Abzug behandelt.\r\n" +
                "Differenz = Barverkaufspreis netto - Selbstkosten.\r\n" +
                "Gewinnzuschlagsatz = Differenz / Selbstkosten × 100.\r\n" +
                "Zusatz: Listenverkaufspreis netto + 19 % USt = Listenverkaufspreis brutto.",
                30, top, 1160, 150);

            panel.Controls.Add(lblDfListenverkaufspreisNetto);
            panel.Controls.Add(lblDfListenverkaufspreisBrutto);
            panel.Controls.Add(lblDfZieleinkaufspreis);
            panel.Controls.Add(lblDfBareinkaufspreis);
            panel.Controls.Add(lblDfBezugspreis);
            panel.Controls.Add(lblDfSelbstkosten);
            panel.Controls.Add(lblDfZielverkaufspreis);
            panel.Controls.Add(lblDfBarverkaufspreis);
            panel.Controls.Add(lblDfDifferenz);
            panel.Controls.Add(lblDfGewinnzuschlag);
            panel.Controls.Add(lblDfBewertung);
            panel.Controls.Add(lblDfHinweis);
            page.Controls.Add(panel);
        }

        private void BerechneDifferenz()
        {
            if (!TryParseMoney(txtDfListeneinkaufspreis.Text, out decimal listeneinkaufspreis) ||
                !TryParsePercent(txtDfLiefererrabatt.Text, out decimal liefererrabatt) ||
                !TryParsePercent(txtDfLieferskonto.Text, out decimal lieferskonto) ||
                !TryParseMoney(txtDfBezugskosten.Text, out decimal bezugskosten) ||
                !TryParsePercent(txtDfHandlungskosten.Text, out decimal handlungskosten) ||
                !TryParseMoney(txtDfListenverkaufspreisNetto.Text, out decimal listenverkaufspreisNetto) ||
                !TryParsePercent(txtDfKundenrabatt.Text, out decimal kundenrabatt) ||
                !TryParsePercent(txtDfKundenskonto.Text, out decimal kundenskonto) ||
                !TryParsePercent(txtDfVertreterprovision.Text, out decimal vertreterprovision))
            {
                ShowInputError("Bitte nur gültige Zahlen eingeben.");
                return;
            }

            if (!ValidateNonNegative(listeneinkaufspreis, liefererrabatt, lieferskonto, bezugskosten, handlungskosten, listenverkaufspreisNetto, kundenrabatt, kundenskonto, vertreterprovision))
            {
                ShowInputError("Negative Werte sind nicht erlaubt.");
                return;
            }

            if (!ValidateDiscountsBelowHundred(liefererrabatt, lieferskonto, kundenrabatt, kundenskonto, vertreterprovision))
            {
                ShowInputError("Rabatt-, Skonto- und Provisionswerte müssen kleiner als 100 % sein.");
                return;
            }

            decimal zieleinkaufspreis = AbzugVomHundert(listeneinkaufspreis, liefererrabatt);
            decimal bareinkaufspreis = AbzugVomHundert(zieleinkaufspreis, lieferskonto);
            decimal bezugspreis = bareinkaufspreis + bezugskosten;
            decimal selbstkosten = ZuschlagVomHundert(bezugspreis, handlungskosten);

            decimal zielverkaufspreisNetto = AbzugVomHundert(listenverkaufspreisNetto, kundenrabatt);
            decimal barverkaufspreisNetto = AbzugVomHundert(zielverkaufspreisNetto, kundenskonto + vertreterprovision);

            decimal differenz = barverkaufspreisNetto - selbstkosten;
            decimal listenverkaufspreisBrutto = NettoZuBrutto(listenverkaufspreisNetto);
            decimal gewinnzuschlagsatz = selbstkosten == 0m ? 0m : differenz / selbstkosten * 100m;

            string bewertung = differenz > 0m ? "Gewinn" : differenz < 0m ? "Verlust" : "Kostendeckung";

            lblDfListenverkaufspreisNetto.Text = $"Listenverkaufspreis (netto): {FormatMoney(listenverkaufspreisNetto)}";
            lblDfListenverkaufspreisBrutto.Text = $"Listenverkaufspreis (brutto, 19 % USt): {FormatMoney(listenverkaufspreisBrutto)}";
            lblDfZieleinkaufspreis.Text = $"Zieleinkaufspreis: {FormatMoney(zieleinkaufspreis)}";
            lblDfBareinkaufspreis.Text = $"Bareinkaufspreis: {FormatMoney(bareinkaufspreis)}";
            lblDfBezugspreis.Text = $"Bezugspreis / Einstandspreis: {FormatMoney(bezugspreis)}";
            lblDfSelbstkosten.Text = $"Selbstkosten: {FormatMoney(selbstkosten)}";
            lblDfZielverkaufspreis.Text = $"Zielverkaufspreis (netto): {FormatMoney(zielverkaufspreisNetto)}";
            lblDfBarverkaufspreis.Text = $"Barverkaufspreis (netto): {FormatMoney(barverkaufspreisNetto)}";
            lblDfDifferenz.Text = $"Differenz: {FormatMoney(differenz)}";
            lblDfGewinnzuschlag.Text = $"Gewinnzuschlagsatz: {FormatPercent(gewinnzuschlagsatz)}";
            lblDfBewertung.Text = $"Bewertung: {bewertung}";
        }

        private void ResetDifferenz()
        {
            txtDfListeneinkaufspreis.Clear();
            txtDfLiefererrabatt.Clear();
            txtDfLieferskonto.Clear();
            txtDfBezugskosten.Clear();
            txtDfHandlungskosten.Clear();
            txtDfListenverkaufspreisNetto.Clear();
            txtDfKundenrabatt.Clear();
            txtDfKundenskonto.Clear();
            txtDfVertreterprovision.Clear();

            lblDfListenverkaufspreisNetto.Text = "Listenverkaufspreis (netto): -";
            lblDfListenverkaufspreisBrutto.Text = "Listenverkaufspreis (brutto, 19 % USt): -";
            lblDfZieleinkaufspreis.Text = "Zieleinkaufspreis: -";
            lblDfBareinkaufspreis.Text = "Bareinkaufspreis: -";
            lblDfBezugspreis.Text = "Bezugspreis / Einstandspreis: -";
            lblDfSelbstkosten.Text = "Selbstkosten: -";
            lblDfZielverkaufspreis.Text = "Zielverkaufspreis (netto): -";
            lblDfBarverkaufspreis.Text = "Barverkaufspreis (netto): -";
            lblDfDifferenz.Text = "Differenz: -";
            lblDfGewinnzuschlag.Text = "Gewinnzuschlagsatz: -";
            lblDfBewertung.Text = "Bewertung: -";
        }

        private Panel CreateMainPanel()
        {
            return new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                AutoScroll = true
            };
        }

        private Label CreateTitle(string text)
        {
            return new Label
            {
                Text = text,
                Left = 30,
                Top = 20,
                Width = 700,
                Height = 35,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 25, 25)
            };
        }

        private Label CreateLabel(string text, int left, int top)
        {
            return new Label
            {
                Text = text,
                Left = left,
                Top = top + 4,
                Width = 270,
                Height = 26
            };
        }

        private TextBox CreateTextBox(int left, int top)
        {
            return new TextBox
            {
                Left = left,
                Top = top,
                Width = 180
            };
        }

        private Button CreateButton(string text, int left, int top)
        {
            return new Button
            {
                Text = text,
                Left = left,
                Top = top,
                Width = 180,
                Height = 38
            };
        }

        private Label CreateResultLabel(string text, int left, int top)
        {
            return new Label
            {
                Text = text,
                Left = left,
                Top = top,
                Width = 1080,
                Height = 28,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };
        }

        private Label CreateMultiLineLabel(string text, int left, int top, int width, int height)
        {
            return new Label
            {
                Text = text,
                Left = left,
                Top = top,
                Width = width,
                Height = height,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(8),
                BackColor = Color.FromArgb(248, 248, 248)
            };
        }

        private bool TryParseMoney(string input, out decimal value)
        {
            input = input.Replace("€", "").Trim();
            return decimal.TryParse(input, NumberStyles.Any, CultureInfo.GetCultureInfo("de-DE"), out value)
                   || decimal.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out value);
        }

        private bool TryParsePercent(string input, out decimal value)
        {
            input = input.Replace("%", "").Trim();
            return decimal.TryParse(input, NumberStyles.Any, CultureInfo.GetCultureInfo("de-DE"), out value)
                   || decimal.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out value);
        }

        private bool ValidateNonNegative(params decimal[] values)
        {
            foreach (decimal value in values)
            {
                if (value < 0m)
                {
                    return false;
                }
            }
            return true;
        }

        private bool ValidateDiscountsBelowHundred(params decimal[] values)
        {
            foreach (decimal value in values)
            {
                if (value >= 100m)
                {
                    return false;
                }
            }
            return true;
        }

        private decimal AbzugVomHundert(decimal grundwert, decimal prozent)
        {
            return grundwert - (grundwert * prozent / 100m);
        }

        private decimal ZuschlagVomHundert(decimal grundwert, decimal prozent)
        {
            return grundwert + (grundwert * prozent / 100m);
        }

        private decimal AufschlagImHundert(decimal restwert, decimal prozent)
        {
            return restwert / (1m - prozent / 100m);
        }

        private decimal RueckrechnungImHundert(decimal endwert, decimal zuschlagsProzent)
        {
            return endwert / (1m + zuschlagsProzent / 100m);
        }

        private decimal NettoZuBrutto(decimal netto)
        {
            return netto * (1m + UmsatzsteuerProzent / 100m);
        }

        private string FormatMoney(decimal value)
        {
            return value.ToString("N2", CultureInfo.GetCultureInfo("de-DE")) + " €";
        }

        private string FormatPercent(decimal value)
        {
            return value.ToString("N2", CultureInfo.GetCultureInfo("de-DE")) + " %";
        }

        private void ShowInputError(string message)
        {
            MessageBox.Show(message, "Ungültige Eingabe", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
