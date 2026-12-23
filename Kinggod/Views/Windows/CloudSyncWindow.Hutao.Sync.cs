using Kinggod.Helpers;
using Kinggod.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Kinggod.Views;

public sealed partial class CloudSyncWindow
{
    private void OnHutaoPullSaveModeChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_suppressHutaoSaveModeSync) return;
        UpdatePullSaveModeUi();
    }

    private void OnHutaoPullExistingSlotChanged(object sender, SelectionChangedEventArgs e)
    {
    }

    private void OnHutaoToggleSelectAllPullClick(object sender, RoutedEventArgs e)
    {
        if (_hutaoGachaEntries.Count == 0) return;
        var selectAll = _hutaoGachaEntries.Any(x => !x.IsSelected);
        foreach (var entry in _hutaoGachaEntries)
        {
            entry.IsSelected = selectAll;
        }
    }

    private async void OnHutaoLoadEntriesClick(object sender, RoutedEventArgs e)
    {
        if (IsBusy) return;
        if (!EnsureHutaoLoggedInForUiAction()) return;

        SetBusy(true);
        try
        {
            await RefreshHutaoGachaEntriesAsync(silent: false);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async Task<bool> RefreshHutaoGachaEntriesAsync(bool silent)
    {
        if (_closed || !_hutaoCloud.IsLoggedIn || _hutaoEntriesLoading)
        {
            return false;
        }

        _hutaoEntriesLoading = true;
        try
        {
            var res = await _hutaoCloud.GetGachaEntriesAsync();
            if (_closed) return false;

            if (!res.Ok)
            {
                if (!silent)
                {
                    ShowMessage(InfoBarSeverity.Error, "HutaoSync_FailedTitle".GetLocalized(), res.Message);
                }

                return false;
            }

            _hutaoEntriesLoadedForEmail = _hutaoCloud.CurrentEmail;
            _allHutaoGachaEntries.Clear();
            foreach (var entry in (res.Data ?? new List<HutaoGachaEntry>()).OrderBy(x => x.Uid, StringComparer.Ordinal))
            {
                _allHutaoGachaEntries.Add(new HutaoGachaEntrySelectionItem
                {
                    Uid = entry.Uid,
                    ItemCount = entry.ItemCount,
                    Excluded = entry.Excluded,
                    IsSelected = true,
                    RoleTitle = ResolveUidDisplayTitle(entry.Uid)
                });
            }

            ApplyHutaoGachaRoleFilter();
            if (!silent)
            {
                ShowMessage(InfoBarSeverity.Success, "HutaoSync_SuccessTitle".GetLocalized(),
                    string.Format("HutaoSync_MsgEntriesLoadedFormat".GetLocalized(), _allHutaoGachaEntries.Count));
            }

            return true;
        }
        finally
        {
            _hutaoEntriesLoading = false;
        }
    }

    private async void OnHutaoDeleteGachaUidClick(object sender, RoutedEventArgs e)
    {
        if (IsBusy || sender is not FrameworkElement { Tag: string uid } || string.IsNullOrWhiteSpace(uid)) return;

        var dialog = new ContentDialog
        {
            Title = "HutaoSync_ConfirmDeleteUidTitle".GetLocalized(),
            Content = string.Format("HutaoSync_ConfirmDeleteUidMsgFormat".GetLocalized(), uid),
            PrimaryButtonText = "CloudSync_DeleteConfirmBtn".GetLocalized(),
            CloseButtonText = "CloudSync_CancelBtn".GetLocalized(),
            DefaultButton = ContentDialogButton.Close,
            XamlRoot = RootGrid.XamlRoot
        };
        if (await dialog.ShowAsync() != ContentDialogResult.Primary) return;

        SetBusy(true);
        try
        {
            var res = await _hutaoCloud.DeleteGachaUidAsync(uid);
            if (!res.Ok)
            {
                ShowMessage(InfoBarSeverity.Error, "HutaoSync_FailedTitle".GetLocalized(), res.Message);
                return;
            }

            _allHutaoGachaEntries.RemoveAll(x => string.Equals(x.Uid, uid, StringComparison.Ordinal));
            var target = _hutaoGachaEntries.FirstOrDefault(x => string.Equals(x.Uid, uid, StringComparison.Ordinal));
            if (target != null)
            {
                _hutaoGachaEntries.Remove(target);
            }

            UpdateHutaoRepeaterEmptyStates();
            ShowMessage(InfoBarSeverity.Success, "HutaoSync_SuccessTitle".GetLocalized(),
                string.Format("HutaoSync_MsgDeleteUidSuccessFormat".GetLocalized(), uid, res.Data));
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async void OnHutaoPullToKinggodClick(object sender, RoutedEventArgs e)
    {
        if (IsBusy) return;
        if (!EnsureKinggodReadyForUiAction() || !EnsureHutaoLoggedInForUiAction()) return;

        if (_allHutaoGachaEntries.Count == 0)
        {
            SetBusy(true);
            try
            {
                var loaded = await RefreshHutaoGachaEntriesAsync(silent: false);
                if (!loaded) return;
            }
            finally
            {
                SetBusy(false);
            }

            if (_allHutaoGachaEntries.Count == 0)
            {
                ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(),
                    "HutaoSync_ErrNoHutaoGachaData".GetLocalized());
                return;
            }
        }

        var selectedUids = _hutaoGachaEntries
            .Where(x => x.IsSelected && !string.IsNullOrWhiteSpace(x.Uid))
            .Select(x => x.Uid)
            .ToList();

        if (selectedUids.Count == 0)
        {
            ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(),
                "HutaoSync_ErrSelectUidFirst".GetLocalized());
            return;
        }

        var isExistingMode = (HutaoPullSaveModeCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString() == "existing";
        string targetSlot;
        bool mergeExisting;
        bool overwriteExisting;

        if (isExistingMode)
        {
            if (HutaoPullExistingSlotCombo.SelectedItem is not string existingSlot ||
                string.IsNullOrWhiteSpace(existingSlot))
            {
                ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(),
                    "HutaoSync_ErrSelectKinggodArchive".GetLocalized());
                return;
            }

            targetSlot = existingSlot.Trim();
            mergeExisting = HutaoMergeExistingCheckBox.IsChecked == true;
            overwriteExisting = true;
        }
        else
        {
            targetSlot = HutaoPullTargetSlotBox.Text.Trim();
            if (!_cloudSync.IsValidSlotName(targetSlot))
            {
                ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(),
                    "CloudSync_ErrInvalidSlot".GetLocalized());
                HutaoPullTargetSlotBox.Focus(FocusState.Programmatic);
                return;
            }

            if (_kinggodUigfSlots.Contains(targetSlot, StringComparer.OrdinalIgnoreCase))
            {
                var conflictDialog = new ContentDialog
                {
                    Title = "HutaoSync_PullConflictTitle".GetLocalized(),
                    Content = string.Format("HutaoSync_PullConflictMsgFormat".GetLocalized(), targetSlot),
                    PrimaryButtonText = "HutaoSync_PullConflictMergeBtn".GetLocalized(),
                    SecondaryButtonText = "HutaoSync_PullConflictOverwriteBtn".GetLocalized(),
                    CloseButtonText = "HutaoSync_PullConflictCancelBtn".GetLocalized(),
                    DefaultButton = ContentDialogButton.Primary,
                    XamlRoot = RootGrid.XamlRoot
                };

                var choice = await conflictDialog.ShowAsync();
                if (choice == ContentDialogResult.Primary)
                {
                    mergeExisting = true;
                    overwriteExisting = true;
                }
                else if (choice == ContentDialogResult.Secondary)
                {
                    mergeExisting = false;
                    overwriteExisting = true;
                }
                else
                {
                    return;
                }
            }
            else
            {
                mergeExisting = false;
                overwriteExisting = false;
            }
        }

        SetBusy(true);
        try
        {
            var res = await _hutaoCloud.PullGachaToKinggodCloudAsync(
                selectedUids,
                targetSlot,
                mergeExisting,
                overwriteExisting);
            if (!res.Ok)
            {
                ShowMessage(InfoBarSeverity.Error, "HutaoSync_FailedTitle".GetLocalized(), res.Message);
                return;
            }

            ShowMessage(InfoBarSeverity.Success, "HutaoSync_SuccessTitle".GetLocalized(), res.Message);
            await RefreshKinggodArchivePickersForHutaoAsync(silent: true);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async void OnHutaoRefreshKinggodArchivesClick(object sender, RoutedEventArgs e)
    {
        if (IsBusy) return;
        if (!EnsureKinggodReadyForUiAction()) return;
        SetBusy(true);
        try
        {
            await RefreshKinggodArchivePickersForHutaoAsync(silent: false);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async void OnHutaoPushUigfArchiveSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_suppressHutaoSlotComboSync) return;
        if (KinggodUigfArchiveComboBox.SelectedItem is string slot && !string.IsNullOrWhiteSpace(slot))
        {
            await InspectKinggodUigfSlotAsync(slot, silent: true);
        }
    }

    private async void OnHutaoInspectKinggodUigfClick(object sender, RoutedEventArgs e)
    {
        if (IsBusy) return;
        if (!EnsureKinggodReadyForUiAction()) return;
        if (KinggodUigfArchiveComboBox.SelectedItem is not string slot || string.IsNullOrWhiteSpace(slot))
        {
            ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(),
                "HutaoSync_ErrSelectKinggodArchive".GetLocalized());
            return;
        }

        SetBusy(true);
        try
        {
            await InspectKinggodUigfSlotAsync(slot, silent: false);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async void OnHutaoPushGachaToHutaoClick(object sender, RoutedEventArgs e)
    {
        if (IsBusy) return;
        if (!EnsureKinggodReadyForUiAction() || !EnsureHutaoLoggedInForUiAction()) return;

        if (KinggodUigfArchiveComboBox.SelectedItem is not string slot || string.IsNullOrWhiteSpace(slot))
        {
            ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(),
                "HutaoSync_ErrSelectKinggodArchive".GetLocalized());
            return;
        }

        if (_allKinggodUigfUids.Count == 0 || !string.Equals(_lastInspectedUigfSlot, slot, StringComparison.Ordinal))
        {
            SetBusy(true);
            try
            {
                await InspectKinggodUigfSlotAsync(slot, silent: false);
            }
            finally
            {
                SetBusy(false);
            }
        }

        var selectedUids = _kinggodUigfUids
            .Where(x => x.IsSelected && !string.IsNullOrWhiteSpace(x.Uid))
            .Select(x => x.Uid)
            .ToList();

        if (selectedUids.Count == 0)
        {
            ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(),
                "HutaoSync_ErrSelectUidFirst".GetLocalized());
            return;
        }

        SetBusy(true);
        try
        {
            var res = await _hutaoCloud.PushKinggodCloudGachaToHutaoAsync(slot, selectedUids);
            if (!res.Ok)
            {
                ShowMessage(InfoBarSeverity.Error, "HutaoSync_FailedTitle".GetLocalized(), res.Message);
                return;
            }

            ShowMessage(InfoBarSeverity.Success, "HutaoSync_SuccessTitle".GetLocalized(), res.Message);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async void OnHutaoChallengeArchiveSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_suppressHutaoSlotComboSync) return;
        if (KinggodChallengeArchiveComboBox.SelectedItem is string slot && !string.IsNullOrWhiteSpace(slot))
        {
            await InspectKinggodChallengeSlotAsync(slot, silent: true);
        }
    }

    private async void OnHutaoInspectKinggodChallengeClick(object sender, RoutedEventArgs e)
    {
        if (IsBusy) return;
        if (!EnsureKinggodReadyForUiAction()) return;
        if (KinggodChallengeArchiveComboBox.SelectedItem is not string slot || string.IsNullOrWhiteSpace(slot))
        {
            ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(),
                "HutaoSync_ErrSelectKinggodArchive".GetLocalized());
            return;
        }

        SetBusy(true);
        try
        {
            await InspectKinggodChallengeSlotAsync(slot, silent: false);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async void OnHutaoPushChallengeToHutaoClick(object sender, RoutedEventArgs e)
    {
        if (IsBusy) return;
        if (!EnsureKinggodReadyForUiAction() || !EnsureHutaoLoggedInForUiAction()) return;

        if (KinggodChallengeArchiveComboBox.SelectedItem is not string slot || string.IsNullOrWhiteSpace(slot))
        {
            ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(),
                "HutaoSync_ErrSelectKinggodArchive".GetLocalized());
            return;
        }

        if (_allKinggodChallengeItems.Count == 0 ||
            !string.Equals(_lastInspectedChallengeSlot, slot, StringComparison.Ordinal))
        {
            SetBusy(true);
            try
            {
                await InspectKinggodChallengeSlotAsync(slot, silent: false);
            }
            finally
            {
                SetBusy(false);
            }
        }

        var selectedItems = _kinggodChallengeItems.Where(x => x.IsSelected).ToList();
        if (selectedItems.Count == 0)
        {
            ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(),
                "HutaoSync_ErrSelectChallengeFirst".GetLocalized());
            return;
        }

        SetBusy(true);
        try
        {
            var res = await _hutaoCloud.PushKinggodCloudChallengeToHutaoAsync(slot, selectedItems);
            if (!res.Ok)
            {
                ShowMessage(InfoBarSeverity.Error, "HutaoSync_FailedTitle".GetLocalized(), res.Message);
                return;
            }

            ShowMessage(InfoBarSeverity.Success, "HutaoSync_SuccessTitle".GetLocalized(), res.Message);
            RefreshHutaoUiState();
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async Task AutoInspectKinggodUigfIfNeededAsync()
    {
        if (_closed || !_cloudSync.IsLoggedIn || _cloudSync.IsLocked) return;
        if (KinggodUigfArchiveComboBox.SelectedItem is not string slot || string.IsNullOrWhiteSpace(slot)) return;
        if (string.Equals(slot, _lastInspectedUigfSlot, StringComparison.Ordinal) && _allKinggodUigfUids.Count > 0) return;
        await InspectKinggodUigfSlotAsync(slot, silent: true);
    }

    private async Task InspectKinggodUigfSlotAsync(string slot, bool silent)
    {
        var version = ++_uigfInspectVersion;
        if (!string.Equals(_lastInspectedUigfSlot, slot, StringComparison.Ordinal))
        {
            _allKinggodUigfUids.Clear();
            ApplyKinggodUigfRoleFilter();
        }

        var res = await _hutaoCloud.InspectKinggodCloudUigfAsync(slot);
        if (_closed || version != _uigfInspectVersion) return;

        var currentSlot = KinggodUigfArchiveComboBox.SelectedItem as string;
        if (!string.Equals(currentSlot, slot, StringComparison.Ordinal)) return;

        if (!res.Ok)
        {
            if (!silent)
            {
                ShowMessage(InfoBarSeverity.Error, "HutaoSync_FailedTitle".GetLocalized(), res.Message);
            }

            return;
        }

        _lastInspectedUigfSlot = slot;
        _allKinggodUigfUids.Clear();
        foreach (var item in res.Data ?? new List<KinggodCloudUigfUidItem>())
        {
            item.RoleTitle = ResolveUidDisplayTitle(item.Uid);
            item.IsSelected = true;
            _allKinggodUigfUids.Add(item);
        }

        ApplyKinggodUigfRoleFilter();
        if (!silent)
        {
            ShowMessage(InfoBarSeverity.Success, "HutaoSync_SuccessTitle".GetLocalized(),
                string.Format("HutaoSync_MsgKinggodUigfLoadedFormat".GetLocalized(), _allKinggodUigfUids.Count));
        }
    }

    private async Task AutoInspectKinggodChallengeIfNeededAsync()
    {
        if (_closed || !_cloudSync.IsLoggedIn || _cloudSync.IsLocked) return;
        if (KinggodChallengeArchiveComboBox.SelectedItem is not string slot || string.IsNullOrWhiteSpace(slot)) return;
        if (string.Equals(slot, _lastInspectedChallengeSlot, StringComparison.Ordinal) &&
            _allKinggodChallengeItems.Count > 0) return;
        await InspectKinggodChallengeSlotAsync(slot, silent: true);
    }

    private async Task InspectKinggodChallengeSlotAsync(string slot, bool silent)
    {
        var version = ++_challengeInspectVersion;
        if (!string.Equals(_lastInspectedChallengeSlot, slot, StringComparison.Ordinal))
        {
            _allKinggodChallengeItems.Clear();
            ApplyKinggodChallengeRoleFilter();
        }

        var res = await _hutaoCloud.InspectKinggodCloudChallengeAsync(slot);
        if (_closed || version != _challengeInspectVersion) return;

        var currentSlot = KinggodChallengeArchiveComboBox.SelectedItem as string;
        if (!string.Equals(currentSlot, slot, StringComparison.Ordinal)) return;

        if (!res.Ok)
        {
            if (!silent)
            {
                ShowMessage(InfoBarSeverity.Error, "HutaoSync_FailedTitle".GetLocalized(), res.Message);
            }

            return;
        }

        _lastInspectedChallengeSlot = slot;
        _allKinggodChallengeItems.Clear();
        foreach (var item in res.Data ?? new List<KinggodCloudChallengeItem>())
        {
            item.RoleDisplayName = ResolveUidDisplayTitle(item.Uid);
            _allKinggodChallengeItems.Add(item);
        }

        ApplyKinggodChallengeRoleFilter();
        if (!silent)
        {
            ShowMessage(InfoBarSeverity.Success, "HutaoSync_SuccessTitle".GetLocalized(),
                string.Format("HutaoSync_MsgKinggodChallengeLoadedFormat".GetLocalized(), _allKinggodChallengeItems.Count));
        }
    }

    private void InitializeHutaoPullSaveModeCombo()
    {
        if (HutaoPullSaveModeCombo == null) return;
        _suppressHutaoSaveModeSync = true;
        try
        {
            HutaoPullSaveModeCombo.Items.Clear();
            HutaoPullSaveModeCombo.Items.Add(new ComboBoxItem
            {
                Tag = "new",
                Content = "HutaoSync_PullSaveModeNew".GetLocalized()
            });
            HutaoPullSaveModeCombo.Items.Add(new ComboBoxItem
            {
                Tag = "existing",
                Content = "HutaoSync_PullSaveModeExisting".GetLocalized()
            });
            HutaoPullSaveModeCombo.SelectedIndex = 0;
        }
        finally
        {
            _suppressHutaoSaveModeSync = false;
        }

        UpdatePullSaveModeUi();
    }

    private void UpdatePullSaveModeUi()
    {
        if (HutaoPullSaveModeCombo == null || HutaoPullNewSlotPanel == null || HutaoPullExistingSlotPanel == null)
        {
            return;
        }

        var hasExisting = _kinggodUigfSlots.Count > 0;
        if (HutaoPullSaveModeCombo.Items.Count > 1 && HutaoPullSaveModeCombo.Items[1] is ComboBoxItem existingItem)
        {
            existingItem.IsEnabled = hasExisting;
        }

        if (!hasExisting && HutaoPullSaveModeCombo.SelectedIndex != 0)
        {
            _suppressHutaoSaveModeSync = true;
            try
            {
                HutaoPullSaveModeCombo.SelectedIndex = 0;
            }
            finally
            {
                _suppressHutaoSaveModeSync = false;
            }
        }

        var isExistingMode = hasExisting &&
                             (HutaoPullSaveModeCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString() == "existing";

        HutaoPullNewSlotPanel.Visibility = isExistingMode ? Visibility.Collapsed : Visibility.Visible;
        HutaoPullExistingSlotPanel.Visibility = isExistingMode ? Visibility.Visible : Visibility.Collapsed;

        if (HutaoMergeExistingCheckBox != null)
        {
            HutaoMergeExistingCheckBox.Visibility = isExistingMode ? Visibility.Visible : Visibility.Collapsed;
        }

        if (HutaoPullNoExistingHintText != null)
        {
            HutaoPullNoExistingHintText.Visibility = !isExistingMode && !hasExisting
                ? Visibility.Visible
                : Visibility.Collapsed;
        }
    }

    private void ApplyDefaultNewPullSlotName()
    {
        if (HutaoPullTargetSlotBox == null) return;
        var current = HutaoPullTargetSlotBox.Text.Trim();
        var isAutoManaged = string.IsNullOrWhiteSpace(current) ||
                            string.Equals(current, "hutao_gacha", StringComparison.Ordinal) ||
                            current.StartsWith("hutao_gacha_", StringComparison.OrdinalIgnoreCase) ||
                            current.StartsWith("uid_", StringComparison.OrdinalIgnoreCase);
        if (!isAutoManaged)
        {
            return;
        }

        var baseName = !string.IsNullOrWhiteSpace(_selectedRoleUid) ? $"uid_{_selectedRoleUid}" : "hutao_gacha";
        if (!_kinggodUigfSlots.Contains(baseName, StringComparer.OrdinalIgnoreCase))
        {
            HutaoPullTargetSlotBox.Text = baseName;
            return;
        }

        for (var i = 1; i <= 999; i++)
        {
            var candidate = $"{baseName}_{i}";
            if (!_kinggodUigfSlots.Contains(candidate, StringComparer.OrdinalIgnoreCase))
            {
                HutaoPullTargetSlotBox.Text = candidate;
                return;
            }
        }
    }
}