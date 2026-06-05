// Decompiled with JetBrains decompiler
// Type: Inventor.GraphicsImageSet
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The GraphicsImageSet defines images that can be used when displaying client graphics objects that support images. Currently this is limited to the GraphicsPoint object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("FC23373B-FA59-43C7-BD1B-2618DFA1C8C0")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface GraphicsImageSet
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the number of objects in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property returning the unique id of this GraphicsDataSet.</summary>
  [DispId(50360065)]
  int Id { [DispId(50360065), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that removes a coordinate from the set.</summary>
  /// <param name="Index">
  ///     <summary>Specifies the index you want to remove from the set. All coordinates above the Index will be shifted down. The coordinate set indices are one-based.</summary>
  /// </param>
  /// <returns />
  [DispId(50360066)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Remove([In] int Index);

  /// <summary>Method that deletes the GraphicsDataSet.</summary>
  /// <returns />
  [DispId(50360067)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Method that adds a new custom point to the set.</summary>
  /// <param name="Index">
  ///     <summary>Input Long that specifies the position you want this image to have within the set. All images above the specified index will be shifted up to make room for this image. Specifying any number greater than the current count of the set will cause the new image to become the last in the set.</summary>
  /// </param>
  /// <param name="Image">
  ///     <summary>Input picture to use for the image. This should be the size that you want the point to appear on the screen.</summary>
  /// </param>
  /// <param name="TransparentColor">
  ///     <summary>Optional input Color object that defines the transparent color within the image. If this argument is not supplied and the image provided doesn't define a transparent color, then there won't be any transparency.</summary>
  /// </param>
  /// <param name="HotPointX">
  ///     <summary>Optional input Integer that defines the x coordinate of the hot spot as defined in pixels of the image where 0,0 is the top-left corner of the image. The default value of -1 will result in the center of the image being used.</summary>
  /// </param>
  /// <param name="HotPointY">
  ///     <summary>Optional input Integer that defines the x coordinate of the hot spot as defined in pixels of the image where 0,0 is the top-left corner of the image. The default value of -1 will result in the center of the image being used.</summary>
  /// </param>
  /// <returns />
  [DispId(50431745)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Add([In] int Index, [ComAliasName("stdole.IPictureDisp"), MarshalAs(UnmanagedType.Interface), In] stdole.IPictureDisp Image, [MarshalAs(UnmanagedType.Struct), In, Optional] object TransparentColor, [In] int HotPointX = -1, [In] int HotPointY = -1);
}
