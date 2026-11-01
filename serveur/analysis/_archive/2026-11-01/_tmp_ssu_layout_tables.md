### Sprite Shaders Ultimate/Additive SSU

#### Parameter blob 16 — `base`

Aucun constant buffer : le pixel shader ne lit que `_MainTex` et la couleur de vertex.

#### Parameter blob 17 — `_ENABLEPINGPONGGLOW_ON, _ENABLESINESCALE_ON, _ENABLEADDCOLOR_ON`

`cb0 = $Globals` (208 octets)

| offset | propriete | dim |
|---:|---|---:|
| 112 | `_PingPongGlowFrom` | 4 |
| 128 | `_PingPongGlowTo` | 4 |
| 144 | `_PingPongGlowFrequency` | 1 |
| 148 | `_PingPongGlowFade` | 1 |
| 152 | `_PingPongGlowContrast` | 1 |
| 160 | `_AddColorColor` | 4 |
| 196 | `_AddColorFade` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriete | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |
### Sprite Shaders Ultimate/GUI SSU

#### Parameter blob 70 — `base`

Aucun constant buffer : le pixel shader ne lit que `_MainTex` et la couleur de vertex.

#### Parameter blob 71 — `_ENABLESHINE_ON, _ENABLEBRIGHTNESS_ON`

`cb0 = $Globals` (208 octets)

| offset | propriete | dim |
|---:|---|---:|
| 80 | `_MainTex_TexelSize` | 4 |
| 104 | `_PixelsPerUnit` | 1 |
| 120 | `_Brightness` | 1 |
| 124 | `_ShineSaturation` | 1 |
| 128 | `_ShineContrast` | 1 |
| 144 | `_ShineColor` | 4 |
| 160 | `_ShineRotation` | 1 |
| 164 | `_ShineFrequency` | 1 |
| 168 | `_ShineSpeed` | 1 |
| 172 | `_ShineWidth` | 1 |
| 176 | `_ShineFade` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriete | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |

#### Parameter blob 72 — `_ENABLEPINGPONGGLOW_ON`

`cb0 = $Globals` (176 octets)

| offset | propriete | dim |
|---:|---|---:|
| 128 | `_PingPongGlowFrom` | 4 |
| 144 | `_PingPongGlowTo` | 4 |
| 160 | `_PingPongGlowFrequency` | 1 |
| 164 | `_PingPongGlowFade` | 1 |
| 168 | `_PingPongGlowContrast` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriete | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |

#### Parameter blob 73 — `_ADDCOLORCONTRASTTOGGLE_ON, _ENABLEADDCOLOR_ON`

`cb0 = $Globals` (176 octets)

| offset | propriete | dim |
|---:|---|---:|
| 128 | `_AddColorColor` | 4 |
| 160 | `_AddColorContrast` | 1 |
| 164 | `_AddColorFade` | 1 |

#### Parameter blob 74 — `_ADDCOLORCONTRASTTOGGLE_ON, _ENABLESHINE_ON`

`cb0 = $Globals` (192 octets)

| offset | propriete | dim |
|---:|---|---:|
| 80 | `_MainTex_TexelSize` | 4 |
| 104 | `_PixelsPerUnit` | 1 |
| 120 | `_ShineSaturation` | 1 |
| 124 | `_ShineContrast` | 1 |
| 128 | `_ShineColor` | 4 |
| 144 | `_ShineRotation` | 1 |
| 148 | `_ShineFrequency` | 1 |
| 152 | `_ShineSpeed` | 1 |
| 156 | `_ShineWidth` | 1 |
| 160 | `_ShineFade` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriete | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |

#### Parameter blob 75 — `_ADDCOLORCONTRASTTOGGLE_ON, _ENABLEADDCOLOR_ON, _ENABLESHINE_ON`

`cb0 = $Globals` (240 octets)

| offset | propriete | dim |
|---:|---|---:|
| 80 | `_MainTex_TexelSize` | 4 |
| 104 | `_PixelsPerUnit` | 1 |
| 120 | `_ShineSaturation` | 1 |
| 124 | `_ShineContrast` | 1 |
| 128 | `_ShineColor` | 4 |
| 144 | `_ShineRotation` | 1 |
| 148 | `_ShineFrequency` | 1 |
| 152 | `_ShineSpeed` | 1 |
| 156 | `_ShineWidth` | 1 |
| 160 | `_ShineFade` | 1 |
| 192 | `_AddColorColor` | 4 |
| 224 | `_AddColorContrast` | 1 |
| 228 | `_AddColorFade` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriete | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |

