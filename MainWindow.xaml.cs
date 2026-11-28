using Jatek.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Metrics;
using System.Reflection;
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
        public Artist CorrectlyGuessed = new Artist() 
        {
            Id = null,
            Name = null,
            DebutYear = null,
            MemberCount = null,
            Genre = null,
            Country = null,
            Gender = null,
            Popularity = null
        };

        public List<string> GuessedArtistsList = new List<string>();

        private int roundCount = 1;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void RoundCounterUpdate() 
        {
            RoundCounter.Content = $"{roundCount} of 10";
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
                CorrectlyGuessed.Country = input.Country;
                CorrectlyGuessedArtistCountry.Text = CorrectlyGuessed.Country;
                CorrectlyGuessedCountryBorder.Background = GreenTile;
            }
            else
            {
                GuessedArtistCountryBorder.Background = GrayTile;
            }


            if (input.Gender == GuessArtist.Gender) 
            {
                GuessedArtistGenderBorder.Background = GreenTile;
                CorrectlyGuessed.Gender = input.Gender;
                CorrectlyGuessedArtistGender.Text = CorrectlyGuessed.Gender;
                CorrectlyGuessedGenderBorder.Background = GreenTile;
            }
            else
            {
                GuessedArtistGenderBorder.Background = GrayTile;
            }

            if (input.Genre == GuessArtist.Genre)
            {
                GuessedArtistGenreBorder.Background = GreenTile;
                CorrectlyGuessed.Genre = input.Genre;
                CorrectlyGuessedArtistGenre.Text = CorrectlyGuessed.Genre;
                CorrectlyGuessedGenreBorder.Background = GreenTile;
            }
            else
            {
                GuessedArtistGenreBorder.Background = GrayTile;
            }





            int? evKulonbseg = (input.DebutYear - GuessArtist.DebutYear);
            if (evKulonbseg < 0) { evKulonbseg *= -1; }

            if (input.DebutYear == GuessArtist.DebutYear)
            {
                GuessedArtistDebutBorder.Background = GreenTile;

                CorrectlyGuessed.DebutYear = input.DebutYear;
                CorrectlyGuessedArtistDebut.Text = input.DebutYear.ToString();
                CorrectlyGuessedArtistDebutBorder.Background = GreenTile;
            }
            else if (evKulonbseg <= 3) 
            {
                GuessedArtistDebutBorder.Background = YellowTile;

                if (CorrectlyGuessed.DebutYear != input.DebutYear)
                {
                    if (CorrectlyGuessed.DebutYear != null)
                    {
                        int? CorrectlyGuessedevKulonbseg = (CorrectlyGuessed.DebutYear - GuessArtist.DebutYear);
                        if (CorrectlyGuessedevKulonbseg < 0) { CorrectlyGuessedevKulonbseg *= -1; }

                        if (CorrectlyGuessedevKulonbseg > evKulonbseg)
                        {
                            CorrectlyGuessed.DebutYear = input.DebutYear;
                            CorrectlyGuessedArtistDebut.Text = input.DebutYear.ToString();
                            CorrectlyGuessedArtistDebutBorder.Background = YellowTile;
                        }
                    }
                    else 
                    {
                        CorrectlyGuessed.DebutYear = input.DebutYear;
                        CorrectlyGuessedArtistDebut.Text = input.DebutYear.ToString();
                        CorrectlyGuessedArtistDebutBorder.Background = YellowTile;
                    }
                }
            }
            else
            {
                GuessedArtistDebutBorder.Background = GrayTile;
            }




            int? popularityKulonbseg = (input.Popularity - GuessArtist.Popularity);
            if (popularityKulonbseg < 0) { popularityKulonbseg *= -1; }

            if (input.Popularity == GuessArtist.Popularity)
            {
                GuessedArtistRatingBorder.Background = GreenTile;

                CorrectlyGuessed.Popularity = input.Popularity;
                CorrectlyGuessedArtistRating.Text = input.Popularity.ToString();
                CorrectlyGuessedArtistRatingBorder.Background = GreenTile;
            }
            else if (popularityKulonbseg <= 10)
            {
                GuessedArtistRatingBorder.Background = YellowTile;

                if (CorrectlyGuessed.Popularity != input.Popularity)
                {
                    if (CorrectlyGuessed.Popularity != null)
                    {
                        int? CorrectlyGuessedpopularityKulonbseg = (CorrectlyGuessed.Popularity - GuessArtist.Popularity);
                        if (CorrectlyGuessedpopularityKulonbseg < 0) { CorrectlyGuessedpopularityKulonbseg *= -1; }

                        if (CorrectlyGuessedpopularityKulonbseg > popularityKulonbseg)
                        {
                            CorrectlyGuessed.Popularity = input.Popularity;
                            CorrectlyGuessedArtistRating.Text = input.Popularity.ToString();
                            CorrectlyGuessedArtistRatingBorder.Background = YellowTile;
                        }
                    }
                    else
                    {
                        CorrectlyGuessed.Popularity = input.Popularity;
                        CorrectlyGuessedArtistRating.Text = input.Popularity.ToString();
                        CorrectlyGuessedArtistRatingBorder.Background = YellowTile;
                    }
                }
            }
            else
            {
                GuessedArtistRatingBorder.Background = GrayTile;
            }



            int? memberKulonbseg = (input.MemberCount - GuessArtist.MemberCount);
            if (memberKulonbseg < 0) { memberKulonbseg *= -1; }

            if (input.MemberCount == GuessArtist.MemberCount)
            {
                GuessedArtistCountBorder.Background = GreenTile;

                CorrectlyGuessed.MemberCount = input.MemberCount;
                CorrectlyGuessedArtistCount.Text = input.MemberCount.ToString();
                CorrectlyGuessedArtistCountBorder.Background = GreenTile;
            }
            else if (memberKulonbseg <= 1)
            {
                GuessedArtistCountBorder.Background = YellowTile;


                if (CorrectlyGuessed.MemberCount != input.MemberCount) 
                {
                    if (CorrectlyGuessed.MemberCount != null)
                    {
                        int? CorrectlyGuessedmemberKulonbseg = (CorrectlyGuessed.MemberCount - GuessArtist.MemberCount);
                        if (CorrectlyGuessedmemberKulonbseg < 0) { CorrectlyGuessedmemberKulonbseg *= -1; }

                        if (CorrectlyGuessedmemberKulonbseg > memberKulonbseg) 
                        {
                            CorrectlyGuessed.MemberCount = input.MemberCount;
                            CorrectlyGuessedArtistCount.Text = input.MemberCount.ToString();
                            CorrectlyGuessedArtistCountBorder.Background = YellowTile;
                        }
                    }
                    else
                    {
                        CorrectlyGuessed.MemberCount = input.MemberCount;
                        CorrectlyGuessedArtistCount.Text = input.MemberCount.ToString();
                        CorrectlyGuessedArtistCountBorder.Background = YellowTile;
                    }
                }
            }
            else
            {
                GuessedArtistCountBorder.Background = GrayTile;
            }



            if (input.Name == GuessArtist.Name)
            {
                MessageBox.Show("You guessed the artist!");
                StartButton.IsEnabled = false;
                GuessButton.IsEnabled = false;
                GuessSearchBox.IsEnabled = false;
                GuessComboBox.IsEnabled = false;
                return;
            }

            GuessSearchBox.Text = "";
            GuessComboBox.SelectedIndex = -1;
            GuessedArtistsList.Add(input.Name);
        }

        private void GuessButton_Click(object sender, RoutedEventArgs e)
        {

            if (GuessSearchBox.Text != null && GuessComboBox.SelectedItem != null)
            {
                if (GuessedArtistsList.Contains(GuessComboBox.SelectedItem.ToString()))
                {
                    MessageBox.Show("You have already tried this artist.", "Error");
                } 
                else 
                {
                    if (GuessGrid.Visibility != Visibility.Visible) { GuessGrid.Visibility = Visibility.Visible; }
                    Kitoltes(ctx.ArtistList.Where(x => x.Name == GuessComboBox.SelectedItem.ToString()).FirstOrDefault());

                    if (!GuessButton.IsEnabled)
                    {
                        return;
                    }

                    if (roundCount >= 10)
                    {
                        MessageBox.Show($"Out of guesses. Correct Answer: {GuessArtist.Name}");
                        StartButton.IsEnabled = false;
                        GuessButton.IsEnabled = false;
                        GuessSearchBox.IsEnabled = false;
                        GuessComboBox.IsEnabled = false;
                        return;
                    }

                    roundCount++;
                    RoundCounterUpdate();
                }
            }
            else 
            {
                MessageBox.Show("You must pick an arist.", "Error");
            }
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            StartButton.IsEnabled = false;
            GuessButton.IsEnabled = true;
            GuessSearchBox.IsEnabled = true;
            GuessComboBox.IsEnabled = true;

            Random random = new Random();
            var count = ctx.ArtistList.Count();
            GuessArtist = ctx.ArtistList.OrderBy(x => x.Id).Skip(random.Next(count)).First();

            RoundCounter.Visibility = Visibility.Visible;
            RoundCounterUpdate();

            MessageBox.Show(GuessArtist.Name);
        }
    }
}