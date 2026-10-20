namespace Doozy.Runtime.UIElements.Extensions;

[Extension]
public static class VisualElementExtensions
{
	public const float SPACING = 4; //Field offset: 0x0

	[Extension]
	public static T AddChild(T target, VisualElement child) { }

	[Extension]
	public static T AddClass(T target, string className) { }

	[Extension]
	public static T AddCurrentThemeClass(T target) { }

	[Extension]
	public static T AddEndOfLineSpace(T target, int multiplier = 1) { }

	[Extension]
	public static T AddFlexibleSpace(T target) { }

	[Extension]
	public static T AddHorizontalSpace(T target, float height) { }

	[Extension]
	public static T AddSpace(T target, float width, float height) { }

	[Extension]
	public static T AddSpace(T target, float space) { }

	[Extension]
	public static T AddSpaceBlock(T target, int multiplier = 1) { }

	[Extension]
	public static T AddStyle(T target, string styleSheetPath) { }

	[Extension]
	public static T AddStyle(T target, StyleSheet styleSheet) { }

	[Extension]
	public static T AddTemplateContainer(T target, string layoutPath, float flexGrow = 1) { }

	[Extension]
	public static T AddVerticalSpace(T target, float width) { }

	[Extension]
	public static T ClearDistances(T target) { }

	[Extension]
	public static T ClearMargins(T target) { }

	[Extension]
	public static T ClearPaddings(T target) { }

	[Extension]
	public static T DisableElement(T target) { }

	[Extension]
	public static T EnableElement(T target) { }

	[Extension]
	public static string GetName(T target) { }

	[Extension]
	public static PickingMode GetPickingMode(T target) { }

	[Extension]
	public static Align GetStyleAlignContent(T target) { }

	[Extension]
	public static Align GetStyleAlignItems(T target) { }

	[Extension]
	public static Align GetStyleAlignSelf(T target) { }

	[Extension]
	public static Color GetStyleBackgroundColor(T target) { }

	[Extension]
	public static Background GetStyleBackgroundImageBackground(T target) { }

	[Extension]
	public static string GetStyleBackgroundImagePath(T target) { }

	[Extension]
	public static StyleKeyword GetStyleBackgroundImageStyleKeyword(T target) { }

	[Extension]
	public static Texture2D GetStyleBackgroundImageTexture2D(T target) { }

	[Extension]
	public static Color GetStyleBackgroundImageTintColor(T target) { }

	[Extension]
	public static StyleKeyword GetStyleBackgroundImageTintColorStyleKeyword(T target) { }

	[Extension]
	public static VectorImage GetStyleBackgroundImageVectorImage(T target) { }

	[Extension]
	public static ScaleMode GetStyleBackgroundScaleMode(T target) { }

	[Extension]
	public static Color GetStyleBorderBottomColor(T target) { }

	[Extension]
	public static float GetStyleBorderBottomLeftRadius(T target) { }

	[Extension]
	public static float GetStyleBorderBottomRightRadius(T target) { }

	[Extension]
	public static float GetStyleBorderBottomWidth(T target) { }

	[Extension]
	public static Color GetStyleBorderLeftColor(T target) { }

	[Extension]
	public static float GetStyleBorderLeftWidth(T target) { }

	[Extension]
	public static Color GetStyleBorderRightColor(T target) { }

	[Extension]
	public static float GetStyleBorderRightWidth(T target) { }

	[Extension]
	public static Color GetStyleBorderTopColor(T target) { }

	[Extension]
	public static float GetStyleBorderTopLeftRadius(T target) { }

	[Extension]
	public static float GetStyleBorderTopRightRadius(T target) { }

	[Extension]
	public static float GetStyleBorderTopWidth(T target) { }

	[Extension]
	public static float GetStyleBottom(T target) { }

	[Extension]
	public static Color GetStyleColor(T target) { }

	[Extension]
	public static DisplayStyle GetStyleDisplay(T target) { }

	[Extension]
	public static float GetStyleFlexBasis(T target) { }

	[Extension]
	public static StyleKeyword GetStyleFlexBasisKeyword(T target) { }

	[Extension]
	public static FlexDirection GetStyleFlexDirection(T target) { }

	[Extension]
	public static StyleKeyword GetStyleFlexDirectionKeyword(T target) { }

	[Extension]
	public static float GetStyleFlexGrow(T target) { }

	[Extension]
	public static StyleKeyword GetStyleFlexGrowKeyword(T target) { }

	[Extension]
	public static float GetStyleFlexShrink(T target) { }

	[Extension]
	public static StyleKeyword GetStyleFlexShrinkKeyword(T target) { }

	[Extension]
	public static Wrap GetStyleFlexWrap(T target) { }