#### Parameter blob 76 — `_ADDCOLORCONTRASTTOGGLE_ON, _ENABLEHOLOGRAM_ON`

`cb0 = $Globals` (192 octets)

| offset | propriete | dim |
|---:|---|---:|
| 80 | `_MainTex_TexelSize` | 4 |
| 120 | `_HologramDistortionSpeed` | 1 |
| 124 | `_HologramDistortionDensity` | 1 |
| 128 | `_HologramDistortionScale` | 1 |
| 132 | `_HologramDistortionOffset` | 1 |
| 136 | `_HologramFade` | 1 |
| 144 | `_HologramTint` | 4 |
| 160 | `_HologramContrast` | 1 |
| 164 | `_HologramLineSpeed` | 1 |
| 168 | `_HologramLineFrequency` | 1 |
| 172 | `_HologramLineGap` | 1 |
| 176 | `_HologramMinAlpha` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriete | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |
| 128 | `unity_OrthoParams` | 4 |

#### Parameter blob 77 — `_ADDCOLORCONTRASTTOGGLE_ON, _ENABLEADDCOLOR_ON, _ENABLEGLITCH_ON, _ENABLEHOLOGRAM_ON`

`cb0 = $Globals` (304 octets)

| offset | propriete | dim |
|---:|---|---:|
| 80 | `_MainTex_TexelSize` | 4 |
| 104 | `_PixelsPerUnit` | 1 |
| 120 | `_HologramDistortionSpeed` | 1 |
| 124 | `_HologramDistortionDensity` | 1 |
| 128 | `_HologramDistortionScale` | 1 |
| 132 | `_HologramDistortionOffset` | 1 |
| 136 | `_HologramFade` | 1 |
| 144 | `_GlitchDistortionSpeed` | 2 |
| 152 | `_GlitchDistortionScale` | 2 |
| 160 | `_GlitchDistortion` | 2 |
| 168 | `_GlitchMaskSpeed` | 2 |
| 176 | `_GlitchMaskScale` | 2 |
| 184 | `_GlitchMaskMin` | 1 |
| 188 | `_GlitchFade` | 1 |
| 192 | `_HologramTint` | 4 |
| 208 | `_HologramContrast` | 1 |
| 212 | `_HologramLineSpeed` | 1 |
| 216 | `_HologramLineFrequency` | 1 |
| 220 | `_HologramLineGap` | 1 |
| 224 | `_HologramMinAlpha` | 1 |
| 228 | `_GlitchBrightness` | 1 |
| 232 | `_GlitchNoiseSpeed` | 2 |
| 240 | `_GlitchNoiseScale` | 2 |
| 248 | `_GlitchHueSpeed` | 1 |
| 256 | `_AddColorColor` | 4 |
| 288 | `_AddColorContrast` | 1 |
| 292 | `_AddColorFade` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriete | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |
| 128 | `unity_OrthoParams` | 4 |

#### Parameter blob 78 — `_ADDCOLORCONTRASTTOGGLE_ON, _ENABLEADDCOLOR_ON, _ENABLEINNEROUTLINE_ON`

`cb0 = $Globals` (240 octets)

| offset | propriete | dim |
|---:|---|---:|
| 80 | `_MainTex_TexelSize` | 4 |
| 128 | `_InnerOutlineColor` | 4 |
| 152 | `_InnerOutlineFade` | 1 |
| 184 | `_InnerOutlineWidth` | 1 |
| 192 | `_AddColorColor` | 4 |
| 224 | `_AddColorContrast` | 1 |
| 228 | `_AddColorFade` | 1 |

#### Parameter blob 79 — `_ADDCOLORCONTRASTTOGGLE_ON, _ENABLEADDCOLOR_ON, _ENABLEGLITCH_ON, _ENABLEHOLOGRAM_ON, _ENABLEPIXELATE_ON`

`cb0 = $Globals` (320 octets)

