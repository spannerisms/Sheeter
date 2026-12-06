namespace SheeterTests;

/// <summary>
/// Validates methods for <see cref="SnesColor"/>.
/// </summary>
[TestClass]
public class SnesColorTests {
	[TestMethod]
	public void TestIntRoundTrip() {
		var values = Common.GetTestData<ushort>(10000);

		foreach (ushort val in values) {
			SnesColor snes = new(val);
			int col = snes.ToRgb();
			SnesColor conv = SnesColor.FromRgb(col);

			Assert.AreEqual(snes, conv);
		}
	}

	[TestMethod]
	public void TestCtorValue() {
		var values = Common.GetTestData<short>(10000);

		foreach (short val in values) {
			SnesColor snes = new(val);

			Assert.AreEqual(val, snes.Value);
		}
	}

	[TestMethod]
	public void TestRedFromRgb() {
		for (int i = 0; i < 256; i++) {
			SnesColor color = SnesColor.FromRgb((byte) i, 0, 0);
			Assert.AreEqual(i / 8, color.Red);
		}
	}

	[TestMethod]
	public void TestGreenFromRgb() {
		for (int i = 0; i < 256; i++) {
			SnesColor color = SnesColor.FromRgb(0, (byte) i, 0);
			Assert.AreEqual(i / 8, color.Green);
		}
	}

	[TestMethod]
	public void TestBlueFromRgb() {
		for (int i = 0; i < 256; i++) {
			SnesColor color = SnesColor.FromRgb(0, 0, (byte) i);
			Assert.AreEqual(i / 8, color.Blue);
		}
	}

	[TestMethod]
	public void TestRedCtor() {
		for (int i = 0; i < 31; i++) {
			SnesColor color = new(i);
			Assert.AreEqual(i, color.Red);
		}
	}

	[TestMethod]
	public void TestGreenCtor() {
		for (int i = 0; i < 31; i++) {
			SnesColor color = new(i << 5);
			Assert.AreEqual(i, color.Green);
		}
	}

	[TestMethod]
	public void TestBlueCtor() {
		for (int i = 0; i < 31; i++) {
			SnesColor color = new(i << 10);
			Assert.AreEqual(i, color.Blue);
		}
	}
}