	[Extension]
	public static float GetStyleFontSize(T target) { }

	[Extension]
	public static float GetStyleHeight(T target) { }

	[Extension]
	public static Justify GetStyleJustifyContent(T target) { }

	[Extension]
	public static float GetStyleLeft(T target) { }

	[Extension]
	public static float GetStyleMarginBottom(T target) { }

	[Extension]
	public static float GetStyleMarginLeft(T target) { }

	[Extension]
	public static float GetStyleMarginRight(T target) { }

	[Extension]
	public static float GetStyleMarginTop(T target) { }

	[Extension]
	public static float GetStyleMaxHeight(T target) { }

	[Extension]
	public static float GetStyleMaxWidth(T target) { }

	[Extension]
	public static float GetStyleMinHeight(T target) { }

	[Extension]
	public static float GetStyleMinWidth(T target) { }

	[Extension]
	public static float GetStyleOpacity(T target) { }

	[Extension]
	public static Overflow GetStyleOverflow(T target) { }

	[Extension]
	public static float GetStylePaddingBottom(T target) { }

	[Extension]
	public static float GetStylePaddingLeft(T target) { }

	[Extension]
	public static float GetStylePaddingRight(T target) { }

	[Extension]
	public static float GetStylePaddingTop(T target) { }

	[Extension]
	public static Position GetStylePosition(T target) { }

	[Extension]
	public static float GetStyleRight(T target) { }

	[Extension]
	public static TextAnchor GetStyleTextAlign(T target) { }

	[Extension]
	public static float GetStyleTop(T target) { }

	[Extension]
	public static Font GetStyleUnityFont(T target) { }

	[Extension]
	public static FontStyle GetStyleUnityFontStyleAndWeight(T target) { }

	[Extension]
	public static int GetStyleUnitySliceBottom(T target) { }

	[Extension]
	public static int GetStyleUnitySliceLeft(T target) { }

	[Extension]
	public static int GetStyleUnitySliceRight(T target) { }

	[Extension]
	public static int GetStyleUnitySliceTop(T target) { }

	[Extension]
	public static float GetStyleWidth(T target) { }

	[Extension]
	public static string GetTooltip(T target) { }

	[Extension]
	public static WhiteSpace GetWhiteSpace(T target) { }

	[Extension]
	public static bool HasParent(T target) { }

	[Extension]
	public static T Hide(T target) { }

	[Extension]
	public static bool IsEnabled(T target) { }

	[Extension]
	public static bool IsFocused(T target) { }

	[Extension]
	public static bool IsVisible(T target) { }

	[Extension]
	public static T RemoveAllChildren(T target) { }

	[Extension]
	public static T RemoveClass(T target, string className) { }

	[Extension]
	public static T RemoveStyle(T target, StyleSheet styleSheet) { }

	[Extension]
	public static T RemoveStyle(T target, string styleSheetName) { }

	[Extension]
	public static O ReplaceWith(T target, O other) { }

	[Extension]
	public static T ResetLayout(T target) { }

	[Extension]
	public static T ResetStyleHeight(T target) { }

	[Extension]
	public static T ResetStyleMaxHeight(T target) { }

	[Extension]
	public static T ResetStyleMaxSize(T target) { }

	[Extension]
	public static T ResetStyleMaxWidth(T target) { }

	[Extension]
	public static T ResetStyleMinHeight(T target) { }

	[Extension]
	public static T ResetStyleMinSize(T target) { }

	[Extension]
	public static T ResetStyleMinWidth(T target) { }

	[Extension]
	public static T ResetStyleSize(T target) { }

	[Extension]
	public static T ResetStyleWidth(T target) { }

	[Extension]
	public static T ResizeToHeight(T target, float referenceHeight) { }

	[Extension]
	public static T ResizeToTextureHeight(T target, Texture texture, float referenceHeight) { }

	[Extension]
	public static T ResizeToTextureHeight(T target, float referenceHeight) { }

	[Extension]
	public static T ResizeToTextureSize(T target, float ratio = 1) { }

	[Extension]
	public static T ResizeToTextureSize(T target, Texture texture, float ratio = 1) { }

	[Extension]
	public static T ResizeToTextureWidth(T target, float referenceWidth) { }

	[Extension]
	public static T ResizeToTextureWidth(T target, Texture texture, float referenceWidth) { }

	[Extension]
	public static T ResizeToWidth(T target, float referenceWidth) { }

	[Extension]
	public static T SetName(T target, string value) { }

	[Extension]
	public static T SetPickingMode(T target, PickingMode value) { }

	[Extension]
	public static T SetStyleAlignContent(T target, Align value) { }