| offset | propriete | dim |
|---:|---|---:|
| 80 | `_MainTex_TexelSize` | 4 |
| 104 | `_PixelsPerUnit` | 1 |
| 120 | `_HologramDistortionSpeed` | 1 |
| 124 | `_HologramDistortionDensity` | 1 |
| 128 | `_HologramDistortionScale` | 1 |
| 132 | `_HologramDistortionOffset` | 1 |
| 136 | `_HologramFade` | 1 |
| 144 | `_GlitchDistortionSpeed` | 2 |
| 152 | `_GlitchDistortionScale` | 2 |
| 160 | `_GlitchDistortion` | 2 |
| 168 | `_GlitchMaskSpeed` | 2 |
| 176 | `_GlitchMaskScale` | 2 |
| 184 | `_GlitchMaskMin` | 1 |
| 188 | `_GlitchFade` | 1 |
| 192 | `_PixelatePixelDensity` | 1 |
| 196 | `_PixelatePixelsPerUnit` | 1 |
| 200 | `_PixelateFade` | 1 |
| 208 | `_HologramTint` | 4 |
| 224 | `_HologramContrast` | 1 |
| 228 | `_HologramLineSpeed` | 1 |
| 232 | `_HologramLineFrequency` | 1 |
| 236 | `_HologramLineGap` | 1 |
| 240 | `_HologramMinAlpha` | 1 |
| 244 | `_GlitchBrightness` | 1 |
| 248 | `_GlitchNoiseSpeed` | 2 |
| 256 | `_GlitchNoiseScale` | 2 |
| 264 | `_GlitchHueSpeed` | 1 |
| 272 | `_AddColorColor` | 4 |
| 304 | `_AddColorContrast` | 1 |
| 308 | `_AddColorFade` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriete | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |
| 128 | `unity_OrthoParams` | 4 |

#### Parameter blob 80 — `_ADDCOLORCONTRASTTOGGLE_ON, _ENABLEHOLOGRAM_ON, _ENABLESATURATION_ON, _ENABLEPIXELATE_ON`

`cb0 = $Globals` (208 octets)

| offset | propriete | dim |
|---:|---|---:|
| 80 | `_MainTex_TexelSize` | 4 |
| 120 | `_HologramDistortionSpeed` | 1 |
| 124 | `_HologramDistortionDensity` | 1 |
| 128 | `_HologramDistortionScale` | 1 |
| 132 | `_HologramDistortionOffset` | 1 |
| 136 | `_HologramFade` | 1 |
| 140 | `_PixelatePixelDensity` | 1 |
| 144 | `_PixelatePixelsPerUnit` | 1 |
| 148 | `_PixelateFade` | 1 |
| 152 | `_Saturation` | 1 |
| 160 | `_HologramTint` | 4 |
| 176 | `_HologramContrast` | 1 |
| 180 | `_HologramLineSpeed` | 1 |
| 184 | `_HologramLineFrequency` | 1 |
| 188 | `_HologramLineGap` | 1 |
| 192 | `_HologramMinAlpha` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriete | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |
| 128 | `unity_OrthoParams` | 4 |

#### Parameter blob 81 — `_ENABLEPINGPONGGLOW_ON, _ADDCOLORCONTRASTTOGGLE_ON, _ENABLEADDCOLOR_ON`

`cb0 = $Globals` (224 octets)

| offset | propriete | dim |
|---:|---|---:|
| 128 | `_PingPongGlowFrom` | 4 |
| 144 | `_PingPongGlowTo` | 4 |
| 160 | `_PingPongGlowFrequency` | 1 |
| 164 | `_PingPongGlowFade` | 1 |
| 168 | `_PingPongGlowContrast` | 1 |
| 176 | `_AddColorColor` | 4 |
| 208 | `_AddColorContrast` | 1 |
| 212 | `_AddColorFade` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriete | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |

#### Parameter blob 82 — `_ENABLEPINGPONGGLOW_ON, _ADDCOLORCONTRASTTOGGLE_ON, _ENABLEADDCOLOR_ON, _ENABLESHINE_ON, _ENABLEHOLOGRAM_ON`

`cb0 = $Globals` (352 octets)

