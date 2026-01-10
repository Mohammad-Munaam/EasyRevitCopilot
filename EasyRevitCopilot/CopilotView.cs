using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace EasyRevitCopilot
{
    public class CopilotView : UserControl
    {
        private TextBox _questionTextBox;
        private TextBox _responseTextBox;
        private Button _askButton;

        public CopilotView()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            StackPanel mainPanel = new StackPanel { Margin = new Thickness(10) };

            mainPanel.Children.Add(new TextBlock
            {
                Text = "Easy Revit Copilot",
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 10)
            });

            _questionTextBox = new TextBox { Height = 30, Margin = new Thickness(0, 0, 0, 10) };
            mainPanel.Children.Add(_questionTextBox);

            _askButton = new Button { Content = "Ask", Height = 30, Margin = new Thickness(0, 0, 0, 10) };
            _askButton.Click += OnAskCopilotClicked;
            mainPanel.Children.Add(_askButton);

            _responseTextBox = new TextBox
            {
                IsReadOnly = true,
                AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Height = 220
            };
            mainPanel.Children.Add(_responseTextBox);

            Content = mainPanel;
        }

        private void OnAskCopilotClicked(object sender, RoutedEventArgs e)
        {
            string question = _questionTextBox.Text;

            if (string.IsNullOrWhiteSpace(question))
            {
                MessageBox.Show("Please enter a question first.", "Easy Revit Copilot");
                return;
            }

            // Disable Ask button to prevent spam clicks
            _askButton.IsEnabled = false;

            CopilotRequest.CurrentQuestion = question;
            _responseTextBox.Text = "Reading walls from model...";

            // Raise ExternalEvent
            CopilotDockablePane.ReadWallsEvent?.Raise();

            // Refresh UI safely
            Dispatcher.BeginInvoke(new Action(() =>
            {
                _responseTextBox.Text = CopilotResponse.LatestAnswer;
                _askButton.IsEnabled = true; // Re-enable button
            }), DispatcherPriority.Background);
        }
    }
}


