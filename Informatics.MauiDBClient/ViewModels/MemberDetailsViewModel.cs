using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using Informatics.MauiDBClient.Interfaces;
using Informatics.MauiDBClient.Models;
using Microsoft.Maui.Controls;
using System.Text.RegularExpressions;

namespace Informatics.MauiDBClient.ViewModels;

public partial class MemberDetailsViewModel : BaseViewModel
{
    private readonly IMemberService _memberService;

    public MemberDetailsViewModel(IMemberService memberService)
    {
        _memberService = memberService;
        Title = "Member";

        SaveMemberCommand = new AsyncRelayCommand(SaveMemberAsync);
        DeleteMemberCommand = new AsyncRelayCommand(DeleteMemberAsync);
    }

    private Member _editableMember = new();
    public Member EditableMember
    {
        get => _editableMember;
        set => SetProperty(ref _editableMember, value);
    }

    public IAsyncRelayCommand SaveMemberCommand { get; }
    public IAsyncRelayCommand DeleteMemberCommand { get; }

    public async Task LoadMemberAsync(string memberNo)
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;

            EditableMember = string.IsNullOrWhiteSpace(memberNo)
                ? new Member()
                : await _memberService.GetMemberByNoAsync(memberNo)
                  ?? new Member { MemberNo = memberNo };

            Title = string.IsNullOrWhiteSpace(EditableMember.FullName) ? "Member" : EditableMember.FullName;
            OnPropertyChanged(nameof(Title));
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

    private async Task SaveMemberAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;

            if (string.IsNullOrWhiteSpace(EditableMember.MemberNo))
            {
                await Shell.Current.DisplayAlert("Fel", "Member No får inte vara tomt.", "OK");
                return;
            }
            if (!Regex.IsMatch(EditableMember.MemberNo, @"^M[0-9]{3}$"))
            {
                await Shell.Current.DisplayAlert("Fel", "Member No måste vara i formatet M följt av 3 siffror, t.ex. M123.", "OK");
                return;
            }
            if (string.IsNullOrWhiteSpace(EditableMember.FullName))
            {
                await Shell.Current.DisplayAlert("Fel", "Full Name får inte vara tomt.", "OK");
                return;
            }
            if (!Regex.IsMatch(EditableMember.FullName, @"^[A-Za-zÅÄÖåäö ]+$"))
            {
                await Shell.Current.DisplayAlert("Fel", "Full Name får bara innehålla bokstäver och mellanslag.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(EditableMember.Email))
            {
                await Shell.Current.DisplayAlert("Fel", "Email får inte vara tomt.", "OK");
                return;
            }
            try
            {
                var emailCheck = new System.Net.Mail.MailAddress(EditableMember.Email);
            }
            catch
            {
                await Shell.Current.DisplayAlert("Fel", "Ogiltig e-postadress.", "OK");
                return;
            }

            await _memberService.SaveMemberAsync(EditableMember);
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


    private async Task DeleteMemberAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;

            if (string.IsNullOrWhiteSpace(EditableMember?.MemberNo))
            {
                await Shell.Current.DisplayAlert("Fel", "Kan inte radera osparad medlem.", "OK");
                return;
            }

            var confirm = await Shell.Current.DisplayAlert(
                "Radera",
                $"Vill du radera {EditableMember.FullName}?",
                "Ja", "Nej");

            if (!confirm) return;

            var deleted = await _memberService.DeleteMemberByNoAsync(EditableMember.MemberNo);
            if (!deleted)
            {
                await Shell.Current.DisplayAlert("Fel", "Medlem hittades inte.", "OK");
                return;
            }

            await Shell.Current.DisplayAlert("Klart", "Medlem raderad.", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Fel vid radering", ex.Message, "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }
}