| offset | propriete | dim |
|---:|---|---:|
| 80 | `_MainTex_TexelSize` | 4 |
| 104 | `_PixelsPerUnit` | 1 |
| 120 | `_HologramDistortionSpeed` | 1 |
| 124 | `_HologramDistortionDensity` | 1 |
| 128 | `_HologramDistortionScale` | 1 |
| 132 | `_HologramDistortionOffset` | 1 |
| 136 | `_HologramFade` | 1 |
| 144 | `_PingPongGlowFrom` | 4 |
| 160 | `_PingPongGlowTo` | 4 |
| 176 | `_PingPongGlowFrequency` | 1 |
| 180 | `_PingPongGlowFade` | 1 |
| 184 | `_PingPongGlowContrast` | 1 |
| 192 | `_HologramTint` | 4 |
| 208 | `_HologramContrast` | 1 |
| 212 | `_HologramLineSpeed` | 1 |
| 216 | `_HologramLineFrequency` | 1 |
| 220 | `_HologramLineGap` | 1 |
| 224 | `_HologramMinAlpha` | 1 |
| 228 | `_ShineSaturation` | 1 |
| 232 | `_ShineContrast` | 1 |
| 240 | `_ShineColor` | 4 |
| 256 | `_ShineRotation` | 1 |
| 260 | `_ShineFrequency` | 1 |
| 264 | `_ShineSpeed` | 1 |
| 268 | `_ShineWidth` | 1 |
| 272 | `_ShineFade` | 1 |
| 304 | `_AddColorColor` | 4 |
| 336 | `_AddColorContrast` | 1 |
| 340 | `_AddColorFade` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriete | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |
| 128 | `unity_OrthoParams` | 4 |

#### Parameter blob 83 — `_ENABLEPINGPONGGLOW_ON, _ADDCOLORCONTRASTTOGGLE_ON, _ENABLEADDCOLOR_ON, _ENABLEINNEROUTLINE_ON`

`cb0 = $Globals` (288 octets)

| offset | propriete | dim |
|---:|---|---:|
| 80 | `_MainTex_TexelSize` | 4 |
| 128 | `_InnerOutlineColor` | 4 |
| 152 | `_InnerOutlineFade` | 1 |
| 184 | `_InnerOutlineWidth` | 1 |
| 192 | `_PingPongGlowFrom` | 4 |
| 208 | `_PingPongGlowTo` | 4 |
| 224 | `_PingPongGlowFrequency` | 1 |
| 228 | `_PingPongGlowFade` | 1 |
| 232 | `_PingPongGlowContrast` | 1 |
| 240 | `_AddColorColor` | 4 |
| 272 | `_AddColorContrast` | 1 |
| 276 | `_AddColorFade` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriete | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |

#### Parameter blob 84 — `UNITY_UI_CLIP_RECT`

`cb0 = $Globals` (128 octets)

| offset | propriete | dim |
|---:|---|---:|
| 64 | `_ClipRect` | 4 |

#### Parameter blob 85 — `UNITY_UI_CLIP_RECT, _ENABLESHINE_ON, _ENABLEBRIGHTNESS_ON`

`cb0 = $Globals` (208 octets)

| offset | propriete | dim |
|---:|---|---:|
| 64 | `_ClipRect` | 4 |
| 80 | `_MainTex_TexelSize` | 4 |
| 104 | `_PixelsPerUnit` | 1 |
| 120 | `_Brightness` | 1 |
| 124 | `_ShineSaturation` | 1 |
| 128 | `_ShineContrast` | 1 |
| 144 | `_ShineColor` | 4 |
| 160 | `_ShineRotation` | 1 |
| 164 | `_ShineFrequency` | 1 |
| 168 | `_ShineSpeed` | 1 |
| 172 | `_ShineWidth` | 1 |
| 176 | `_ShineFade` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriete | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |

#### Parameter blob 86 — `UNITY_UI_CLIP_RECT, _ENABLEPINGPONGGLOW_ON`

`cb0 = $Globals` (176 octets)

| offset | propriete | dim |
|---:|---|---:|
| 64 | `_ClipRect` | 4 |
| 128 | `_PingPongGlowFrom` | 4 |
| 144 | `_PingPongGlowTo` | 4 |
| 160 | `_PingPongGlowFrequency` | 1 |
| 164 | `_PingPongGlowFade` | 1 |
| 168 | `_PingPongGlowContrast` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriete | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |

#### Parameter blob 87 — `UNITY_UI_CLIP_RECT, _ADDCOLORCONTRASTTOGGLE_ON, _ENABLEADDCOLOR_ON`

`cb0 = $Globals` (176 octets)

| offset | propriete | dim |
|---:|---|---:|
| 64 | `_ClipRect` | 4 |
| 128 | `_AddColorColor` | 4 |
| 160 | `_AddColorContrast` | 1 |
| 164 | `_AddColorFade` | 1 |

#### Parameter blob 88 — `UNITY_UI_CLIP_RECT, _ADDCOLORCONTRASTTOGGLE_ON, _ENABLESHINE_ON`

