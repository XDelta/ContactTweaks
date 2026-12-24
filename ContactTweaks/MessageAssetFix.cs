using FrooxEngine;
using HarmonyLib;
using SkyFrost.Base;

namespace ContactTweaks;

[HarmonyPatch(typeof(ContactsDialog), "SpawnMessageItem")]
internal sealed class ContactsDialog_SpawnMessageItem {
	public static void Prefix(Record record) {
		if (record.AssetURI.StartsWith("neosdb") || record.AssetURI.StartsWith("everdb")) {
			record.AssetURI = $"{Engine.Current.PlatformProfile.DBScheme}{record.AssetURI[6..]}";
		}
	}
}
