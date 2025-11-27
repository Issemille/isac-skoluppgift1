using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using Informatics.MauiDBClient.Interfaces;
using Informatics.MauiDBClient.Models;
using Informatics.MauiDBClient.Pages;
using Microsoft.Maui.Controls;
using System.Text.RegularExpressions;

namespace Informatics.MauiDBClient.ViewModels;

public partial class MemberViewModel : BaseViewModel
{
    private readonly IMemberService _memberService;

    public ObservableCollection<Member> Members { get; } = new();

    public Member NewMember { get; set; } = new();

    public MemberViewModel(IMemberService memberService)
    {
        _memberService = memberService;

        Title = "Members";

        RefreshCommand = new AsyncRelayCommand(LoadMembersAsync);
        OpenMemberDetailsCommand = new RelayCommand<string>(OpenMemberDetails);
        OpenAddMemberCommand = new RelayCommand(OpenAddMember);

        SaveMemberCommand = new AsyncRelayCommand(SaveMemberAsync);
        GoBackCommand = new AsyncRelayCommand(GoBackAsync);
    }

    public IAsyncRelayCommand RefreshCommand { get; }
    public IRelayCommand<string> OpenMemberDetailsCommand { get; }
    public IRelayCommand OpenAddMemberCommand { get; }
    public IAsyncRelayCommand SaveMemberCommand { get; }
    public IAsyncRelayCommand GoBackCommand { get; }

    public async Task LoadMembersAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            var members = await _memberService.GetMembersAsync();
            Members.Clear();
            foreach (var member in members)
                Members.Add(member);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Fel vid hämtning", ex.Message, "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async void OpenAddMember()
    {
        NewMember = new Member();
        await Shell.Current.GoToAsync(nameof(AddMemberPage));
    }

    private async Task SaveMemberAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;

            if (string.IsNullOrWhiteSpace(NewMember.MemberNo))
            {
                await Shell.Current.DisplayAlert("Fel", "Member No får inte vara tomt.", "OK");
                return;
            }
            if (!Regex.IsMatch(NewMember.MemberNo, @"^M[0-9]{3}$"))
            {
                await Shell.Current.DisplayAlert("Fel", "Member No måste vara i formatet M följt av 3 siffror, t.ex. M123.", "OK");
                return;
            }
            if (string.IsNullOrWhiteSpace(NewMember.FullName))
            {
                await Shell.Current.DisplayAlert("Fel", "Full Name får inte vara tomt.", "OK");
                return;
            }
            if (!Regex.IsMatch(NewMember.FullName, @"^[A-Za-zÅÄÖåäö ]+$"))
            {
                await Shell.Current.DisplayAlert("Fel", "Full Name får bara innehålla bokstäver och mellanslag.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(NewMember.Email))
            {
                await Shell.Current.DisplayAlert("Fel", "Email får inte vara tomt.", "OK");
                return;
            }
            try
            {
                var emailCheck = new System.Net.Mail.MailAddress(NewMember.Email);
            }
            catch
            {
                await Shell.Current.DisplayAlert("Fel", "Ogiltig e-postadress.", "OK");
                return;
            }

            await _memberService.SaveMemberAsync(NewMember);
            await Shell.Current.DisplayAlert("Klart", "Medlem sparad.", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Fel vid sparande", ex.Message, "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task GoBackAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void OpenMemberDetails(string memberNo)
    {
        if (string.IsNullOrWhiteSpace(memberNo))
            return;

        await Shell.Current.GoToAsync($"{nameof(MemberDetailsPage)}?memberNo={Uri.EscapeDataString(memberNo)}");
    }
}