`cb0 = $Globals` (192 octets)

| offset | propriete | dim |
|---:|---|---:|
| 64 | `_ClipRect` | 4 |
| 80 | `_MainTex_TexelSize` | 4 |
| 104 | `_PixelsPerUnit` | 1 |
| 120 | `_ShineSaturation` | 1 |
| 124 | `_ShineContrast` | 1 |
| 128 | `_ShineColor` | 4 |
| 144 | `_ShineRotation` | 1 |
| 148 | `_ShineFrequency` | 1 |
| 152 | `_ShineSpeed` | 1 |
| 156 | `_ShineWidth` | 1 |
| 160 | `_ShineFade` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriete | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |

#### Parameter blob 89 — `UNITY_UI_CLIP_RECT, _ADDCOLORCONTRASTTOGGLE_ON, _ENABLEADDCOLOR_ON, _ENABLESHINE_ON`

`cb0 = $Globals` (240 octets)

| offset | propriete | dim |
|---:|---|---:|
| 64 | `_ClipRect` | 4 |
| 80 | `_MainTex_TexelSize` | 4 |
| 104 | `_PixelsPerUnit` | 1 |
| 120 | `_ShineSaturation` | 1 |
| 124 | `_ShineContrast` | 1 |
| 128 | `_ShineColor` | 4 |
| 144 | `_ShineRotation` | 1 |
| 148 | `_ShineFrequency` | 1 |
| 152 | `_ShineSpeed` | 1 |
| 156 | `_ShineWidth` | 1 |
| 160 | `_ShineFade` | 1 |
| 192 | `_AddColorColor` | 4 |
| 224 | `_AddColorContrast` | 1 |
| 228 | `_AddColorFade` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriete | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |

#### Parameter blob 90 — `UNITY_UI_CLIP_RECT, _ADDCOLORCONTRASTTOGGLE_ON, _ENABLEHOLOGRAM_ON`

`cb0 = $Globals` (192 octets)

| offset | propriete | dim |
|---:|---|---:|
| 64 | `_ClipRect` | 4 |
| 80 | `_MainTex_TexelSize` | 4 |
| 120 | `_HologramDistortionSpeed` | 1 |
| 124 | `_HologramDistortionDensity` | 1 |
| 128 | `_HologramDistortionScale` | 1 |
| 132 | `_HologramDistortionOffset` | 1 |
| 136 | `_HologramFade` | 1 |
| 144 | `_HologramTint` | 4 |
| 160 | `_HologramContrast` | 1 |
| 164 | `_HologramLineSpeed` | 1 |
| 168 | `_HologramLineFrequency` | 1 |
| 172 | `_HologramLineGap` | 1 |
| 176 | `_HologramMinAlpha` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriete | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |
| 128 | `unity_OrthoParams` | 4 |

#### Parameter blob 91 — `UNITY_UI_CLIP_RECT, _ADDCOLORCONTRASTTOGGLE_ON, _ENABLEADDCOLOR_ON, _ENABLEGLITCH_ON, _ENABLEHOLOGRAM_ON`

`cb0 = $Globals` (304 octets)

| offset | propriete | dim |
|---:|---|---:|
| 64 | `_ClipRect` | 4 |
| 80 | `_MainTex_TexelSize` | 4 |
| 104 | `_PixelsPerUnit` | 1 |
| 120 | `_HologramDistortionSpeed` | 1 |
| 124 | `_HologramDistortionDensity` | 1 |
| 128 | `_HologramDistortionScale` | 1 |
| 132 | `_HologramDistortionOffset` | 1 |
| 136 | `_HologramFade` | 1 |
| 144 | `_GlitchDistortionSpeed` | 2 |
| 152 | `_GlitchDistortionScale` | 2 |
| 160 | `_GlitchDistortion` | 2 |
| 168 | `_GlitchMaskSpeed` | 2 |
| 176 | `_GlitchMaskScale` | 2 |
| 184 | `_GlitchMaskMin` | 1 |
| 188 | `_GlitchFade` | 1 |
| 192 | `_HologramTint` | 4 |
| 208 | `_HologramContrast` | 1 |
| 212 | `_HologramLineSpeed` | 1 |
| 216 | `_HologramLineFrequency` | 1 |
| 220 | `_HologramLineGap` | 1 |
| 224 | `_HologramMinAlpha` | 1 |
| 228 | `_GlitchBrightness` | 1 |
| 232 | `_GlitchNoiseSpeed` | 2 |
| 240 | `_GlitchNoiseScale` | 2 |
| 248 | `_GlitchHueSpeed` | 1 |
| 256 | `_AddColorColor` | 4 |
| 288 | `_AddColorContrast` | 1 |
| 292 | `_AddColorFade` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriete | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |
| 128 | `unity_OrthoParams` | 4 |

