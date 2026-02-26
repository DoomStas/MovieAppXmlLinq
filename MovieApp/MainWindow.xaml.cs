using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;

namespace MovieApp
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<Movie> Movies { get; set; }

        public ICollectionView MoviesView { get; set; }
        public Movie SelectedMovie { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            LoadData();

            MoviesView = CollectionViewSource.GetDefaultView(Movies);

            DataContext = this;
        }

        private void LoadData()
        {
            Movies = new ObservableCollection<Movie>
            {
                new Movie { Title = "Inception", Genre = "Sci-Fi", Rating = 8.8, Year = 2010, Duration = 148 },
                new Movie { Title = "The Dark Knight", Genre = "Action", Rating = 9.0, Year = 2008, Duration = 152 },
                new Movie { Title = "Interstellar", Genre = "Sci-Fi", Rating = 8.6, Year = 2014, Duration = 169 },
                new Movie { Title = "Parasite", Genre = "Drama", Rating = 8.5, Year = 2019, Duration = 132 },
                new Movie { Title = "Avengers: Endgame", Genre = "Action", Rating = 8.4, Year = 2019, Duration = 181 },
                new Movie { Title = "Joker", Genre = "Drama", Rating = 8.4, Year = 2019, Duration = 122 },
                new Movie { Title = "Tenet", Genre = "Sci-Fi", Rating = 7.3, Year = 2020, Duration = 150 },
                new Movie { Title = "Gladiator", Genre = "Action", Rating = 8.5, Year = 2000, Duration = 155 },
                new Movie { Title = "The Matrix", Genre = "Sci-Fi", Rating = 8.7, Year = 1999, Duration = 136 },
                new Movie { Title = "Whiplash", Genre = "Drama", Rating = 8.5, Year = 2014, Duration = 107 },
                new Movie { Title = "The Godfather", Genre = "Crime", Rating = 9.2, Year = 1972, Duration = 175 },
                new Movie { Title = "The Social Network", Genre = "Biography", Rating = 7.7, Year = 2010, Duration = 120 },
                new Movie { Title = "Dune", Genre = "Sci-Fi", Rating = 8.0, Year = 2021, Duration = 155 },
                new Movie { Title = "Top Gun: Maverick", Genre = "Action", Rating = 8.3, Year = 2022, Duration = 130 }
            };
        }

        private void ShowAll_Click(object sender, RoutedEventArgs e)
        {
            MoviesView.Filter = null;
            MoviesView.Refresh();
            ResultText.Text = string.Empty;
        }

        private void SearchByTitle_Click(object sender, RoutedEventArgs e)
        {
            string search = TitleSearchBox.Text ?? string.Empty;

            MoviesView.Filter = m =>
            {
                var movie = m as Movie;
                return movie.Title?.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
            };

            MoviesView.Refresh();
            ResultText.Text = $"Found: {MoviesView.Cast<object>().Count()}";
        }

        private void FilterByRating_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(RatingInputBox.Text, out double threshold))
            {
                MoviesView.Filter = m =>
                {
                    var movie = m as Movie;
                    return movie.Rating > threshold;
                };

                MoviesView.Refresh();
                ResultText.Text = $"Count: {MoviesView.Cast<object>().Count()}";
            }
        }

        private void FilterByYear_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(YearInputBox.Text, out int year))
            {
                MoviesView.Filter = m =>
                {
                    var movie = m as Movie;
                    return movie.Year > year;
                };

                MoviesView.Refresh();
                ResultText.Text = $"Count: {MoviesView.Cast<object>().Count()}";
            }
        }

        private void SortByRating_Click(object sender, RoutedEventArgs e)
        {
            var sorted = Movies
                    .OrderByDescending(m => m.Rating)
                    .ToList();

            Movies.Clear();

            foreach (var movie in sorted)
                Movies.Add(movie);
        }

        private void Statistics_Click(object sender, RoutedEventArgs e)
        {
            var count = Movies.Count;
            var avg = Movies.Average(m => m.Rating);
            var max = Movies.Max(m => m.Rating);

            ResultText.Text = $"Count: {count}; Avg rating: {avg:F2}; Max rating: {max:F1}";
        }

        private void CheckExists_Click(object sender, RoutedEventArgs e)
        {
            string title = CheckTitleBox.Text ?? string.Empty;

            bool exists = Movies.Any(m =>
                string.Equals(m.Title, title, StringComparison.OrdinalIgnoreCase));

            ResultText.Text = exists ? "Found" : "Not found";
        }
        private void DeleteSelected_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedMovie != null)
            {
                Movies.Remove(SelectedMovie);
                MoviesView.Refresh();
                ResultText.Text = "Movie deleted";
            }
            else
            {
                ResultText.Text = "No movie selected";
            }
        }
    }
}