using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace WPFBrowser
{
    public partial class SearchResultsWindow : Window
    {
        public string? SelectedUrl { get; private set; }

        public SearchResultsWindow(string query, List<SearchResult> results)
        {
            InitializeComponent();

            searchQueryText.Text = query;
            resultsCountText.Text = results.Count == 0
                ? "No results"
                : $"About {results.Count} result{(results.Count == 1 ? "" : "s")} ({DateTime.Now:HH:mm:ss})";

            if (results.Count > 0)
            {
                resultsListBox.ItemsSource = results;
            }
            else
            {
                resultsListBox.Visibility = Visibility.Collapsed;
                noResultsPanel.Visibility = Visibility.Visible;
            }
        }

        private void Result_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.DataContext is SearchResult result)
            {
                SelectedUrl = result.Url;
                DialogResult = true;
                Close();
            }
        }

        private void Result_MouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is Border border)
            {
                border.Background = new SolidColorBrush(Color.FromRgb(248, 249, 250));
            }
        }

        private void Result_MouseLeave(object sender, MouseEventArgs e)
        {
            if (sender is Border border)
            {
                border.Background = Brushes.White;
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}