#### Parameter blob 92 — `UNITY_UI_CLIP_RECT, _ADDCOLORCONTRASTTOGGLE_ON, _ENABLEADDCOLOR_ON, _ENABLEINNEROUTLINE_ON`

`cb0 = $Globals` (240 octets)

| offset | propriete | dim |
|---:|---|---:|
| 64 | `_ClipRect` | 4 |
| 80 | `_MainTex_TexelSize` | 4 |
| 128 | `_InnerOutlineColor` | 4 |
| 152 | `_InnerOutlineFade` | 1 |
| 184 | `_InnerOutlineWidth` | 1 |
| 192 | `_AddColorColor` | 4 |
| 224 | `_AddColorContrast` | 1 |
| 228 | `_AddColorFade` | 1 |

#### Parameter blob 93 — `UNITY_UI_CLIP_RECT, _ADDCOLORCONTRASTTOGGLE_ON, _ENABLEADDCOLOR_ON, _ENABLEGLITCH_ON, _ENABLEHOLOGRAM_ON, _ENABLEPIXELATE_ON`

`cb0 = $Globals` (320 octets)

| offset | propriete | dim |
|---:|---|---:|
| 64 | `_ClipRect` | 4 |
| 80 | `_MainTex_TexelSize` | 4 |
| 104 | `_PixelsPerUnit` | 1 |
| 120 | `_HologramDistortionSpeed` | 1 |
| 124 | `_HologramDistortionDensity` | 1 |
| 128 | `_HologramDistortionScale` | 1 |
| 132 | `_HologramDistortionOffset` | 1 |
| 136 | `_HologramFade` | 1 |
| 144 | `_GlitchDistortionSpeed` | 2 |
| 152 | `_GlitchDistortionScale` | 2 |
| 160 | `_GlitchDistortion` | 2 |
| 168 | `_GlitchMaskSpeed` | 2 |
| 176 | `_GlitchMaskScale` | 2 |
| 184 | `_GlitchMaskMin` | 1 |
| 188 | `_GlitchFade` | 1 |
| 192 | `_PixelatePixelDensity` | 1 |
| 196 | `_PixelatePixelsPerUnit` | 1 |
| 200 | `_PixelateFade` | 1 |
| 208 | `_HologramTint` | 4 |
| 224 | `_HologramContrast` | 1 |
| 228 | `_HologramLineSpeed` | 1 |
| 232 | `_HologramLineFrequency` | 1 |
| 236 | `_HologramLineGap` | 1 |
| 240 | `_HologramMinAlpha` | 1 |
| 244 | `_GlitchBrightness` | 1 |
| 248 | `_GlitchNoiseSpeed` | 2 |
| 256 | `_GlitchNoiseScale` | 2 |
| 264 | `_GlitchHueSpeed` | 1 |
| 272 | `_AddColorColor` | 4 |
| 304 | `_AddColorContrast` | 1 |
| 308 | `_AddColorFade` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriete | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |
| 128 | `unity_OrthoParams` | 4 |

#### Parameter blob 94 — `UNITY_UI_CLIP_RECT, _ADDCOLORCONTRASTTOGGLE_ON, _ENABLEHOLOGRAM_ON, _ENABLESATURATION_ON, _ENABLEPIXELATE_ON`

`cb0 = $Globals` (208 octets)

| offset | propriete | dim |
|---:|---|---:|
| 64 | `_ClipRect` | 4 |
| 80 | `_MainTex_TexelSize` | 4 |
| 120 | `_HologramDistortionSpeed` | 1 |
| 124 | `_HologramDistortionDensity` | 1 |
| 128 | `_HologramDistortionScale` | 1 |
| 132 | `_HologramDistortionOffset` | 1 |
| 136 | `_HologramFade` | 1 |
| 140 | `_PixelatePixelDensity` | 1 |
| 144 | `_PixelatePixelsPerUnit` | 1 |
| 148 | `_PixelateFade` | 1 |
| 152 | `_Saturation` | 1 |
| 160 | `_HologramTint` | 4 |
| 176 | `_HologramContrast` | 1 |
| 180 | `_HologramLineSpeed` | 1 |
| 184 | `_HologramLineFrequency` | 1 |
| 188 | `_HologramLineGap` | 1 |
| 192 | `_HologramMinAlpha` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriete | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |
| 128 | `unity_OrthoParams` | 4 |

