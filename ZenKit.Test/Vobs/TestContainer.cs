using System.Collections.Generic;
using NUnit.Framework;
using ZenKit.Vobs;

namespace ZenKit.Test.Vobs;

public class TestContainer
{
	[Test]
	public void TestLoad()
	{
		var vob = new Container("./Samples/G2/VOb/oCMobContainer.zen", GameVersion.Gothic2);
		Assert.That(vob.IsLocked, Is.False);
		Assert.That(vob.Key, Is.EqualTo(""));
		Assert.That(vob.PickString, Is.EqualTo(""));
		Assert.That(vob.Contents, Is.EqualTo("ItMi_Gold:35"));
		Assert.That(vob.ItemCount, Is.EqualTo(0));
		Assert.That(vob.Items, Has.Count.EqualTo(0));
	}

	[Test]
	public void TestSetters()
	{
		var vob = new Container("./Samples/G2/VOb/oCMobContainer.zen", GameVersion.Gothic2);
		vob.IsLocked = false;
		vob.Key = "";
		vob.PickString = "";
		vob.Contents = "ItMi_Gold:35";
	}

	[Test]
	public void TestPackedItems()
	{
		var vob = new Container("./Samples/G2/VOb/oCMobContainer.zen", GameVersion.Gothic2);
		Assert.That(vob.PackedItems, Is.EqualTo(new[] { new PackedItem { Instance = "ItMi_Gold", Amount = 35 } }));

		vob.AddPackedItem(new PackedItem { Instance = "ItFo_Apple", Amount = 2 });
		vob.SetPackedItem(0, new PackedItem { Instance = "ItMi_Gold", Amount = 50 });
		Assert.That(vob.Contents, Is.EqualTo("ItMi_Gold:50,ItFo_Apple:2"));

		vob.RemovePackedItem(0);
		Assert.That(vob.PackedItemCount, Is.EqualTo(1));
		Assert.That(vob.GetPackedItem(0), Is.EqualTo(new PackedItem { Instance = "ItFo_Apple", Amount = 2 }));

		vob.ClearPackedItems();
		Assert.That(vob.Contents, Is.EqualTo(""));

		vob.PackedItems = new List<PackedItem> { new() { Instance = "ItMi_Gold", Amount = 5 } };
		Assert.That(vob.Contents, Is.EqualTo("ItMi_Gold:5"));

		vob.Contents = "ItRw_Arrow:11;ItRw_Bolt:23, ItFo_Apple,,ItMi_Gold:5";
		Assert.That(vob.Contents, Is.EqualTo("ItRw_Arrow:11,ItFo_Apple:1"));
		Assert.That(vob.ItemCount, Is.EqualTo(0));
	}
}