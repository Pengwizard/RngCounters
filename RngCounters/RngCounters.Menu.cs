using Modding;
using System.Collections.Generic;

namespace RngCounters
{
    public partial class RngCountersMod : IMenuMod
    {
        public bool ToggleButtonInsideMenu => false;

        public List<IMenuMod.MenuEntry> GetMenuData(IMenuMod.MenuEntry? toggleButtonEntry)
        {
            List<IMenuMod.MenuEntry> entries = new List<IMenuMod.MenuEntry>();

            entries.Add(new IMenuMod.MenuEntry
            {
                Name = "Enabled",
                Description = "Toggles whether or not to show a counter",
                Values = new string[] { "True", "False" },
                Saver = (i) => GS.Enabled = i == 0,
                Loader = () => GS.Enabled ? 0 : 1
            });
            entries.Add(new IMenuMod.MenuEntry
            {
                Name = "Use Gradient",
                Description = "If set, changes the text from green to red progressively",
                Values = new string[] { "Plain White", "Color Gradient" },
                Saver = (i) => GS.ColorGradient = i != 0,
                Loader = () => GS.ColorGradient ? 1 : 0
            });
            entries.Add(new IMenuMod.MenuEntry
            {
                Name = "Text Anchoring",
                Description = "Can either have the text be anchored to the center of the arena, or bottom-right of screen",
                Values = new string[] { "Arena Anchor", "UI Bottom Right" },
                Saver = (i) => GS.ArchorToArena = i == 0,
                Loader = () => GS.ArchorToArena ? 0 : 1
            });
            entries.Add(new IMenuMod.MenuEntry
            {
                Name = "Good RNG message",
                Description = "If set, when the boss is defeated, pops up a message when you had good RNG",
                Values = new string[] { "True", "False" },
                Saver = (i) => GS.GoodRNGMessage = i == 0,
                Loader = () => GS.GoodRNGMessage ? 0 : 1
            });
            return entries;
        }
    }
}