#### Parameter blob 95 — `UNITY_UI_CLIP_RECT, _ENABLEPINGPONGGLOW_ON, _ADDCOLORCONTRASTTOGGLE_ON, _ENABLEADDCOLOR_ON`

`cb0 = $Globals` (224 octets)

| offset | propriete | dim |
|---:|---|---:|
| 64 | `_ClipRect` | 4 |
| 128 | `_PingPongGlowFrom` | 4 |
| 144 | `_PingPongGlowTo` | 4 |
| 160 | `_PingPongGlowFrequency` | 1 |
| 164 | `_PingPongGlowFade` | 1 |
| 168 | `_PingPongGlowContrast` | 1 |
| 176 | `_AddColorColor` | 4 |
| 208 | `_AddColorContrast` | 1 |
| 212 | `_AddColorFade` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriete | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |

#### Parameter blob 96 — `UNITY_UI_CLIP_RECT, _ENABLEPINGPONGGLOW_ON, _ADDCOLORCONTRASTTOGGLE_ON, _ENABLEADDCOLOR_ON, _ENABLESHINE_ON, _ENABLEHOLOGRAM_ON`

`cb0 = $Globals` (352 octets)

| offset | propriete | dim |
|---:|---|---:|
| 64 | `_ClipRect` | 4 |
| 80 | `_MainTex_TexelSize` | 4 |
| 104 | `_PixelsPerUnit` | 1 |
| 120 | `_HologramDistortionSpeed` | 1 |
| 124 | `_HologramDistortionDensity` | 1 |
| 128 | `_HologramDistortionScale` | 1 |
| 132 | `_HologramDistortionOffset` | 1 |
| 136 | `_HologramFade` | 1 |
| 144 | `_PingPongGlowFrom` | 4 |
| 160 | `_PingPongGlowTo` | 4 |
| 176 | `_PingPongGlowFrequency` | 1 |
| 180 | `_PingPongGlowFade` | 1 |
| 184 | `_PingPongGlowContrast` | 1 |
| 192 | `_HologramTint` | 4 |
| 208 | `_HologramContrast` | 1 |
| 212 | `_HologramLineSpeed` | 1 |
| 216 | `_HologramLineFrequency` | 1 |
| 220 | `_HologramLineGap` | 1 |
| 224 | `_HologramMinAlpha` | 1 |
| 228 | `_ShineSaturation` | 1 |
| 232 | `_ShineContrast` | 1 |
| 240 | `_ShineColor` | 4 |
| 256 | `_ShineRotation` | 1 |
| 260 | `_ShineFrequency` | 1 |
| 264 | `_ShineSpeed` | 1 |
| 268 | `_ShineWidth` | 1 |
| 272 | `_ShineFade` | 1 |
| 304 | `_AddColorColor` | 4 |
| 336 | `_AddColorContrast` | 1 |
| 340 | `_AddColorFade` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriete | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |
| 128 | `unity_OrthoParams` | 4 |

#### Parameter blob 97 — `UNITY_UI_CLIP_RECT, _ENABLEPINGPONGGLOW_ON, _ADDCOLORCONTRASTTOGGLE_ON, _ENABLEADDCOLOR_ON, _ENABLEINNEROUTLINE_ON`

`cb0 = $Globals` (288 octets)

| offset | propriete | dim |
|---:|---|---:|
| 64 | `_ClipRect` | 4 |
| 80 | `_MainTex_TexelSize` | 4 |
| 128 | `_InnerOutlineColor` | 4 |
| 152 | `_InnerOutlineFade` | 1 |
| 184 | `_InnerOutlineWidth` | 1 |
| 192 | `_PingPongGlowFrom` | 4 |
| 208 | `_PingPongGlowTo` | 4 |
| 224 | `_PingPongGlowFrequency` | 1 |
| 228 | `_PingPongGlowFade` | 1 |
| 232 | `_PingPongGlowContrast` | 1 |
| 240 | `_AddColorColor` | 4 |
| 272 | `_AddColorContrast` | 1 |
| 276 | `_AddColorFade` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriete | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |
