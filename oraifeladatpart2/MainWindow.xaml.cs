using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PizzaOrderApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MeretComboBox.SelectedIndex = 0;
            TesztaListBox.SelectedIndex = 0;
            HazhozRadioButton.IsChecked = true;
        }


        private void RendelesButton_Click(object sender, RoutedEventArgs e)
        {
            if (TesztaListBox.SelectedItem == null)
            {
                MessageBox.Show("Kérlek, válaszd ki a tészta alapot!");
                return;
            }

            ListBoxItem tesztaItem = (ListBoxItem)TesztaListBox.SelectedItem;
            string teszta = tesztaItem.Content.ToString();

            ComboBoxItem meretItem = (ComboBoxItem)MeretComboBox.SelectedItem;
            if (meretItem == null)
            {
                MessageBox.Show("Kérlek, válaszd ki a méretet!");
                return;
            }
            string meret = meretItem.Content.ToString();

            StringBuilder feltetek = new StringBuilder();

            void AddTetelek(CheckBox checkBox)
            {
                if (checkBox.IsChecked == true)
                {
                    if (feltetek.Length > 0) feltetek.Append(", ");
                    feltetek.Append(checkBox.Content.ToString());
                }
            }

            AddTetelek(SajtCheckBox);
            AddTetelek(SonkaCheckBox);
            AddTetelek(GombaCheckBox);
            AddTetelek(OlivaCheckBox);
            AddTetelek(KukoricaCheckBox);
            AddTetelek(PaprikaCheckBox);
            AddTetelek(KolbászCheckBox);
            AddTetelek(TükörtojásCheckBox);

            string atvetel;
            if (HazhozRadioButton.IsChecked == true)
            {
                atvetel = "Házhozszállítás";
            }
            else
            {
                atvetel = "Személyes átvétel";
            }

            string eredmeny = "Rendelés összefoglaló:\n\n" +
                "Tészta: " + teszta + "\n" +
                "Méret: " + meret + "\n" +
                "Feltétek: " + (feltetek.Length == 0 ? "nincs" : feltetek.ToString()) + "\n" +
                "Átvétel módja: " + atvetel;

            EredmenyTextBlock.Text = eredmeny;
            

        }
    }
}