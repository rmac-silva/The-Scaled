using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using TheScaled.TheScaledCode.Cards;

namespace TheScaled.TheScaledCode.Afflictions
{
    public class Muddied : AfflictionModel, ICustomModel
    {

        public override bool IsStackable => true;
        public override bool CanAfflictUnplayableCards => false;
        public override bool HasExtraCardText => true;
        private const int MUD_CARDS = 1;
    }
}
