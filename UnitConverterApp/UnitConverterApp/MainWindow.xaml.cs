using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace UnitConverterApp
{
    // Define all available units
    public enum Unit
    {
        // Length
        Meter, Kilometer, Centimeter, Millimeter, Mile, Yard, Foot, Inch,

        // Weight
        Kilogram, Gram, Milligram, Pound, Ounce, Stone,

        // Temperature
        Celsius, Fahrenheit, Kelvin
    }
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Track the currently visible content panel for the animation logic
        private Border _currentContent;

        public MainWindow()
        {
            InitializeComponent();
            InitializeUnitConverters();

            // Set the initial content panel and button highlight on load
            _currentContent = LengthContent;
            HighlightSelectedButton(LengthButton);

        }

        private void InitializeUnitConverters()
        {
            // Populate Length ComboBoxes
            List<Unit> lengthUnits = new List<Unit>
            {
                Unit.Meter, Unit.Kilometer, Unit.Centimeter, Unit.Millimeter, Unit.Mile, Unit.Yard, Unit.Foot, Unit.Inch
            };
            CmbFromLength.ItemsSource = lengthUnits;
            CmbToLength.ItemsSource = lengthUnits;
            CmbFromLength.SelectedIndex = 0; // Default to Meter
            CmbToLength.SelectedIndex = 6; // Default to Foot

            // Populate Weight ComboBoxes
            List<Unit> weightUnits = new List<Unit>
            {
                Unit.Kilogram, Unit.Gram, Unit.Milligram, Unit.Pound, Unit.Ounce, Unit.Stone
            };
            CmbFromWeight.ItemsSource = weightUnits;
            CmbToWeight.ItemsSource = weightUnits;
            CmbFromWeight.SelectedIndex = 0; // Default to Kilogram
            CmbToWeight.SelectedIndex = 3; // Default to Pound

            // Populate Temperature ComboBoxes
            List<Unit> temperatureUnits = new List<Unit>
            {
                Unit.Celsius, Unit.Fahrenheit, Unit.Kelvin
            };
            CmbFromTemperature.ItemsSource = temperatureUnits;
            CmbToTemperature.ItemsSource = temperatureUnits;
            CmbFromTemperature.SelectedIndex = 0; // Default to Celsius
            CmbToTemperature.SelectedIndex = 1; // Default to Fahrenheit

            // Perform the initial conversion on launch (will default to 0 or blank)
            PerformConversion();
        }

        private void CategoryButton_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;
            if (clickedButton == null) return;
            string category = clickedButton.Tag.ToString();

            Border nextContent = null;
            switch (category)
            {
                case "Length":
                    nextContent = LengthContent;
                    break;
                case "Weight":
                    nextContent = WeightContent;
                    break;
                case "Temperature":
                    nextContent = TemperatureContent;
                    break;
            }

            if (nextContent != null && nextContent != _currentContent)
            {
                SwitchContentWithAnimation(nextContent);
                HighlightSelectedButton(clickedButton);
            }
        }
        private void SwitchContentWithAnimation(Border nextContent)
        {
            // 1. Fade out the current content
            if (_currentContent != null)
            {
                Storyboard fadeOut = (Storyboard)FindResource("ContentFadeOut");
                fadeOut.Completed += (s, e) =>
                {
                    _currentContent.Visibility = Visibility.Collapsed;
                    _currentContent = nextContent;

                    // 2. Fade in the next content
                    _currentContent.Visibility = Visibility.Visible;
                    Storyboard fadeIn = (Storyboard)FindResource("ContentFadeIn");
                    fadeIn.Begin(_currentContent);

                    // 3. Perform conversion for the new tab
                    PerformConversion();
                };
                fadeOut.Begin(_currentContent);
            }
        }
        private void HighlightSelectedButton(Button selectedButton)
        {
            // Define the colors
            Brush defaultBg = (Brush)FindResource("CardBackground");
            Brush defaultFg = (Brush)FindResource("PrimaryText");
            Brush selectedBg = (Brush)FindResource("PrimaryColor"); // Blue
            Brush selectedFg = Brushes.White;

            // List of all category buttons
            Button[] buttons = { LengthButton, WeightButton, TemperatureButton };

            // Apply default styles to all buttons
            foreach (var button in buttons)
            {
                button.Background = defaultBg;
                button.Foreground = defaultFg;
                // Find the TextBlock inside the StackPanel inside the Button's Content
                if (button.Content is StackPanel stackPanel && stackPanel.Children.OfType<TextBlock>().FirstOrDefault() is TextBlock textBlock)
                {
                    textBlock.Foreground = defaultFg;
                }
                // Find the Icon (FontAwesome)
                if (button.Content is StackPanel stackPanelIcon && stackPanelIcon.Children.OfType<FontAwesome.WPF.FontAwesome>().FirstOrDefault() is FontAwesome.WPF.FontAwesome icon)
                {
                    icon.Foreground = defaultFg;
                }
            }

            // Apply selected style to the clicked button
            selectedButton.Background = selectedBg;
            selectedButton.Foreground = selectedFg;
            if (selectedButton.Content is StackPanel selectedStackPanel && selectedStackPanel.Children.OfType<TextBlock>().FirstOrDefault() is TextBlock selectedTextBlock)
            {
                selectedTextBlock.Foreground = selectedFg;
            }
            if (selectedButton.Content is StackPanel selectedStackPanelIcon && selectedStackPanelIcon.Children.OfType<FontAwesome.WPF.FontAwesome>().FirstOrDefault() is FontAwesome.WPF.FontAwesome selectedIcon)
            {
                selectedIcon.Foreground = selectedFg;
            }
        }

        private void Unit_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Only perform conversion if an item is selected
            if (e.AddedItems.Count > 0)
            {
                PerformConversion();
            }
        }

        private void Input_TextChanged(object sender, TextChangedEventArgs e)
        {
            PerformConversion();
        }

        private void SwapUnits_Click(object sender, RoutedEventArgs e)
        {
            // Find the currently visible content and swap its units
            if (_currentContent == LengthContent)
            {
                SwapComboBoxSelections(CmbFromLength, CmbToLength);
            }
            else if (_currentContent == WeightContent)
            {
                SwapComboBoxSelections(CmbFromWeight, CmbToWeight);
            }
            else if (_currentContent == TemperatureContent)
            {
                SwapComboBoxSelections(CmbFromTemperature, CmbToTemperature);
            }
            PerformConversion();
        }

        private void SwapComboBoxSelections(ComboBox cmbFrom, ComboBox cmbTo)
        {
            // Swap the selected indices
            int fromIndex = cmbFrom.SelectedIndex;
            cmbFrom.SelectedIndex = cmbTo.SelectedIndex;
            cmbTo.SelectedIndex = fromIndex;
        }

        private void PerformConversion()
        {
            // Find active input, output, and unit controls
            TextBox txtInput = null;
            TextBox txtResult = null;
            ComboBox cmbFrom = null;
            ComboBox cmbTo = null;
            Func<double, Unit, Unit, double> converter = null;

            if (_currentContent == LengthContent)
            {
                txtInput = TxtValueLength;
                txtResult = TxtResultLength;
                cmbFrom = CmbFromLength;
                cmbTo = CmbToLength;
                converter = ConvertLength;
            }
            else if (_currentContent == WeightContent)
            {
                txtInput = TxtValueWeight;
                txtResult = TxtResultWeight;
                cmbFrom = CmbFromWeight;
                cmbTo = CmbToWeight;
                converter = ConvertWeight;
            }
            else if (_currentContent == TemperatureContent)
            {
                txtInput = TxtValueTemperature;
                txtResult = TxtResultTemperature;
                cmbFrom = CmbFromTemperature;
                cmbTo = CmbToTemperature;
                converter = ConvertTemperature;
            }

            if (txtInput == null || cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
            {
                // Safety check
                return;
            }

            // Check for empty input on load
            if (string.IsNullOrWhiteSpace(txtInput.Text))
            {
                txtResult.Text = string.Empty;
                return;
            }

            // Input Validation and Conversion
            if (double.TryParse(txtInput.Text, out double value))
            {
                Unit fromUnit = (Unit)cmbFrom.SelectedItem;
                Unit toUnit = (Unit)cmbTo.SelectedItem;

                try
                {
                    double result = converter(value, fromUnit, toUnit);
                    txtResult.Text = result.ToString("N8"); // Format to 8 decimal places
                }
                catch (Exception ex)
                {
                    txtResult.Text = $"Error: {ex.Message}";
                }
            }
            else
            {
                txtResult.Text = "Invalid Input";
            }
        }


        // Base Unit: Meter (m)
        private double ConvertLength(double value, Unit fromUnit, Unit toUnit)
        {
            // Step 1: Convert input value to the Base Unit (Meter)
            double baseValue;
            switch (fromUnit)
            {
                case Unit.Kilometer:
                    baseValue = value * 1000.0;
                    break;
                case Unit.Centimeter:
                    baseValue = value / 100.0;
                    break;
                case Unit.Millimeter:
                    baseValue = value / 1000.0;
                    break;
                case Unit.Mile:
                    baseValue = value * 1609.34;
                    break;
                case Unit.Yard:
                    baseValue = value * 0.9144;
                    break;
                case Unit.Foot:
                    baseValue = value * 0.3048;
                    break;
                case Unit.Inch:
                    baseValue = value * 0.0254;
                    break;
                case Unit.Meter:
                default:
                    baseValue = value;
                    break;
            }

            // Step 2: Convert from the Base Unit (Meter) to the final target unit
            double result;
            switch (toUnit)
            {
                case Unit.Kilometer:
                    result = baseValue / 1000.0;
                    break;
                case Unit.Centimeter:
                    result = baseValue * 100.0;
                    break;
                case Unit.Millimeter:
                    result = baseValue * 1000.0;
                    break;
                case Unit.Mile:
                    result = baseValue / 1609.34;
                    break;
                case Unit.Yard:
                    result = baseValue / 0.9144;
                    break;
                case Unit.Foot:
                    result = baseValue / 0.3048;
                    break;
                case Unit.Inch:
                    result = baseValue / 0.0254;
                    break;
                case Unit.Meter:
                default:
                    result = baseValue;
                    break;
            }

            return result;
        }

        // Base Unit: Kilogram (kg)
        private double ConvertWeight(double value, Unit fromUnit, Unit toUnit)
        {
            // Step 1: Convert input value to the Base Unit (Kilogram)
            double baseValue;
            switch (fromUnit)
            {
                case Unit.Gram:
                    baseValue = value / 1000.0;
                    break;
                case Unit.Milligram:
                    baseValue = value / 1000000.0;
                    break;
                case Unit.Pound: // 1 lb = 0.453592 kg
                    baseValue = value * 0.453592;
                    break;
                case Unit.Ounce: // 1 oz = 0.0283495 kg
                    baseValue = value * 0.0283495;
                    break;
                case Unit.Stone: // 1 st = 6.35029 kg
                    baseValue = value * 6.35029;
                    break;
                case Unit.Kilogram:
                default:
                    baseValue = value;
                    break;
            }

            // Step 2: Convert from the Base Unit (Kilogram) to the final target unit
            double result;
            switch (toUnit)
            {
                case Unit.Gram:
                    result = baseValue * 1000.0;
                    break;
                case Unit.Milligram:
                    result = baseValue * 1000000.0;
                    break;
                case Unit.Pound:
                    result = baseValue / 0.453592;
                    break;
                case Unit.Ounce:
                    result = baseValue / 0.0283495;
                    break;
                case Unit.Stone:
                    result = baseValue / 6.35029;
                    break;
                case Unit.Kilogram:
                default:
                    result = baseValue;
                    break;
            }

            return result;
        }

        // Base Unit: Celsius (°C)
        private double ConvertTemperature(double value, Unit fromUnit, Unit toUnit)
        {
            // Step 1: Convert input value to the Base Unit (Celsius)
            double baseValue;
            switch (fromUnit)
            {
                case Unit.Fahrenheit:
                    baseValue = (value - 32.0) * (5.0 / 9.0);
                    break;
                case Unit.Kelvin:
                    baseValue = value - 273.15;
                    break;
                case Unit.Celsius:
                default:
                    baseValue = value;
                    break;
            }

            // Step 2: Convert from the Base Unit (Celsius) to the final target unit
            double result;
            switch (toUnit)
            {
                case Unit.Fahrenheit:
                    result = (baseValue * (9.0 / 5.0)) + 32.0;
                    break;
                case Unit.Kelvin:
                    result = baseValue + 273.15;
                    break;
                case Unit.Celsius:
                default:
                    result = baseValue;
                    break;
            }

            return result;
        }
    }
}
