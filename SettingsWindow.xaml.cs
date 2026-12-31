using System.Windows;
using System.Windows.Controls;
using AiAssistant.Models;
using AiAssistant.Models.Enums;
using AiAssistant.Services;

namespace AiAssistant
{
    public partial class SettingsWindow : Window
    {
        private readonly SettingsService _settingsService;
        private AppSettings _settings;

        public AppSettings Settings => _settings;

        public SettingsWindow(SettingsService settingsService, AppSettings settings)
        {
            InitializeComponent();
            _settingsService = settingsService;
            _settings = settings;
            LoadSettings();
        }

        private void LoadSettings()
        {
            ApiProviderComboBox.SelectedIndex = _settings.ApiProvider switch
            {
                ApiProvider.OpenAI => 0,
                ApiProvider.Azure => 1,
                ApiProvider.DeepSeek => 2,
                _ => 0,
            };

            if (!string.IsNullOrEmpty(_settings.OpenAIApiKey))
            {
                OpenAIApiKeyBox.Password = _settings.OpenAIApiKey;
            }
            ModelTextBox.Text = _settings.Model;

            AzureEndpointTextBox.Text = _settings.AzureEndpoint;
            if (!string.IsNullOrEmpty(_settings.AzureApiKey))
            {
                AzureApiKeyBox.Password = _settings.AzureApiKey;
            }
            DeploymentNameTextBox.Text = _settings.DeploymentName;

            if (!string.IsNullOrEmpty(_settings.DeepSeekApiKey))
            {
                DeepSeekApiKeyBox.Password = _settings.DeepSeekApiKey;
            }
            DeepSeekEndpointTextBox.Text = _settings.DeepSeekEndpoint;
            DeepSeekModelTextBox.Text = _settings.DeepSeekModel;

            SystemMessageTextBox.Text = _settings.SystemChatMessage;
            UserMessageTextBox.Text = _settings.UserChatMessage;

            UpdateVisibility();
        }

        private void ApiProviderComboBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e
        )
        {
            UpdateVisibility();
        }

        private void UpdateVisibility()
        {
            OpenAISettingsGroup.Visibility = ApiProviderComboBox.SelectedIndex == 0
                ? Visibility.Visible
                : Visibility.Collapsed;
            AzureSettingsGroup.Visibility = ApiProviderComboBox.SelectedIndex == 1
                ? Visibility.Visible
                : Visibility.Collapsed;
            DeepSeekSettingsGroup.Visibility = ApiProviderComboBox.SelectedIndex == 2
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _settings.ApiProvider = ApiProviderComboBox.SelectedIndex switch
                {
                    0 => ApiProvider.OpenAI,
                    1 => ApiProvider.Azure,
                    2 => ApiProvider.DeepSeek,
                    _ => throw new InvalidOperationException("Select an API provider."),
                };
                _settings.OpenAIApiKey = OpenAIApiKeyBox.Password;
                _settings.Model = ModelTextBox.Text;
                _settings.AzureEndpoint = AzureEndpointTextBox.Text;
                _settings.AzureApiKey = AzureApiKeyBox.Password;
                _settings.DeploymentName = DeploymentNameTextBox.Text;
                _settings.DeepSeekApiKey = DeepSeekApiKeyBox.Password;
                _settings.DeepSeekEndpoint = DeepSeekEndpointTextBox.Text;
                _settings.DeepSeekModel = DeepSeekModelTextBox.Text;
                _settings.SystemChatMessage = SystemMessageTextBox.Text;
                _settings.UserChatMessage = UserMessageTextBox.Text;

                _settingsService.SaveSettings(_settings);
                MessageBox.Show(
                    "Settings saved successfully!",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to save settings: {ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
