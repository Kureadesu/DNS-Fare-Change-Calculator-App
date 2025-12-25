using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace DNS_Fare_Change_Calculator
{
    public partial class BulakanGuiguintoWindow : Window
    {
        private const int FARE_REGULAR = 15;  // Updated from 13 to 15
        private const int DISCOUNT_AMOUNT = 2;

        private readonly SolidColorBrush DEFAULT_BUTTON_COLOR = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF814622"));
        private readonly SolidColorBrush SELECTED_BUTTON_COLOR = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF218C17"));

        private int selectedPassengerCount = 1;
        private int selectedAmountPaid = 20;

        public BulakanGuiguintoWindow()
        {
            InitializeComponent();
            SetDefaultSelections();
        }

        private void SetDefaultSelections()
        {
            btnAmount20.Background = SELECTED_BUTTON_COLOR;
            btnPass1.Background = SELECTED_BUTTON_COLOR;
            displayChange.Text = "0";
        }

        private void AmountButton_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;
            int amount = int.Parse(clickedButton.Tag.ToString());
            selectedAmountPaid = amount;

            btnAmount20.Background = DEFAULT_BUTTON_COLOR;
            btnAmount50.Background = DEFAULT_BUTTON_COLOR;
            btnAmount100.Background = DEFAULT_BUTTON_COLOR;

            clickedButton.Background = SELECTED_BUTTON_COLOR;
        }

        private void PassengerButton_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;
            int count = int.Parse(clickedButton.Tag.ToString());
            selectedPassengerCount = count;

            btnPass1.Background = DEFAULT_BUTTON_COLOR;
            btnPass2.Background = DEFAULT_BUTTON_COLOR;
            btnPass3.Background = DEFAULT_BUTTON_COLOR;
            btnPass4.Background = DEFAULT_BUTTON_COLOR;
            btnPass5.Background = DEFAULT_BUTTON_COLOR;

            clickedButton.Background = SELECTED_BUTTON_COLOR;
        }

        private void DiscountedFare_Click(object sender, RoutedEventArgs e)
        {
            CalculateAndDisplayChange(true);
        }

        private void RegularFare_Click(object sender, RoutedEventArgs e)
        {
            CalculateAndDisplayChange(false);
        }

        private void CalculateAndDisplayChange(bool isDiscounted)
        {
            // Flat fare for Bulakan-Guiguinto route (under 4km)
            int farePerPassenger = FARE_REGULAR; // 15

            // Apply discount if applicable
            if (isDiscounted)
            {
                farePerPassenger -= DISCOUNT_AMOUNT; // 15 - 2 = 13
            }

            // Calculate total fare
            int totalFare = farePerPassenger * selectedPassengerCount;

            // Calculate change
            int change = selectedAmountPaid - totalFare;

            if (change < 0)
            {
                MessageBox.Show($"Amount paid is less than total fare (₱{totalFare})",
                    "Insufficient Payment", MessageBoxButton.OK, MessageBoxImage.Warning);
                displayChange.Text = "Short";
            }
            else
            {
                displayChange.Text = change.ToString();
            }
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            selectedAmountPaid = 20;
            selectedPassengerCount = 1;
            displayChange.Text = "0";

            btnAmount20.Background = SELECTED_BUTTON_COLOR;
            btnAmount50.Background = DEFAULT_BUTTON_COLOR;
            btnAmount100.Background = DEFAULT_BUTTON_COLOR;

            btnPass1.Background = SELECTED_BUTTON_COLOR;
            btnPass2.Background = DEFAULT_BUTTON_COLOR;
            btnPass3.Background = DEFAULT_BUTTON_COLOR;
            btnPass4.Background = DEFAULT_BUTTON_COLOR;
            btnPass5.Background = DEFAULT_BUTTON_COLOR;
        }

        private void GoBack_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}