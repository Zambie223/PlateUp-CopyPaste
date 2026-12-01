# Changelog

## 0.3.0 (2026-12-01)

- **New setting, Lock by day** (`lock_during_day`, off by default): during the day, rotating grabbers can't be turned, smart grabbers keep their filter when a different item is put on them, and switchable providers can't be switched. Practice mode isn't affected. Online, only the host's setting counts.
- **Fixed:** copy and paste worked during the day for a player who had held ping, even though that doesn't give a crane during the day.
- **Mod List:** the "Enabled" option is now called "Copy and paste", since it doesn't cover Lock by day. The setting itself is unchanged.

## 0.2.1 (2026-11-25, pre-release)

- **Fixed:** pasting "no filter" onto a smart grabber that had a filter caused an error in the game, and the grabber could keep showing the old item.
- **Fixed:** a paste preview for an item this machine doesn't have (from a mod only the host runs) left stray objects behind.

## 0.2.0 (2026-11-25, pre-release)

- **Popups and previews for online players:** each player who has the mod now sees their own "Copied" / "Pasted" popups and paste previews. Before, they only showed on the host's screen. The host needs this version too. Players without the mod are unaffected.
- **Popup and preview settings** are now each player's own choice. `enabled` and the hold time are still the host's.
- **Harmony** (Steam Workshop) is now required.

## 0.1.0 (2026-11-20)

- First version.
- **Where:** at night, in Advanced Build Mode (the crane).
- **Copy:** hold the ready-up button (K / Y) with the crane over an appliance.
- **Paste:** tap it over another appliance of the same type.
- **Supported settings:** rotating grabber direction, smart grabber filter, and the selected item on providers that switch what they provide. Night-time changes are kept when the day starts.
- **Clipboards:** one per player, with one slot per appliance type.
- **Feedback on the host's screen:** "Copied" / "Pasted" popups, and a preview of what a paste would change.
- **Online:** only the host needs the mod.
- **Settings:** `CopyPaste.cfg` holds the on/off switch, the hold time, and the popup and preview switches. They can also be changed in-game through Mod List 0.2.0+.
