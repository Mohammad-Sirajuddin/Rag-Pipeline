// Decompiled with JetBrains decompiler
// Type: Inventor.TeardropHemDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The TeardropHemDefinition object defines all of the inputs that are unique to a tear drop style of hem feature.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("4F1B00F2-FA18-46EA-9C2F-97574189230D")]
[ComImport]
public interface TeardropHemDefinition
{
  /// <summary>Property that returns the parent hem definition feature.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  HemDefinition Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the parameter controlling the radius of a hem feature defined by a tear drop style of bend.</summary>
  [DispId(151014913)]
  Parameter Radius { [DispId(151014913), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the parameter controlling the bend angle of a hem feature defined by a tear drop style of bend.</summary>
  [DispId(151014914)]
  Parameter Angle { [DispId(151014914), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
