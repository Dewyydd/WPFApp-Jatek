using Jatek.Models;
using Microsoft.EntityFrameworkCore;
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
using ZstdSharp.Unsafe;
using static System.Net.Mime.MediaTypeNames;

namespace Jatek
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public Context ctx = new Context(new DbContextOptionsBuilder().UseMySQL("server=localhost;port=3306;uid=root;pwd=;database=artistDb;").Options);
        public Artist GuessArtist = new Artist();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            GuessComboBox.Items.Clear();
            ctx.ArtistList.OrderBy(x => x.Name).ToList().ForEach(x => GuessComboBox.Items.Add(x.Name));
        }

        private void GuessSearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (GuessSearchBox.Text != null) 
            {
                GuessComboBox.Items.Clear();
                ctx.ArtistList.Where(x => x.Name.Contains(GuessSearchBox.Text)).OrderBy(x => x.Name).ToList().ForEach(x => GuessComboBox.Items.Add(x.Name));
            }
        }

        private void Kitoltes(Artist input)
        {
            GuessedArtistName.Text = input.Name;
            GuessedArtistCountry.Text = input.Country;
            GuessedArtistGender.Text = input.Gender;
            GuessedArtistGenre.Text = input.Genre;
            GuessedArtistDebut.Text = input.DebutYear.ToString();
            GuessedArtistRating.Text = input.Popularity.ToString();
            GuessedArtistCount.Text = input.MemberCount.ToString();

            var GreenTile = (Brush)FindResource("GreenTile");
            var YellowTile = (Brush)FindResource("YellowTile");
            var GrayTile = (Brush)FindResource("GrayTile");


            if (input.Country == GuessArtist.Country)
            {
                GuessedArtistCountryBorder.Background = GreenTile;
            }
            else
            {
                GuessedArtistCountryBorder.Background = GrayTile;
            }


            if (input.Gender == GuessArtist.Gender) 
            {
                GuessedArtistGenderBorder.Background = GreenTile;
            }
            else
            {
                GuessedArtistGenderBorder.Background = GrayTile;
            }

            if (input.Genre == GuessArtist.Genre)
            {
                GuessedArtistGenreBorder.Background = GreenTile;
            }
            else
            {
                GuessedArtistGenreBorder.Background = GrayTile;
            }





            int evKulonbseg = (input.DebutYear - GuessArtist.DebutYear);
            if (evKulonbseg < 0) { evKulonbseg *= -1; }

            if (input.DebutYear == GuessArtist.DebutYear)
            {
                GuessedArtistDebutBorder.Background = GreenTile;
            }
            else if (evKulonbseg > 3) 
            {
                GuessedArtistDebutBorder.Background = YellowTile;
            }
            else
            {
                GuessedArtistDebutBorder.Background = GrayTile;
            }




            int popularityKulonbseg = (input.Popularity - GuessArtist.Popularity);
            if (popularityKulonbseg < 0) { popularityKulonbseg *= -1; }

            if (input.Popularity == GuessArtist.Popularity)
            {
                GuessedArtistRatingBorder.Background = GreenTile;
            }
            else if (popularityKulonbseg > 10)
            {
                GuessedArtistRatingBorder.Background = YellowTile;
            }
            else
            {
                GuessedArtistRatingBorder.Background = GrayTile;
            }



            if (input.Name == GuessArtist.Name)
            {
                MessageBox.Show("YOU GUESSED RIGHT!");
            }






            int memberKulonbseg = (input.MemberCount - GuessArtist.MemberCount);
            if (memberKulonbseg < 0) { memberKulonbseg *= -1; }

            if (input.MemberCount == GuessArtist.MemberCount)
            {
                GuessedArtistCountBorder.Background = GreenTile;
            }
            else if (memberKulonbseg > 10)
            {
                GuessedArtistCountBorder.Background = YellowTile;
            }
            else
            {
                GuessedArtistCountBorder.Background = GrayTile;
            }



            if (input.Name == GuessArtist.Name)
            {
                MessageBox.Show("YOU GUESSED RIGHT!");
            }
        }

        private void GuessButton_Click(object sender, RoutedEventArgs e)
        {

            if (GuessSearchBox.Text != null && GuessComboBox.SelectedItem != null)
            {
                GuessGrid.Visibility = Visibility.Visible;
                Kitoltes(ctx.ArtistList.Where(x => x.Name == GuessComboBox.SelectedItem.ToString()).FirstOrDefault());
            }
            else 
            {
                MessageBox.Show("Gatya", "Hiba");
            }
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            StartButton.IsEnabled = false;
            GuessButton.IsEnabled = true;
            GuessSearchBox.IsEnabled = true;
            GuessComboBox.IsEnabled = true;

            Random random = new Random();
            int randId = random.Next(1, ctx.ArtistList.Max(x=> x.Id)+1);
            GuessArtist = ctx.ArtistList.Where(x => x.Id == randId).FirstOrDefault();

            MessageBox.Show(GuessArtist.Name);
        }
    }
}