namespace SheeterTests;

/// <summary>
/// Validates converting from one format to another produces the same results
/// as using an indexed tile middle man.
/// </summary>
[TestClass]
public class ReformatTests {
	[TestMethod]
	public void TestNesToSnes() {
		var tiles = Nes2bppTile.CreateSpanFromBytes(Common.TestData, 0, 20000);

		Snes2bppTile testDirect = new();
		Snes2bppTile testLong = new();
		IndexedTile temp = new();

		foreach (ref readonly var tile in tiles) {
			tile.ConvertToSnes2bpp(ref testDirect);
			tile.ToIndexedTile(ref temp);
			temp.ConvertTo(ref testLong);

			Assert.AreSequenceEqual<byte>(testLong, testDirect);
		}
	}

	[TestMethod]
	public void TestNesToSnesVariants() {
		Common.RequiresVector128();

		var tiles = Nes2bppTile.CreateSpanFromBytes(Common.TestData, 0, 20000);

		Snes2bppTile testScalar = new();
		Snes2bppTile testVector = new();

		foreach (ref readonly var tile in tiles) {
			ConvertScalar(tile, ref testScalar);
			ConvertVector(tile, ref testVector);

			Assert.AreSequenceEqual<byte>(testVector, testScalar);
		}

		[UnsafeAccessor(UnsafeAccessorKind.Method, Name = "ConvertToSnesScalar")]
		extern static void ConvertScalar(in Nes2bppTile tile, ref Snes2bppTile dest);

		[UnsafeAccessor(UnsafeAccessorKind.Method, Name = "ConvertToSnesVector128")]
		extern static void ConvertVector(in Nes2bppTile tile, ref Snes2bppTile dest);
	}

	[TestMethod]
	public void TestSnesToNes() {
		var tiles = Snes2bppTile.CreateSpanFromBytes(Common.TestData, 0, 20000);

		Nes2bppTile testDirect = new();
		Nes2bppTile testLong = new();
		IndexedTile temp = new();

		foreach (ref readonly var tile in tiles) {
			tile.ConvertToNes2bpp(ref testDirect);
			tile.ToIndexedTile(ref temp);
			temp.ConvertTo(ref testLong);

			Assert.AreSequenceEqual<byte>(testLong, testDirect);
		}
	}

	[TestMethod]
	public void TestSnesToNesVariants() {
		Common.RequiresVector128();

		var tiles = Snes2bppTile.CreateSpanFromBytes(Common.TestData, 0, 20000);

		Nes2bppTile testScalar = new();
		Nes2bppTile testVector = new();

		foreach (ref readonly var tile in tiles) {
			ConvertScalar(tile, ref testScalar);
			ConvertVector(tile, ref testVector);

			Assert.AreSequenceEqual<byte>(testVector, testScalar);
		}

		[UnsafeAccessor(UnsafeAccessorKind.Method, Name = "ConvertToNesScalar")]
		extern static void ConvertScalar(in Snes2bppTile tile, ref Nes2bppTile dest);

		[UnsafeAccessor(UnsafeAccessorKind.Method, Name = "ConvertToNesVector128")]
		extern static void ConvertVector(in Snes2bppTile tile, ref Nes2bppTile dest);
	}
}
