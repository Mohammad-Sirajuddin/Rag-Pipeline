// Decompiled with JetBrains decompiler
// Type: Inventor.DoubleHemDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The DoubleHemDefinition defines all of the inputs that are unique to a double style of hem feature.</summary>
[Guid("C534F040-9826-411E-8C6F-4A73C3A998FC")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface DoubleHemDefinition
{
  /// <summary>Property that returns the parent hem definition feature.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  HemDefinition Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the parameter controlling the gap of a hem feature defined by a double bend style of bend.</summary>
  [DispId(151015425 /*0x09005001*/)]
  Parameter Gap { [DispId(151015425 /*0x09005001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the parameter controlling the length of a hem feature defined by a double bend style of bend.</summary>
  [DispId(151015426 /*0x09005002*/)]
  Parameter Length { [DispId(151015426 /*0x09005002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
