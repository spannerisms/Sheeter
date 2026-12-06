global using System.Runtime.CompilerServices;

global using Sheeter;
global using Sheeter.Nes;
global using Sheeter.Snes;

using System.Runtime.Intrinsics;

[assembly: Parallelize(Scope = ExecutionScope.MethodLevel)]

namespace SheeterTests;

static class Common {
	internal static ReadOnlySpan<byte> TestData => _testData;
	internal static ReadOnlySpan<byte> MoreData => _moreData;

	internal static IndexedBitmap GetTestIndexedImage(int w, int h) {
		IndexedBitmap ret = new(w, h);
		new Random().NextBytes(ret.GetPixelSpan());
		return ret;
	}

	internal static ReadOnlySpan<T> GetTestData<T>(int count) where T : unmanaged {
		return System.Runtime.InteropServices.MemoryMarshal.Cast<byte, T>(TestData.Slice(0, Unsafe.SizeOf<T>() * count));
	}

	internal static ReadOnlySpan<T> GetDifferentData<T>(int count) where T : unmanaged {
		return System.Runtime.InteropServices.MemoryMarshal.Cast<byte, T>(MoreData.Slice(0, Unsafe.SizeOf<T>() * count));
	}

	private static readonly byte[] _testData = GC.AllocateUninitializedArray<byte>(0x1000000, true);
	private static readonly byte[] _moreData = GC.AllocateUninitializedArray<byte>(0x1000000, true);

	internal static void RequiresVector128() {
		if (!Vector128.IsHardwareAccelerated) {
			Assert.Inconclusive("This test covers SIMD methods, but Vector128 is not supported.");
		}
	}

	static Common() {
		new Random().NextBytes(_testData);
	}

	extension(ushort val) {
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool BitIsSet(int i) {
			return ((1 << i) & val) is not 0;
		}
	}
}
