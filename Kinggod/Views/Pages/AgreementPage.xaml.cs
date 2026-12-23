/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using Kinggod.Helpers;
using Kinggod.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Kinggod.Views
{
    public sealed partial class AgreementPage : Page
    {
        private enum OnboardingStep
        {
            Agreement,
            IconCheck,
            DataDir,
            Complete
        }

        private const int CompleteBadgeHoldMilliseconds = 1000;

        private readonly OnboardingMotion _motion = new();
        private bool _measuringAgreement;
        private bool _hasEntered;
        private bool _isTransitioning;
        private bool _isRestarting;

        public AgreementViewModel ViewModel
        {
            get;
        }

        public AgreementPage()
        {
            ViewModel = App.GetService<AgreementViewModel>();
            InitializeComponent();
            AgreementBody.RegisterPropertyChangedCallback(TextBlock.TextProperty, OnAgreementTextChanged);
        }

        private OnboardingStep CurrentStep => ViewModel.IsCompleteMode
            ? OnboardingStep.Complete
            : ViewModel.IsDataDirMode
                ? OnboardingStep.DataDir
                : ViewModel.IsIconCheckMode
                    ? OnboardingStep.IconCheck
                    : OnboardingStep.Agreement;

        private IReadOnlyList<FrameworkElement> GetStepItems(OnboardingStep step)
        {
            return step switch
            {
                OnboardingStep.IconCheck => OnboardingMotion.CollectVisible(IconCheckSection),
                OnboardingStep.DataDir => OnboardingMotion.CollectVisible(DataDirSection),
                OnboardingStep.Complete => GetCompleteBadgeItems(),
                _ => new FrameworkElement[]
                {
                    IconImage,
                    TitleText,
                    DescText,
                    AgreementArea,
                    AgreementActionBar
                }
            };
        }

        private IReadOnlyList<FrameworkElement> GetAllMotionItems()
        {
            var items = new List<FrameworkElement>
            {
                IconImage,
                TitleText,
                DescText,
                AgreementArea,
                AgreementActionBar
            };

            items.AddRange(OnboardingMotion.CollectVisible(IconCheckSection));
            items.AddRange(OnboardingMotion.CollectVisible(DataDirSection));
            items.AddRange(GetCompleteBadgeItems());
            items.AddRange(GetWelcomeItems());

            return items;
        }

        private IReadOnlyList<FrameworkElement> GetCompleteBadgeItems()
        {
            return OnboardingMotion.CollectVisible(CompleteBadgeArea);
        }

        private IReadOnlyList<FrameworkElement> GetWelcomeItems()
        {
            return OnboardingMotion.CollectVisible(WelcomePanel);
        }

        private void OnPageLoaded(object sender, RoutedEventArgs e)
        {
            if (_hasEntered) return;
            _hasEntered = true;

            _motion.Prepare(GetAllMotionItems());
            _ = EnterStepAsync(CurrentStep);
            _ = ViewModel.InitializeAgreementTextAsync();
            _ = ViewModel.InitTelemetryChoiceAsync();
        }

        private async void OnReloadAgreementClick(object sender, RoutedEventArgs e)
        {
            await ViewModel.InitializeAgreementTextAsync();
        }

        private void OnAgreementTextChanged(DependencyObject sender, DependencyProperty property)
        {
            if (_measuringAgreement) return;
            _measuringAgreement = true;
            DispatcherQueue.TryEnqueue(() =>
            {
                AgreementScrollViewer.ChangeView(null, 0, null, disableAnimation: true);
                AgreementScrollViewer.UpdateLayout();
                ViewModel.Agreement.OnLayout(AgreementScrollViewer.ScrollableHeight);
                _measuringAgreement = false;
            });
        }

        private async void OnShowOriginalClick(object sender, RoutedEventArgs e)
        {
            var dialog = new ContentDialog
            {
                XamlRoot = XamlRoot,
                Title = "AgreementPage_Title".GetLocalized(),
                Content = new ScrollViewer
                {
                    MaxHeight = XamlRoot.Size.Height * 0.55,
                    Content = new TextBlock
                    {
                        Text = ViewModel.Agreement.OriginalText,
                        TextWrapping = TextWrapping.Wrap,
                        IsTextSelectionEnabled = true
                    }
                },
                CloseButtonText = "CloseBtn".GetLocalized()
            };
            await dialog.ShowAsync();
        }

        private async Task EnterStepAsync(OnboardingStep step)
        {
            if (step == OnboardingStep.Complete)
            {
                await EnterCompleteStepAsync();
                return;
            }

            var items = GetStepItems(step);
            _motion.Prepare(items);
            await _motion.EnterAsync(items);
        }

        private async Task EnterCompleteStepAsync()
        {
            if (!_motion.AnimationEnabled)
            {
                ShowWelcomePanel();
                _ = _motion.EnterAsync(GetWelcomeItems());
                return;
            }

            var badgeItems = GetCompleteBadgeItems();
            _motion.Prepare(badgeItems);
            await _motion.EnterAsync(badgeItems);

            await Task.Delay(CompleteBadgeHoldMilliseconds);

            await _motion.ExitAsync(badgeItems);

            ShowWelcomePanel();

            var welcomeItems = GetWelcomeItems();
            _motion.Prepare(welcomeItems);
            await _motion.EnterAsync(welcomeItems);
        }

        private void ShowWelcomePanel()
        {
            CompleteBadgeArea.Visibility = Visibility.Collapsed;
            WelcomePanel.Visibility = Visibility.Visible;
        }

        private async Task AdvanceAsync(Action advance)
        {
            if (_isTransitioning) return;
            _isTransitioning = true;

            try
            {
                var currentItems = GetStepItems(CurrentStep);
                _motion.Settle(currentItems);

                await _motion.ExitAsync(currentItems);

                advance();

                await EnterStepAsync(CurrentStep);
            }
            finally
            {
                _isTransitioning = false;
            }
        }

        private async void OnAgreementNextClick(object sender, RoutedEventArgs e)
        {
            if (!ViewModel.Agreement.IsChecked) return;

            await AdvanceAsync(ViewModel.EnterIconCheckStep);
        }

        private async void OnIconCheckConfirmClick(object sender, RoutedEventArgs e)
        {
            await AdvanceAsync(ViewModel.EnterDataDirStep);
        }

        private async void OnDataDirNextClick(object sender, RoutedEventArgs e)
        {
            if (!await ViewModel.TryPrepareDataDirStepAsync()) return;

            if (!await ViewModel.SaveAgreementAcceptedAsync())
            {
                ViewModel.PathError = "Agreement_SaveFailed".GetLocalized();
                return;
            }

            await AdvanceAsync(ViewModel.EnterCompleteStep);
        }

        private void OnAgreementScrollChanged(object sender, ScrollViewerViewChangedEventArgs e)
        {
            if (_measuringAgreement) return;
            var sv = (ScrollViewer)sender;
            ViewModel.Agreement.OnScroll(sv.VerticalOffset, sv.ScrollableHeight);
        }

        private void OnRestartClick(object sender, RoutedEventArgs e)
        {
            if (_isRestarting) return;
            _isRestarting = true;

            RestartButton.IsEnabled = false;
            RestartStatusText.Text = "Agreement_Restarting".GetLocalized();

            if (ViewModel.TryRestart()) return;

            RestartStatusText.Text = "Agreement_RestartFailed".GetLocalized();
            RestartButton.IsEnabled = true;
            _isRestarting = false;
        }
    }
}