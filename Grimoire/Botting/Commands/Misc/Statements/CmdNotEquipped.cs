using Grimoire.Game;
using Grimoire.Game.Data;
using System;
using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Misc.Statements
{
    public class CmdNotEquipped : StatementCommand, IBotCommand
    {
        public CmdNotEquipped()
        {
            Tag = "Item";
            Text = "Is not equipped";
        }

        public Task Execute(IBotEngine instance)
        {
            var itemName = instance.ResolveVars(Value1);
            var items = Player.Inventory.Items;
            bool itemfound;

            if (int.TryParse(itemName, out int id))
                itemfound = items.Find(i => i.Id == id && i.IsEquipped)?.IsEquipped ?? false;
            else if (Enum.TryParse<InventoryItem.forgeID>(itemName, ignoreCase: true, out var forge))
                itemfound = items.Find(i => i.ForgeEnhancement == forge && i.IsEquipped)?.IsEquipped ?? false;
            else
                itemfound = items.Find(i => i.IsEquipped && i.Name.EqualsIgnoreCase(itemName))?.IsEquipped ?? false;
            
            //if (items.Find((InventoryItem x) =>
            //        x.Name.EqualsIgnoreCase(itemName))
            //    ?.IsEquipped ?? false)

            if (itemfound)
            {
                instance.Index++;
            }
            return Task.FromResult<object>(null);
        }

        public override string ToString()
        {
            return "Item is not equipped: " + Value1;
        }
    }
}