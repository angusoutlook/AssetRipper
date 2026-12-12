using System.Buffers.Binary;
using System.Runtime.InteropServices;

namespace AssetRipper.Export.Modules.Shaders.Handlers;

/// <summary>
/// Disassembles DXIL containers with the native DirectX Shader Compiler.
/// DXC currently ships native binaries for Windows only, so other platforms
/// report unsupported and the caller can fall back to its normal listing path.
/// </summary>
public static class DxilHandler
{
	private static readonly Guid ClsidDxcCompiler = new("73e22d93-e6ce-47f3-b5bf-f0664f39c1b0");
	private static readonly Guid IidDxcCompiler3 = new("228b4687-5a6a-4730-900c-9702b2203f54");
	private static readonly Guid IidDxcResult = new("58346cda-dde7-4497-9461-6f87af5e0659");
	private const int DxbcMagic = 0x43425844; // "DXBC"
	private const int DxilChunkMagic = 0x4C495844; // "DXIL"

	public static bool IsDxil(ReadOnlySpan<byte> data)
	{
		if (data.Length < 32 || BinaryPrimitives.ReadInt32LittleEndian(data) != DxbcMagic)
		{
			return false;
		}

		int chunkCount = BinaryPrimitives.ReadInt32LittleEndian(data.Slice(28));
		if (chunkCount <= 0)
		{
			return false;
		}

		// A DXIL container is a DXBC container with a chunk fourcc "DXIL".
		int offset = 32;
		for (int i = 0; i < chunkCount && offset + 8 <= data.Length; i++)
		{
			if (BinaryPrimitives.ReadInt32LittleEndian(data.Slice(offset)) == DxilChunkMagic)
			{
				return true;
			}

			int size = BinaryPrimitives.ReadInt32LittleEndian(data.Slice(offset + 4));
			if (size < 0)
			{
				return false;
			}

			offset += 8 + ((size + 3) & ~3);
		}

		return false;
	}

	public static bool TryDisassemble(byte[] data, [NotNullWhen(true)] out string? disassemblyText, out string? reason)
	{
		disassemblyText = null;
		reason = null;

		if (!OperatingSystem.IsWindows())
		{
			reason = "DXIL disassembly requires the Windows-only DirectX Shader Compiler";
			return false;
		}

		IntPtr library = IntPtr.Zero;
		IntPtr compiler = IntPtr.Zero;
		IntPtr result = IntPtr.Zero;
		IntPtr blob = IntPtr.Zero;
		GCHandle pinned = default;
		try
		{
			if (!TryLoadDxcLibrary(out library))
			{
				reason = "dxcompiler.dll was not found";
				return false;
			}

			IntPtr createProc = NativeLibrary.GetExport(library, "DxcCreateInstance");
			DxcCreateInstanceDelegate create = Marshal.GetDelegateForFunctionPointer<DxcCreateInstanceDelegate>(createProc);
			Guid clsid = ClsidDxcCompiler;
			Guid iid = IidDxcCompiler3;
			int hr = create(ref clsid, ref iid, out compiler);
			if (hr < 0 || compiler == IntPtr.Zero)
			{
				reason = $"DxcCreateInstance failed with HRESULT 0x{hr:X8}";
				return false;
			}

			pinned = GCHandle.Alloc(data, GCHandleType.Pinned);
			DxcBuffer buffer = new()
			{
				Ptr = pinned.AddrOfPinnedObject(),
				Size = (nuint)data.Length,
				Encoding = 0, // DXC_CP_ACP: raw binary input
			};

			IntPtr disassembleProc = GetVtableMethod(compiler, 4);
			DisassembleDelegate disassemble = Marshal.GetDelegateForFunctionPointer<DisassembleDelegate>(disassembleProc);
			Guid resultIid = IidDxcResult;
			hr = disassemble(compiler, ref buffer, ref resultIid, out result);
			if (hr < 0 || result == IntPtr.Zero)
			{
				reason = $"DXC Disassemble failed with HRESULT 0x{hr:X8}";
				return false;
			}

			IntPtr getResultProc = GetVtableMethod(result, 4);
			GetResultDelegate getResult = Marshal.GetDelegateForFunctionPointer<GetResultDelegate>(getResultProc);
			hr = getResult(result, out blob);
			if (hr < 0 || blob == IntPtr.Zero)
			{
				reason = $"IDxcResult::GetResult failed with HRESULT 0x{hr:X8}";
				return false;
			}

			IntPtr getBufferProc = GetVtableMethod(blob, 3);
			IntPtr getSizeProc = GetVtableMethod(blob, 4);
			GetBufferPointerDelegate getBuffer = Marshal.GetDelegateForFunctionPointer<GetBufferPointerDelegate>(getBufferProc);
			GetBufferSizeDelegate getSize = Marshal.GetDelegateForFunctionPointer<GetBufferSizeDelegate>(getSizeProc);
			nuint size = getSize(blob);
			if (size > int.MaxValue)
			{
				reason = "DXC disassembly output is too large";
				return false;
			}

			disassemblyText = Marshal.PtrToStringUTF8(getBuffer(blob), (int)size);
			return !string.IsNullOrEmpty(disassemblyText);
		}
		catch (Exception ex)
		{
			reason = ex.Message;
			return false;
		}
		finally
		{
			if (blob != IntPtr.Zero)
			{
				Marshal.Release(blob);
			}
			if (result != IntPtr.Zero)
			{
				Marshal.Release(result);
			}
			if (compiler != IntPtr.Zero)
			{
				Marshal.Release(compiler);
			}
			if (pinned.IsAllocated)
			{
				pinned.Free();
			}
			if (library != IntPtr.Zero)
			{
				NativeLibrary.Free(library);
			}
		}
	}

	private static bool TryLoadDxcLibrary(out IntPtr library)
	{
		string relativePath = RuntimeInformation.ProcessArchitecture == Architecture.Arm64
			? Path.Combine("arm64", "dxcompiler.dll")
			: "dxcompiler.dll";

		if (NativeLibrary.TryLoad(Path.Combine(AppContext.BaseDirectory, relativePath), out library))
		{
			return true;
		}
		return NativeLibrary.TryLoad("dxcompiler.dll", out library);
	}

	private static IntPtr GetVtableMethod(IntPtr instance, int index)
	{
		IntPtr vtable = Marshal.ReadIntPtr(instance);
		return Marshal.ReadIntPtr(vtable, index * IntPtr.Size);
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct DxcBuffer
	{
		public IntPtr Ptr;
		public nuint Size;
		public uint Encoding;
	}

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int DxcCreateInstanceDelegate(ref Guid clsid, ref Guid iid, out IntPtr instance);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int DisassembleDelegate(IntPtr self, ref DxcBuffer source, ref Guid iid, out IntPtr result);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int GetResultDelegate(IntPtr self, out IntPtr blob);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate IntPtr GetBufferPointerDelegate(IntPtr self);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate nuint GetBufferSizeDelegate(IntPtr self);
}
