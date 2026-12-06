namespace SheeterTests;

/// <summary>
/// Validates methods for <see cref="TilemapTile"/>.
/// </summary>
[TestClass]
public class TilemapTileTests {
	[TestMethod]
	public void TestIdentityFull() {
		var tiles = Common.GetTestData<TilemapTile>(10000);

		foreach (TilemapTile tileA in tiles) {
			TilemapTile tileB = new(tileA.Name, tileA.Palette, tileA.Priority, tileA.Flip);
			Assert.AreEqual(tileA, tileB);
		}
	}

	[TestMethod]
	public void TestCtorPalettePriority() {
		var tiles = Common.GetTestData<TilemapTile>(10000);

		foreach (TilemapTile tileA in tiles) {
			TilemapTile tileB = new(tileA.Name, tileA.Palette, tileA.Priority);

			Assert.AreEqual(TileFlip.None, tileB.Flip);

			// other properties identical
			Assert.AreEqual(tileA.Name, tileB.Name);
			Assert.AreEqual(tileA.Priority, tileB.Priority);
			Assert.AreEqual(tileA.Palette, tileB.Palette);
		}
	}

	[TestMethod]
	public void TestCtorPaletteFlip() {
		var tiles = Common.GetTestData<TilemapTile>(10000);

		foreach (TilemapTile tileA in tiles) {
			TilemapTile tileB = new(tileA.Name, tileA.Palette, tileA.Flip);

			Assert.IsFalse(tileB.Priority);

			// other properties identical
			Assert.AreEqual(tileA.Name, tileB.Name);
			Assert.AreEqual(tileA.Palette, tileB.Palette);
			Assert.AreEqual(tileA.Flip, tileB.Flip);
		}
	}

	[TestMethod]
	public void TestCtorPalette() {
		var tiles = Common.GetTestData<TilemapTile>(10000);

		foreach (TilemapTile tileA in tiles) {
			TilemapTile tileB = new(tileA.Name, tileA.Palette);

			Assert.AreEqual(TileFlip.None, tileB.Flip);
			Assert.IsFalse(tileB.Priority);

			// other properties identical
			Assert.AreEqual(tileA.Name, tileB.Name);
			Assert.AreEqual(tileA.Palette, tileB.Palette);
		}
	}

	[TestMethod]
	public void TestNameGet() {
		var shorts = Common.GetTestData<ushort>(10000);

		foreach (ushort val in shorts) {
			TilemapTile tile = new(val);
			Assert.AreEqual(val & 0x3FF, tile.Name);
		}
	}

	[TestMethod]
	public void TestPriorityGet() {
		var shorts = Common.GetTestData<ushort>(10000);

		foreach (ushort val in shorts) {
			TilemapTile tile = new(val);
			Assert.AreEqual(val.BitIsSet(13), tile.Priority);
		}
	}

	[TestMethod]
	public void TestPaletteGet() {
		var shorts = Common.GetTestData<ushort>(10000);

		foreach (ushort val in shorts) {
			TilemapTile tile = new(val);
			Assert.AreEqual((val >> 10) & 0x7, tile.Palette);
		}
	}

	[TestMethod]
	public void TestHFlipGet() {
		var shorts = Common.GetTestData<ushort>(10000);

		foreach (ushort val in shorts) {
			TilemapTile tile = new(val);
			Assert.AreEqual(val.BitIsSet(14), tile.Flip.HasFlag(TileFlip.HFlip));
		}
	}

	[TestMethod]
	public void TestVFlipGet() {
		var shorts = Common.GetTestData<ushort>(10000);

		foreach (ushort val in shorts) {
			TilemapTile tile = new(val);
			Assert.AreEqual(val.BitIsSet(15), tile.Flip.HasFlag(TileFlip.VFlip));
		}
	}

	[TestMethod]
	public void TestNameSet() {
		var shorts = Common.GetTestData<ushort>(100);
		var names = Common.GetDifferentData<ushort>(250);

		foreach (ushort val in shorts) {
			foreach (ushort name in names) {
				TilemapTile tileA = new(val);

				TilemapTile tileB = tileA with {
					Name = name
				};

				Assert.AreEqual(name, tileB.Name);

				// other properties must not change
				Assert.AreEqual(tileA.Flip, tileB.Flip);
				Assert.AreEqual(tileA.Priority, tileB.Priority);
				Assert.AreEqual(tileA.Palette, tileB.Palette);
			}
		}
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void TestPrioritySet(bool value) {
		var shorts = Common.GetTestData<ushort>(1000);

		foreach (ushort val in shorts) {
			TilemapTile tileA = new(val);

			TilemapTile tileB = tileA with {
				Priority = value
			};

			Assert.AreEqual(value, tileB.Priority);

			// other properties must not change
			Assert.AreEqual(tileA.Name, tileB.Name);
			Assert.AreEqual(tileA.Flip, tileB.Flip);
			Assert.AreEqual(tileA.Palette, tileB.Palette);
		}
	}

	[TestMethod]
	public void TestPaletteSet() {
		var shorts = Common.GetTestData<ushort>(10000);

		foreach (ushort val in shorts) {
			TilemapTile tile = new(val);
			Assert.AreEqual((val >> 10) & 0x7, tile.Palette);
		}
	}

	[TestMethod]
	[DataRow(TileFlip.None)]
	[DataRow(TileFlip.HFlip)]
	[DataRow(TileFlip.VFlip)]
	[DataRow(TileFlip.VHFlip)]
	[DataRow((TileFlip) 0x1010)] // invalid value tests
	[DataRow((TileFlip) 0xFFFF)]
	public void TestFlipSet(TileFlip value) {
		var shorts = Common.GetTestData<ushort>(10000);

		bool hasHFlip = value.HasFlag(TileFlip.HFlip);
		bool hasVFlip = value.HasFlag(TileFlip.VFlip);

		foreach (ushort val in shorts) {
			TilemapTile tileA = new(val);

			TilemapTile tileB = tileA with {
				Flip = value
			};

			Assert.AreEqual(hasHFlip, tileB.Flip.HasFlag(TileFlip.HFlip));
			Assert.AreEqual(hasVFlip, tileB.Flip.HasFlag(TileFlip.VFlip));

			// other properties must not change
			Assert.AreEqual(tileA.Name, tileB.Name);
			Assert.AreEqual(tileA.Priority, tileB.Priority);
			Assert.AreEqual(tileA.Palette, tileB.Palette);
		}
	}
}