	[Extension]
	public static T SetStyleAlignItems(T target, Align value) { }

	[Extension]
	public static T SetStyleAlignSelf(T target, Align value) { }

	[Extension]
	public static T SetStyleBackgroundColor(T target, Color color) { }

	[Extension]
	public static T SetStyleBackgroundImage(T target, Texture2D value) { }

	[Extension]
	public static T SetStyleBackgroundImage(T target, string texturePath) { }

	[Extension]
	public static T SetStyleBackgroundImage(T target, StyleKeyword value) { }

	[Extension]
	public static T SetStyleBackgroundImage(T target, Background value) { }

	[Extension]
	public static T SetStyleBackgroundImage(T target, VectorImage value) { }

	[Extension]
	public static T SetStyleBackgroundImageTintColor(T target, StyleKeyword value) { }

	[Extension]
	public static T SetStyleBackgroundImageTintColor(T target, Color value) { }

	[Extension]
	public static T SetStyleBackgroundScaleMode(T target, ScaleMode value) { }

	[Extension]
	public static T SetStyleBorderBottomColor(T target, Color value) { }

	[Extension]
	public static T SetStyleBorderBottomLeftRadius(T target, float value) { }

	[Extension]
	public static T SetStyleBorderBottomRightRadius(T target, float value) { }

	[Extension]
	public static T SetStyleBorderBottomWidth(T target, float value) { }

	[Extension]
	public static T SetStyleBorderColor(T target, Color value) { }

	[Extension]
	public static T SetStyleBorderColor(T target, Color left, Color top, Color right, Color bottom) { }

	[Extension]
	public static T SetStyleBorderLeftColor(T target, Color value) { }

	[Extension]
	public static T SetStyleBorderLeftWidth(T target, float value) { }

	[Extension]
	public static T SetStyleBorderRadius(T target, EdgeValues edge) { }

	[Extension]
	public static T SetStyleBorderRadius(T target, float value) { }

	[Extension]
	public static T SetStyleBorderRadius(T target, float topLeft, float topRight, float bottomRight, float bottomLeft) { }

	[Extension]
	public static T SetStyleBorderRightColor(T target, Color value) { }

	[Extension]
	public static T SetStyleBorderRightWidth(T target, float value) { }

	[Extension]
	public static T SetStyleBorderTopColor(T target, Color value) { }

	[Extension]
	public static T SetStyleBorderTopLeftRadius(T target, float value) { }

	[Extension]
	public static T SetStyleBorderTopRightRadius(T target, float value) { }

	[Extension]
	public static T SetStyleBorderTopWidth(T target, float value) { }

	[Extension]
	public static T SetStyleBorderWidth(T target, float left, float top, float right, float bottom) { }

	[Extension]
	public static T SetStyleBorderWidth(T target, EdgeValues edge) { }

	[Extension]
	public static T SetStyleBorderWidth(T target, float value) { }

	[Extension]
	public static T SetStyleBottom(T target, float value) { }

	[Extension]
	public static T SetStyleColor(T target, Color value) { }

	[Extension]
	public static T SetStyleCursor(T target, Texture2D texture, Vector2 hotspot) { }

	[Extension]
	public static T SetStyleCursor(T target, Texture2D texture) { }

	[Extension]
	public static T SetStyleCursor(T target, StyleKeyword keyword) { }

	[Extension]
	public static T SetStyleCursor(T target, Cursor cursor) { }

	[Extension]
	public static T SetStyleDisplay(T target, DisplayStyle value) { }

	[Extension]
	public static T SetStyleDistance(T target, float left, float top, float right, float bottom) { }

	[Extension]
	public static T SetStyleFlexBasis(T target, float value) { }

	[Extension]
	public static T SetStyleFlexBasisStyleLength(T target, StyleLength value) { }

	[Extension]
	public static T SetStyleFlexDirection(T target, FlexDirection value) { }

	[Extension]
	public static T SetStyleFlexDirectionKeyword(T target, StyleKeyword value) { }

	[Extension]
	public static T SetStyleFlexGrow(T target, float value) { }

	[Extension]
	public static T SetStyleFlexGrowKeyword(T target, StyleKeyword value) { }

	[Extension]
	public static T SetStyleFlexShrink(T target, float value) { }

	[Extension]
	public static T SetStyleFlexShrinkKeyword(T target, StyleKeyword value) { }

	[Extension]
	public static T SetStyleFlexWrap(T target, Wrap value) { }

	[Extension]
	public static T SetStyleFontSize(T target, int value) { }

	[Extension]
	public static T SetStyleHeight(T target, float minHeight, float height, float maxHeight) { }

	[Extension]
	public static T SetStyleHeight(T target, float height) { }

