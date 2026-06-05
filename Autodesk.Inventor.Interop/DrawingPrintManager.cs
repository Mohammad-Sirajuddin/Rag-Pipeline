// Decompiled with JetBrains decompiler
// Type: Inventor.DrawingPrintManager
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The DrawingPrintManager object supports properties and methods that allow you to get and set the printing parameters and submit the print.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("55C72DAA-3307-43D6-89F0-CBF7DD348E4D")]
[DefaultMember("Type")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface DrawingPrintManager
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets/Sets the name of the printer. This is the printer's identifier. Defaults to default printer for this machine.</summary>
  [DispId(50351361)]
  string Printer { [DispId(50351361), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50351361), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets/Sets the number of copies to be printed. Defaults to 1.</summary>
  [DispId(50351362)]
  int NumberOfCopies { [DispId(50351362), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50351362), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the orientation of the printer. Defaults to the printer's default.</summary>
  [DispId(50351363)]
  PrintOrientationEnum Orientation { [DispId(50351363), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50351363), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the size of the paper to be printed. Defaults to the printer's default.</summary>
  [DispId(50351364)]
  PaperSizeEnum PaperSize { [DispId(50351364), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50351364), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the height of the paper to be printed (max value is 327.67cm). Setting this, sets PaperSize to kPaperSizeCustom.</summary>
  [DispId(50351365)]
  double PaperHeight { [DispId(50351365), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50351365), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the width of the paper to be printed (max value is 327.67cm). Setting this, sets PaperSize to kPaperSizeCustom.</summary>
  [DispId(50351366)]
  double PaperWidth { [DispId(50351366), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50351366), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the paper source (tray) on the printer. This is printer specific. Defaults to printer's default (denoted by -1).</summary>
  [DispId(50351367)]
  int PaperSource { [DispId(50351367), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50351367), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the color mode to be used for printing. Defaults to using kPrintGrayScale.</summary>
  [DispId(50351368)]
  PrintColorModeEnum ColorMode { [DispId(50351368), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50351368), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that prints using the current property settings defined by the PrintManager object.</summary>
  /// <returns />
  [DispId(50351369)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SubmitPrint();

  /// <summary>Method that prints to the specified file using the current property settings defined by the PrintManager object.</summary>
  /// <param name="FileName">
  ///     <summary>Input String that specifies the full path of the file to write the print information to. If the specified file already exists it will be overwritten.</summary>
  /// </param>
  /// <returns />
  [DispId(50351370)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PrintToFile([MarshalAs(UnmanagedType.BStr), In] string FileName);

  /// <summary>Set the current view used for printing.</summary>
  /// <param name="CurrentView">
  ///     <summary>Input a ClientView for the print manager to print.</summary>
  /// </param>
  /// <returns />
  [DispId(50351371)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetCurrentView([MarshalAs(UnmanagedType.Interface), In] ClientView CurrentView);

  /// <summary>Gets/Sets the printer's device context.</summary>
  [DispId(50351372)]
  int PrinterDeviceContext { [DispId(50351372), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50351372), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the mode by which the scale of the print is defined. Defaults to kPrintBestFitScale.</summary>
  [DispId(50351617)]
  PrintScaleModeEnum ScaleMode { [DispId(50351617), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50351617), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the scale of the print. Meaningless when the ScaleMode is not kPrintCustomScale.</summary>
  [DispId(50351618)]
  double Scale { [DispId(50351618), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50351618), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets information about which sheets are to be printed. Defaults to kPrintCurrentSheet.</summary>
  [DispId(50351619)]
  PrintRangeEnum PrintRange { [DispId(50351619), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50351619), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the Boolean flag indicating whether excluded sheets (when PrintRange is set to kPrintAllSheets or kPrintSheetRange) should be printed. Defaults to FALSE.</summary>
  [DispId(50351620)]
  bool PrintExcludedSheets { [DispId(50351620), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50351620), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that sets the sheet range to print. The range set is only used when the PrintRange property is set to kPrintSheetRange.</summary>
  /// <param name="FromSheet">
  ///     <summary>Input Long value that specifies the first sheet of the range to print.</summary>
  /// </param>
  /// <param name="ToSheet">
  ///     <summary>Input Long value that specifies the last sheet of the range to print.</summary>
  /// </param>
  /// <returns />
  [DispId(50351621)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetSheetRange([In] int FromSheet, [In] int ToSheet);

  /// <summary>Method that gets the sheet range to print. The sheet range is only used when the PrintRange property is set to kPrintSheetRange.</summary>
  /// <param name="FromSheet">
  ///     <summary>Output Long value that specifies the first sheet of the range to print.</summary>
  /// </param>
  /// <param name="ToSheet">
  ///     <summary>Output Long value that specifies the last sheet of the range to print.</summary>
  /// </param>
  /// <returns />
  [DispId(50351622)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetSheetRange(out int FromSheet, out int ToSheet);

  /// <summary>Gets/Sets the Boolean flag indicating whether the Drawing should be rotated 90-deg in the print.</summary>
  [DispId(50351623)]
  bool Rotate90Degrees { [DispId(50351623), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50351623), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the Boolean flag indicating whether all the Drawing colors should be black in the print.</summary>
  [DispId(50351624)]
  bool AllColorsAsBlack { [DispId(50351624), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50351624), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the Boolean flag indicating whether the Drawing line weights should be removed in the print.</summary>
  [DispId(50351625)]
  bool RemoveLineWeights { [DispId(50351625), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50351625), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the Boolean flag indicating whether Tiling is enabled during print.</summary>
  [DispId(50351626)]
  bool TilingEnabled { [DispId(50351626), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50351626), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }
}
