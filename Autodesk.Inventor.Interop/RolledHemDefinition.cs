// Decompiled with JetBrains decompiler
// Type: Inventor.RolledHemDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The RolledHemDefinition object defines all of the inputs that are unique to a rolled style of hem feature.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("F899D5C4-5961-43ED-A66C-E44A186C1B67")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface RolledHemDefinition
{
  /// <summary>Property that returns the parent hem definition feature.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  HemDefinition Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the parameter controlling the radius of a hem feature defined by a rolled style of bend.</summary>
  [DispId(151015169)]
  Parameter Radius { [DispId(151015169), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the parameter controlling the bend angle of a hem feature defined by a rolled style of bend.</summary>
  [DispId(151015170)]
  Parameter Angle { [DispId(151015170), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