	[Extension]
	public static T SetStyleHeight(T target, StyleKeyword styleKeyword) { }

	[Extension]
	public static T SetStyleJustifyContent(T target, Justify value) { }

	[Extension]
	public static T SetStyleLeft(T target, float value) { }

	[Extension]
	public static T SetStyleMarginBottom(T target, float value) { }

	[Extension]
	public static T SetStyleMarginLeft(T target, float value) { }

	[Extension]
	public static T SetStyleMarginRight(T target, float value) { }

	[Extension]
	public static T SetStyleMargins(T target, float left, float top, float right, float bottom) { }

	[Extension]
	public static T SetStyleMargins(T target, EdgeValues edge) { }

	[Extension]
	public static T SetStyleMargins(T target, float value) { }

	[Extension]
	public static T SetStyleMarginTop(T target, float value) { }

	[Extension]
	public static T SetStyleMaxHeight(T target, float height) { }

	[Extension]
	public static T SetStyleMaxHeight(T target, StyleKeyword styleKeyword) { }

	[Extension]
	public static T SetStyleMaxSize(T target, StyleKeyword styleKeyword) { }

	[Extension]
	public static T SetStyleMaxWidth(T target, StyleKeyword styleKeyword) { }

	[Extension]
	public static T SetStyleMaxWidth(T target, float width) { }

	[Extension]
	public static T SetStyleMinHeight(T target, StyleKeyword styleKeyword) { }

	[Extension]
	public static T SetStyleMinHeight(T target, float height) { }

	[Extension]
	public static T SetStyleMinSize(T target, float width, float height) { }

	[Extension]
	public static T SetStyleMinSize(T target, StyleKeyword styleKeyword) { }

	[Extension]
	public static T SetStyleMinSize(T target, float value) { }

	[Extension]
	public static T SetStyleMinWidth(T target, float width) { }

	[Extension]
	public static T SetStyleMinWidth(T target, StyleKeyword styleKeyword) { }

	[Extension]
	public static T SetStyleOpacity(T target, float value) { }

	[Extension]
	public static T SetStyleOverflow(T target, Overflow value) { }

	[Extension]
	public static T SetStylePadding(T target, float left, float top, float right, float bottom) { }

	[Extension]
	public static T SetStylePadding(T target, EdgeValues edge) { }

	[Extension]
	public static T SetStylePadding(T target, float value) { }

	[Extension]
	public static T SetStylePaddingBottom(T target, float value) { }

	[Extension]
	public static T SetStylePaddingLeft(T target, float value) { }

	[Extension]
	public static T SetStylePaddingRight(T target, float value) { }

	[Extension]
	public static T SetStylePaddingTop(T target, float value) { }

	[Extension]
	public static T SetStylePosition(T target, Position value) { }

	[Extension]
	public static T SetStyleRight(T target, float value) { }

	[Extension]
	public static T SetStyleSize(T target, StyleKeyword styleKeyword) { }

	[Extension]
	public static T SetStyleSize(T target, float value) { }

	[Extension]
	public static T SetStyleSize(T target, float width, float height) { }

	[Extension]
	public static T SetStyleTextAlign(T target, TextAnchor value) { }

	[Extension]
	public static T SetStyleTop(T target, float value) { }

	[Extension]
	public static T SetStyleUnityFont(T target, Font value) { }

	[Extension]
	public static T SetStyleUnityFontStyleAndWeight(T target, FontStyle value) { }

	[Extension]
	public static T SetStyleUnitySlice(T target, EdgeValues edge) { }

	[Extension]
	public static T SetStyleUnitySlice(T target, int value) { }

	[Extension]
	public static T SetStyleUnitySlice(T target, int left, int top, int right, int bottom) { }

	[Extension]
	public static T SetStyleUnitySliceBottom(T target, int value) { }

	[Extension]
	public static T SetStyleUnitySliceLeft(T target, int value) { }

	[Extension]
	public static T SetStyleUnitySliceRight(T target, int value) { }

	[Extension]
	public static T SetStyleUnitySliceTop(T target, int value) { }

	[Extension]
	public static T SetStyleWidth(T target, float width) { }

	[Extension]
	public static T SetStyleWidth(T target, StyleKeyword styleKeyword) { }

	[Extension]
	public static T SetStyleWidth(T target, float minWidth, float width, float maxWidth) { }

	[Extension]
	public static T SetTooltip(T target, string value) { }

	[Extension]
	public static T SetWhiteSpace(T target, WhiteSpace value) { }

	[Extension]
	public static T Show(T target) { }

	[Extension]
	public static T StyleMaxSize(T target, float value) { }

	[Extension]
	public static T StyleMaxSize(T target, float width, float height) { }

}

