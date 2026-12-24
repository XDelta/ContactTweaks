using Elements.Core;

using FrooxEngine;
using FrooxEngine.UIX;

using HarmonyLib;

using ResoniteModLoader;

using SkyFrost.Base;

namespace ContactTweaks;
[HarmonyPatch(typeof(ContactsDialog), "UpdateSelectedContactUI")]
internal class ContactsDialog_UpdateSelectedContactUI {
	static void Postfix(ContactsDialog __instance) {
		if (ContactProfile.ActionsUI == null) { return; }
		//check for self and skip
		if (__instance.SelectedContact.IsSelfContact) { return; }

		string userID = __instance.SelectedContact.ContactUserId;
		if (string.IsNullOrEmpty(userID)) { ResoniteMod.Error("ContactUserId was empty"); return; }
		if (ContactTweaks.PinnedContacts.Value!.Contains(userID)) {
			//Unpin
			Button buttonlc = ContactProfile.ActionsUI.Button("ContactsTweaks.Profile.UnpinContact".AsLocaleKey());
			buttonlc.LocalPressed += delegate (IButton button, ButtonEventData data) {
				SetPinned(userID, false);
			};
		} else {
			//Pin
			Button buttonlc = ContactProfile.ActionsUI.Button("ContactsTweaks.Profile.PinContact".AsLocaleKey());
			buttonlc.LocalPressed += delegate (IButton button, ButtonEventData data) {
				SetPinned(userID, true);
			};
		}
	}

	private static void SetPinned(string userID, bool shouldPin) {
		if (shouldPin) {
			ContactTweaks.PinnedContacts.Value.Add(userID);
		} else {
			ContactTweaks.PinnedContacts.Value.Remove(userID);
		}
	}
}

[HarmonyPatch(typeof(ContactsDialog), "UpdateSelectedContact")]
internal class ContactsDialog_UpdateSelectedContact {
	static void Postfix(ContactsDialog __instance) {
		var p = ContactProfile.TopPanel;
		if (p?.Root == null) {
			ResoniteMod.Error("TopPanel or its Root is null");
			return;
		}
		var profile = __instance.SelectedContact;
		if (profile == null) {
			return;
		}
		var localUser = Engine.Current.Cloud.CurrentUser;
		UserProfile userProfile;
		string newProfileViewId = "";
		if (profile.IsSelfContact) {
			userProfile = localUser.Profile; //could probably use selectedcontact for both instead.
			newProfileViewId = localUser.Id;
		} else {
			userProfile = profile.Profile;
			newProfileViewId = profile.ContactUserId;
		}

		if (newProfileViewId == ContactProfile.currentProfileViewId) {
			ResoniteMod.Debug("Profile view probably already up to date, skipping update");
			return; // No need to update if the profile view is already up to date
		} else {
			//new data, clear previous
			p.Root.DestroyChildren();
		}
		//pronouns
		var pronouns = p.TextField("pronouns");
		pronouns.Text.Content.Value = userProfile?.Pronouns;
		pronouns.Text.NullContent.Value = "No pronouns set";

		//tagline/status
		var tagline = p.TextField("tagline");
		tagline.Text.Content.Value = userProfile?.Tagline;
		tagline.Text.NullContent.Value = "No tagline set";
		//User description
		var description = p.TextField("description");
		description.Text.Content.Value = userProfile?.Description;
		description.Text.NullContent.Value = "No description set";

		//Private notes
		var privateNotes = p.TextField("privateNotes");
		privateNotes.Text.Content.Value = ContactTweaks.ContactNotes.Value.TryGetValue(profile.ContactUserId, out var notes) ? notes : null;
		privateNotes.Text.NullContent.Value = "Add a private note, only you will see it";
		privateNotes.Editor.Target.FinishHandling.Value = TextEditor.FinishAction.NullOnWhitespace;

		//Can only edit these for your self
		if (profile.IsSelfContact) {
			pronouns.Editor.Target.LocalEditingFinished += editor => OnChanges("pronouns", pronouns.Text.Content.Value);
			tagline.Editor.Target.LocalEditingFinished += editor => OnChanges("tagline", tagline.Text.Content.Value);
			description.Editor.Target.LocalEditingFinished += editor => OnChanges("description", description.Text.Content.Value);
		}

		privateNotes.Editor.Target.LocalEditingFinished += editor => {
			if (string.IsNullOrWhiteSpace(privateNotes.Text.Content.Value)) {
				ContactTweaks.ContactNotes.Value.Remove(profile.ContactUserId);
			} else {
				ContactTweaks.ContactNotes.Value[profile.ContactUserId] = privateNotes.Text.Content.Value;
			}
			ContactTweaks.Config!.Save();
		};
		ContactProfile.currentProfileViewId = newProfileViewId;
	}

	static void OnChanges(string field, string value) {
		UserProfile profile = Engine.Current.Cloud.CurrentUser.Profile;
		//Validation is done in the cloud, if it fails validation, the value won't really be saved. Notably Pronouns has checks in place
		switch (field) {
			case "pronouns":
				profile.Pronouns = value;
				break;
			case "tagline":
				profile.Tagline = value;
				break;
			case "description":
				profile.Description = value;
				break;
		}
		ResoniteMod.Msg($"Profile updated: {profile.Tagline}, {profile.Description}");
		Engine.Current.Cloud.Profile.UpdateProfile(profile);
	}
}

[HarmonyPatch(typeof(ContactsDialog), "OnAttach")]
internal class ContactProfile {
	internal static UIBuilder TopPanel;
	internal static UIBuilder ActionsUI;
	internal static string currentProfileViewId = "";
	static void Postfix(ContactsDialog __instance, SyncRef<Slot> ____sessionsRoot, UIBuilder ___sessionsUi, UIBuilder ___actionsUi) {
		var imageSlot = ___sessionsUi.Root.Parent.Parent;
		UIBuilder topPanel = new(imageSlot);
		RadiantUI_Constants.SetupDefaultStyle(topPanel);
		topPanel.VerticalLayout(5);
		TopPanel = topPanel;// save this since we will want to update it.
		TopPanel.Root.OrderOffset = -1;
		ActionsUI = ___actionsUi;
	}
}
