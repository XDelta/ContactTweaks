using FrooxEngine;
using HarmonyLib;
using SkyFrost.Base;

namespace ContactTweaks;
[HarmonyPatch(typeof(ContactsDialog), "GetOrderNumber")]
public static class ContactSortingOrderNumber {
	internal static bool Prefix(ContactItem item, ref int __result) {
		//Self on top
		if (item.Contact.IsSelfContact) {
			__result = -10;
			return false;
		}

		if (item.HasMessages) {
			__result = -9;
			return false;
		}

		//Pinned contacts
		if (item.Contact.ContactUserId != null && ContactTweaks.PinnedContacts.Value.Contains(item.Contact.ContactUserId)) {
			__result = -5;
			return false;
		}

		if (item.Contact.IsPartiallyMigrated) {
			__result = ContactTweaks.SortingMigrated.Value;
			return false;
		}

		if (item.Contact.ContactStatus == ContactStatus.Requested) {
			__result = ContactTweaks.SortingRequest.Value;
			return false;
		}

		__result = (item.Data?.CurrentStatus.OnlineStatus).GetValueOrDefault() switch {
			OnlineStatus.Sociable => ContactTweaks.SortingSociable.Value,
			OnlineStatus.Online => ContactTweaks.SortingOnline.Value,
			OnlineStatus.Away => ContactTweaks.SortingAway.Value,
			OnlineStatus.Busy => ContactTweaks.SortingBusy.Value,
			_ => ContactTweaks.SortingOffline.Value,
		};

		//check joinable
		if (item.Data?.CurrentSessionInfo != null) {
			if (item.Data.CurrentStatus.OnlineStatus == OnlineStatus.Sociable) {
				__result = ContactTweaks.SortingSociableJoinable.Value;
			} else if (item.Data.CurrentStatus.OnlineStatus == OnlineStatus.Online) {
				__result = ContactTweaks.SortingOnlineJoinable.Value;
			}
		}

		if (item.Data?.CurrentStatus.SessionType == UserSessionType.Headless) {
			__result = ContactTweaks.SortingHeadless.Value;
		}

		return false;
	}
}
	}
