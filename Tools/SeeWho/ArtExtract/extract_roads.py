# -*- coding: utf-8 -*-
"""把缓存里已经下全的轨道整图拷进工程。

用法：
    python extract_roads.py <gamecaches/level 目录> <工程 Assets 目录>

只收能单独铺上一整条路的图。图集里的弯道块、路肩对不上整条跑道，不拷。
文件名 track_<皮肤>_<跑道号>.png，皮肤是关卡的 bgStyle。
"""

import hashlib
import os
import shutil
import sys

# (皮肤, 跑道号, 缓存文件名)。对应 level 包里的 road/<皮肤>/roadTop<跑道号>
TRACKS = (
    (1, 2, "179445863982444.png"),
    (1, 4, "179445835415921.png"),
    (1, 5, "179445849047432.png"),
    (1, 22, "179445959207255.png"),
    (3, 5, "1794286603451117.png"),
    (3, 7, "179444998504763.png"),
    (4, 5, "179453708874221.png"),
)


def write_meta(path):
    """按 Sprite、Clamp、关 mipmap 写一份 meta，和编辑器导入规则一致。"""
    guid = hashlib.md5(("seewho/roads/" + os.path.basename(path)).encode("utf-8")).hexdigest()
    text = """fileFormatVersion: 2
guid: %s
TextureImporter:
  internalIDToNameTable: []
  externalObjects: {}
  serializedVersion: 13
  mipmaps:
    mipMapMode: 0
    enableMipMap: 0
    sRGBTexture: 1
    linearTexture: 0
    fadeOut: 0
    borderMipMap: 0
    mipMapsPreserveCoverage: 0
    alphaTestReferenceValue: 0.5
    mipMapFadeDistanceStart: 1
    mipMapFadeDistanceEnd: 3
  bumpmap:
    convertToNormalMap: 0
    externalNormalMap: 0
    heightScale: 0.25
    normalMapFilter: 0
    flipGreenChannel: 0
  isReadable: 0
  streamingMipmaps: 0
  streamingMipmapsPriority: 0
  vTOnly: 0
  ignoreMipmapLimit: 0
  grayScaleToAlpha: 0
  generateCubemap: 6
  cubemapConvolution: 0
  seamlessCubemap: 0
  textureFormat: 1
  maxTextureSize: 2048
  textureSettings:
    serializedVersion: 2
    filterMode: 1
    aniso: 1
    mipBias: 0
    wrapU: 0
    wrapV: 0
    wrapW: 0
  nPOTScale: 0
  lightmap: 0
  compressionQuality: 50
  spriteMode: 1
  spriteExtrude: 1
  spriteMeshType: 1
  alignment: 0
  spritePivot: {x: 0.5, y: 0.5}
  spritePixelsToUnits: 100
  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
  spriteGenerateFallbackPhysicsShape: 1
  alphaUsage: 1
  alphaIsTransparency: 1
  spriteTessellationDetail: -1
  textureType: 8
  textureShape: 1
  singleChannelComponent: 0
  flipbookRows: 1
  flipbookColumns: 1
  maxTextureSizeSet: 0
  compressionQualitySet: 0
  textureFormatSet: 0
  ignorePngGamma: 0
  applyGammaDecoding: 0
  swizzle: 50462976
  cookieLightType: 0
  platformSettings:
  - serializedVersion: 3
    buildTarget: DefaultTexturePlatform
    maxTextureSize: 2048
    resizeAlgorithm: 0
    textureFormat: -1
    textureCompression: 0
    compressionQuality: 50
    crunchedCompression: 0
    allowsAlphaSplitting: 0
    overridden: 0
    ignorePlatformSupport: 0
    androidETC2FallbackOverride: 0
    forceMaximumCompressionQuality_BC6H_BC7: 0
  spriteSheet:
    serializedVersion: 2
    sprites: []
    outline: []
    physicsShape: []
    bones: []
    spriteID: 
    internalID: 0
    vertices: []
    indices: 
    edges: []
    weights: []
    secondaryTextures: []
    nameFileIdTable: {}
  mipmapLimitGroupName: 
  pSDRemoveMatte: 0
  userData: 
  assetBundleName: 
  assetBundleVariant: 
""" % guid
    with open(path + ".meta", "w", encoding="utf-8", newline="\n") as handle:
        handle.write(text)


def main():
    if len(sys.argv) < 3:
        print(__doc__)
        return 1

    level_dir = sys.argv[1]
    assets_dir = sys.argv[2]
    out_dir = os.path.join(assets_dir, "Games", "SeeWho", "Resources", "SeeWho", "Art", "Roads")
    os.makedirs(out_dir, exist_ok=True)

    count = 0
    for skin, road_id, name in TRACKS:
        source = os.path.join(level_dir, name)
        if not os.path.isfile(source):
            print("缺少 " + name)
            continue
        dest = os.path.join(out_dir, "track_%d_%d.png" % (skin, road_id))
        shutil.copyfile(source, dest)
        write_meta(dest)
        count += 1
        print("track_%d_%d  %s" % (skin, road_id, name))

    print("拷贝 %d 张轨道图" % count)
    return 0


if __name__ == "__main__":
    sys.exit(main())
