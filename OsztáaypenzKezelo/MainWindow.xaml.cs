using System.Windows;

namespace OsztáaypenzKezelo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        double ossz = 0;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void addBtn_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(penz.Text, out double befizetes) && befizetes > 0)
            {
                list.Items.Add($"{nev.Text} - {befizetes:F0} Ft");

                ossz += befizetes;
                osszeg.Text = $"Összesen Befizetett összeg - {ossz} Ft";

            }
            else
            {
                MessageBox.Show("Hibás érték!", "Hiba!",
                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void deleteBtn_Click(object sender, RoutedEventArgs e)
        {
            nev.Text = "";
            penz.Text = "";
        }

        private void listDeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            list.Items.Clear();
            ossz = 0;
            osszeg.Text = $"Összesen Befizetett összeg - {ossz} Ft";
        }

        private void selectDeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            for (int i = list.SelectedItems.Count - 1; i >= 0; i--)
            {
                var sor = list.SelectedItems[i]?.ToString();
                if (sor != null)
                {
                    var parts = sor.Split(' ');
                    if (double.TryParse(parts[^2], out double ertek))
                    {
                        ossz -= ertek;
                        osszeg.Text = $"Összesen Befizetett összeg - {ossz} Ft";

                    }
                    list.Items.Remove(sor);
                }
            }

            if (list.SelectedItems.Count == 0)
            {
                MessageBox.Show("Nincs kiválasztva elem!", "Hiba!",
                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}