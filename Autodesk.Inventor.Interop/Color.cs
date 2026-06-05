// Decompiled with JetBrains decompiler
// Type: Inventor.Color
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The Color object provides access to all of the components defining a color.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("0D084DAB-C766-4595-A449-7625772E88D2")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[DefaultMember("Type")]
[ComImport]
public interface Color
{
  /// <summary>Specifies the blue component of the color.</summary>
  [DispId(50383105)]
  byte Blue { [DispId(50383105), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50383105), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that gets the color components of the Color object.</summary>
  /// <param name="Red">
  ///     <summary>Output Byte that specifies the red component of the color. This value will be between 0 and 255.</summary>
  /// </param>
  /// <param name="Green">
  ///     <summary>Output Byte that specifies the green component of the color. This value will be between 0 and 255.</summary>
  /// </param>
  /// <param name="Blue">
  ///     <summary>Output Byte that specifies the blue component of the color. This value will be between 0 and 255.</summary>
  /// </param>
  /// <returns />
  [DispId(50383106)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetColor(out byte Red, out byte Green, out byte Blue);

  /// <summary>Specifies the green component of the color.</summary>
  [DispId(50383107)]
  byte Green { [DispId(50383107), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50383107), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Specifies the opacity value.</summary>
  [DispId(50383108)]
  double Opacity { [DispId(50383108), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50383108), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Specifies the red component of the color.</summary>
  [DispId(50383109)]
  byte Red { [DispId(50383109), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50383109), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that sets the color components of the Color object.</summary>
  /// <param name="Red">
  ///     <summary>Input Byte that specifies the red component of the color. This value must be between 0 and 255.</summary>
  /// </param>
  /// <param name="Green">
  ///     <summary>Input Byte that specifies the green component of the color. This value must be between 0 and 255.</summary>
  /// </param>
  /// <param name="Blue">
  ///     <summary>Input Byte that specifies the blue component of the color. This value must be between 0 and 255.</summary>
  /// </param>
  /// <returns />
  [DispId(50383110)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetColor([In] byte Red, [In] byte Green, [In] byte Blue);

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets the color source type.</summary>
  [DispId(50383111)]
  ColorSourceTypeEnum ColorSourceType { [DispId(50383111), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50383111), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }
}
