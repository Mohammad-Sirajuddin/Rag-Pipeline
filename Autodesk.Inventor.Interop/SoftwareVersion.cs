// Decompiled with JetBrains decompiler
// Type: Inventor.SoftwareVersion
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Object that encapsulates a given software version. Used in various contexts.</summary>
[Guid("076C16D1-4994-11D4-9E0F-0010A4C72F07")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[DefaultMember("Type")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface SoftwareVersion
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the Major release number (e.g.: Release '1', '2', ...).</summary>
  [DispId(50345729)]
  int Major { [DispId(50345729), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the Minor release number. If none, a zero is returned. (e.g.: the '5' in release 1.5).</summary>
  [DispId(50345730)]
  int Minor { [DispId(50345730), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the number of the Service Pack if this software has been updated with such. If none, a zero is returned. (e.g.: the '3' in Release 2.5 Service Pack 3).</summary>
  [DispId(50345731)]
  int ServicePack { [DispId(50345731), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the Beta version. If this is not a Beta version software, this value will be zero.</summary>
  [DispId(50345733)]
  int BetaVersion { [DispId(50345733), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets a Boolean flag indicating whether this software is intended for purely internal purposes or not. Beta is considered external.</summary>
  [DispId(50345734)]
  bool NotProduction { [DispId(50345734), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the number that completely identifies a particular build of Autodesk Inventor.</summary>
  [DispId(50345735)]
  int BuildIdentifier { [DispId(50345735), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50345736)]
  int _InternalBuildIdentifier { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50345736), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50345737)]
  int _DebugBuildIdentifier { [DispId(50345737), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50345738)]
  int _PatchBuildIdentifier { [DispId(50345738), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the human-readable, displayable name designating this particular version (e.g.: 'Autodesk Inventor (tm) Release 2.5 Service Pack 3').</summary>
  [DispId(50345732)]
  string DisplayName { [DispId(50345732), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Always false in 32-bit Inventor. Use this property to find out whether your code is connected to a 64-bit version of Inventor.</summary>
  [DispId(50345739)]
  bool Is64BitVersion { [DispId(50345739), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the product edition. Only valid when SoftwareVersion is obtained from the Application.</summary>
  [DispId(50345740)]
  ProductEditionEnum ProductEdition { [DispId(50345740), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the release version displayed to users. (e.g.: '2009' for Major version 13 or '2010' for Major version 14)</summary>
  [DispId(50345741)]
  string DisplayVersion { [DispId(50345741), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Returns whether this is an educational versions of Inventor.</summary>
  [DispId(50345742)]
  bool IsEducationVersion { [DispId(50345742), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the product name.&amp;nbsp;Only valid when SoftwareVersion is obtained from the Application.</summary>
  [DispId(50345743)]
  string ProductName { [DispId(50345743), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50345744)]
  string VersionInfoLabel { [DispId(50345744), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }
}
