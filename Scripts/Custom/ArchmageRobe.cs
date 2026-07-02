using System;
using Server;

namespace Server.Items
{
	// Cap'lere vurulmus mage robe'u. Clothing oldugu icin meditation'i ENGELLEMEZ.
	// Blessed -> olunce dusmez. Rengi degistirmek icin: [set Hue <0-3000> -> robe'a tikla.
	public class KralMageRobe : Robe
	{
		[Constructable]
		public KralMageRobe()
		{
			Name = "Kral Mage Robe";
			Hue = 1266;                       // [set Hue ile degistir: 1175=siyah, 2213=altin, 1167=mor, 1281=acik mavi
			LootType = LootType.Blessed;

			// --- Mage property'leri (shard cap'leri) ---
			Attributes.SpellDamage    = 300;  // SDI cap (PvM)
			Attributes.CastSpeed      = 2;    // Faster Casting cap
			Attributes.CastRecovery   = 6;    // Faster Cast Recovery cap
			Attributes.LowerManaCost  = 90;   // LMC cap
			Attributes.LowerRegCost   = 100;  // LRC cap (reagent yok)
			Attributes.RegenMana      = 18;   // mana regen ekipman cap
			Attributes.RegenHits      = 18;
			Attributes.RegenStam      = 24;
			Attributes.BonusInt       = 20;
			Attributes.BonusMana      = 50;

			// --- Dirençler ---
			Resistances.Physical = 15;
			Resistances.Fire     = 15;
			Resistances.Cold     = 15;
			Resistances.Poison   = 15;
			Resistances.Energy   = 15;

			// --- Skill bonusları ---
			SkillBonuses.SetValues( 0, SkillName.Magery,     20.0 );
			SkillBonuses.SetValues( 1, SkillName.EvalInt,    20.0 );
			SkillBonuses.SetValues( 2, SkillName.Meditation, 20.0 );
		}

		public KralMageRobe( Serial serial ) : base( serial )
		{
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int) 0 );
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();
		}
	}
}
