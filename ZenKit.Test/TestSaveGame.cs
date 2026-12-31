using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using ZenKit.Vobs;

namespace ZenKit.Test;

public class TestSaveGame
{
	[OneTimeSetUp]
	public void SetUp()
	{
		Logger.Set(LogLevel.Trace,
			(level, name, message) =>
				Console.WriteLine(new DateTime() + " [ZenKit] (" + level + ") > " + name + ": " + message));
	}

	[Test]
	public void TestLoadG1()
	{
		var sav = new SaveGame(GameVersion.Gothic1);
		sav.Load("./Samples/G1/Save");

		var meta = sav.Metadata;
		Assert.That(meta.Title, Is.EqualTo("sds"));
		Assert.That(meta.World, Is.EqualTo("WORLD"));
		Assert.That(meta.TimeDay, Is.EqualTo(0));
		Assert.That(meta.TimeHour, Is.EqualTo(8));
		Assert.That(meta.TimeMinute, Is.EqualTo(6));
		Assert.That(meta.SaveDate, Is.EqualTo("24.12.2022 - 21:36"));
		Assert.That(meta.VersionMajor, Is.EqualTo(1));
		Assert.That(meta.VersionMinor, Is.EqualTo(87));
		Assert.That(meta.PlayTime.TotalSeconds, Is.EqualTo(49));

		var state = sav.State;
		Assert.That(state.Day, Is.EqualTo(0));
		Assert.That(state.Hour, Is.EqualTo(8));
		Assert.That(state.Minute, Is.EqualTo(6));

		// Try to parse the world data.
		var wld = sav.LoadWorld();
	}
	
	[Test]
	public void TestLoadG2()
	{
		var sav = new SaveGame(GameVersion.Gothic2);
		sav.Load("./Samples/G2/Save");

		var meta = sav.Metadata;
		Assert.That(meta.Title, Is.EqualTo("uwuowo"));
		Assert.That(meta.World, Is.EqualTo("NEWWORLD"));
		Assert.That(meta.TimeDay, Is.EqualTo(0));
		Assert.That(meta.TimeHour, Is.EqualTo(12));
		Assert.That(meta.TimeMinute, Is.EqualTo(28));
		Assert.That(meta.SaveDate, Is.EqualTo("28.12.2022 - 18:26"));
		Assert.That(meta.VersionMajor, Is.EqualTo(2));
		Assert.That(meta.VersionMinor, Is.EqualTo(6));
		Assert.That(meta.PlayTime.TotalSeconds, Is.EqualTo(1277));
		Assert.That(meta.VersionPoint, Is.EqualTo(0));
		Assert.That(meta.VersionInt, Is.EqualTo(0));
		Assert.That(meta.VersionAppName, Is.EqualTo("Gothic II - 2.6 (fix)"));

		var state = sav.State;
		Assert.That(state.Day, Is.EqualTo(0));
		Assert.That(state.Hour, Is.EqualTo(12));
		Assert.That(state.Minute, Is.EqualTo(28));

		// Try to parse the world data.
		var wld = sav.LoadWorld();
	}

	[Test]
	public void TestPackedItems()
	{
		var sav = new SaveGame(GameVersion.Gothic2);
		sav.Load("./Samples/G2/Save");
		var npc = sav.LoadWorld()!.Npcs.Find(npc => npc.NpcInstance == "PAL_232_RITTER")!;

		Assert.That(npc.GetPackedItemCount(0), Is.EqualTo(5));
		Assert.That(npc.GetPackedItem(0, 1), Is.EqualTo(new PackedItem { Instance = "ITMI_GOLD", Amount = 46 }));
		Assert.That(npc.GetPackedItemCount(1), Is.EqualTo(0));
		Assert.That(npc.GetPacked(0),
			Is.EqualTo("ITPL_HEALTH_HERB_03:1,ITMI_GOLD:46,ITMI_PITCH:1,ITMI_ROCKCRYSTAL:1,ITMI_SILVERRING:1"));

		npc.SetPackedItem(0, 1, new PackedItem { Instance = "ITMI_GOLD", Amount = 50 });
		npc.RemovePackedItem(0, 0);
		npc.AddPackedItem(0, new PackedItem { Instance = "ITFO_BEER", Amount = 2 });
		Assert.That(npc.Packed[0],
			Is.EqualTo("ITMI_GOLD:50,ITMI_PITCH:1,ITMI_ROCKCRYSTAL:1,ITMI_SILVERRING:1,ITFO_BEER:2"));

		npc.ClearPackedItems(0);
		Assert.That(npc.GetPacked(0), Is.EqualTo(""));

		npc.SetPacked(3, "ITFO_STEW,,ITFO_BEER:3,");
		Assert.That(npc.GetPacked(3), Is.EqualTo("ITFO_STEW:1,ITFO_BEER:3"));
	}

	[Test]
	public void TestEmptyTalents()
	{
		var nullArgumentErrors = 0;
		Logger.Set(LogLevel.Error, (_, _, message) =>
		{
			if (message.Contains("NULL argument")) nullArgumentErrors++;
		});

		try
		{
			var sav = new SaveGame(GameVersion.Gothic2);
			sav.Load("./Samples/G2/Save");
			var npcs = sav.LoadWorld()!.Npcs;

			// The sample contains NPCs with empty (`%`) talent objects.
			Assert.That(npcs.Exists(npc => npc.TalentCount > npc.Talents.Count), Is.True);

			foreach (var talent in npcs.SelectMany(npc => npc.Talents))
			{
				_ = talent.Type + talent.Value + talent.Skill;
			}

			Assert.That(nullArgumentErrors, Is.EqualTo(0));
		}
		finally
		{
			SetUp();
		}
	}

	[Test]
	public void TestNpcSlotsAndNews()
	{
		var sav = new SaveGame(GameVersion.Gothic2);
		sav.Load("./Samples/G2/Save");
		var npcs = sav.LoadWorld()!.Npcs;

		// Slots and news are counted on their own, not by the item count.
		Assert.That(npcs.Exists(npc => npc.SlotCount != npc.ItemCount), Is.True);
		foreach (var npc in npcs)
		{
			Assert.That(npc.Slots, Has.Count.EqualTo(npc.SlotCount));
			Assert.That(npc.News, Has.Count.EqualTo(npc.NewsCount));
		}
	}

	[Test]
	public void TestNonexistentWorld()
	{
		var sav = new SaveGame(GameVersion.Gothic1);
		Assert.That(sav.LoadWorld("WORLD.ZEN"), Is.Null);
	}
}