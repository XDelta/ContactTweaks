using Elements.Core;

using FrooxEngine;
using FrooxEngine.UIX;

using HarmonyLib;

namespace ContactTweaks;

[HarmonyPatch(typeof(ContactsDialog), "OnAttach")]
internal class ContactSearch {
	static void Postfix(ContactsDialog __instance, SyncRef<TextField> ____searchBar) {
		TextField searchBar = ____searchBar.Target;
		UIBuilder? ui = new(searchBar.Slot.Parent);
		RadiantUI_Constants.SetupDefaultStyle(ui);

		ui.VerticalFooter(32, out var footer, out var content);
		searchBar.Slot.Parent = content.Slot;
		content.OffsetMax.Value += new float2(-4, 0);

		ui.ForceNext = footer;
		ui.Button("∅").LocalPressed += (sender, args) => {
			searchBar.Text.Content.Value = "";
			searchBar.Editor.Target.ForceEditingChangedEvent();
		};
	}
}
