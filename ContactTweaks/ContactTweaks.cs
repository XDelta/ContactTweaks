using HarmonyLib;

using ResoniteModLoader;


namespace ContactTweaks;
public class ContactTweaks : ResoniteMod {
	internal const string VERSION_CONSTANT = "0.1.0";
	public override string Name => "ContactTweaks";
	public override string Author => "Delta";
	public override string Version => VERSION_CONSTANT;
	public override string Link => "https://github.com/XDelta/ContactTweaks";

	[AutoRegisterConfigKey]
	internal static ModConfigurationKey<int> SortingSociableJoinable = new("SortingSociableJoinable", "SortingSociableJoinable", () => 0);

	[AutoRegisterConfigKey]
	internal static ModConfigurationKey<int> SortingOnlineJoinable = new("SortingOnlineJoinable", "SortingOnlineJoinable", () => 1);

	[AutoRegisterConfigKey]
	internal static ModConfigurationKey<int> SortingSociable = new("SortingSociable", "SortingSociable", () => 0);

	[AutoRegisterConfigKey]
	internal static ModConfigurationKey<int> SortingOnline = new("SortingOnline", "SortingOnline", () => 1);

	[AutoRegisterConfigKey]
	internal static ModConfigurationKey<int> SortingRequest = new("SortingRequest", "SortingRequest", () => 2);

	[AutoRegisterConfigKey]
	internal static ModConfigurationKey<int> SortingAway = new("SortingAway", "SortingAway", () => 3);

	[AutoRegisterConfigKey]
	internal static ModConfigurationKey<int> SortingBusy = new("SortingBusy", "SortingBusy", () => 4);

	[AutoRegisterConfigKey]
	internal static ModConfigurationKey<int> SortingHeadless = new("SortingHeadless", "SortingHeadless", () => 5);

	[AutoRegisterConfigKey]
	internal static ModConfigurationKey<int> SortingOffline = new("SortingOffline", "SortingOffline", () => 6);

	//dunno if these still exist?
	[AutoRegisterConfigKey]
	internal static ModConfigurationKey<int> SortingMigrated = new("SortingMigrated", "SortingMigrated", () => 10);

	[AutoRegisterConfigKey]
	internal static ModConfigurationKey<List<string>> PinnedContacts = new("PinnedContacts", "PinnedContacts", () => [], internalAccessOnly: true);
	

	//kv userID, notes
	[AutoRegisterConfigKey]
	internal static ModConfigurationKey<Dictionary<string,string>> ContactNotes = new("ContactNotes", "ContactNotes", () => [], internalAccessOnly: true);

	internal static ModConfiguration? Config;

	public override void OnEngineInit() {
		Harmony harmony = new("net.deltawolf.ContactTweaks");
		harmony.PatchAll();
		Config = GetConfiguration();
	}
	//TODO: Add sorting, sort 'pinned' to top regardless
}
