#!/bin/bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
cd "$SCRIPT_DIR"

RED='\033[0;31m'
GREEN='\033[0;32m'
NC='\033[0m'

# ---- 配置 ----
SOURCE="https://api.nuget.org/v3/index.json"
NUPKG_DIR="./nupkgs"
CSPROJ="git-sdk-core.csproj"

# ---- 参数解析 ----
if [[ $# -lt 1 ]]; then
    echo "用法: $0 <api-key> [version]"
    echo "  api-key   NuGet API Key（必填）"
    echo "  version   版本号（可选，默认从 csproj 读取）"
    echo ""
    echo "示例:"
    echo "  $0 oy2xxxxxxx"
    echo "  $0 oy2xxxxxxx 1.0.1"
    exit 1
fi

API_KEY="$1"
VERSION="${2:-}"

if [[ -z "$VERSION" ]]; then
    VERSION=$(sed -n 's/.*<Version>\(.*\)<\/Version>.*/\1/p' "$CSPROJ" | head -1)
fi

if [[ -z "$VERSION" ]]; then
    echo -e "${RED}错误: 无法获取版本号${NC}"
    exit 1
fi

PACKAGE_ID=$(sed -n 's/.*<PackageId>\(.*\)<\/PackageId>.*/\1/p' "$CSPROJ" | head -1)
NUPKG="$NUPKG_DIR/${PACKAGE_ID}.${VERSION}.nupkg"

echo "============================================"
echo " 发布 ${PACKAGE_ID} v${VERSION}"
echo " 目标: ${SOURCE}"
echo "============================================"

# ---- 清理旧包 ----
rm -rf "$NUPKG_DIR"

# ---- 打包 ----
echo -e "\n📦 打包中..."
dotnet pack -c Release -o "$NUPKG_DIR" "$CSPROJ"

if [[ ! -f "$NUPKG" ]]; then
    echo -e "${RED}错误: 打包失败，未生成 ${NUPKG}${NC}"
    exit 1
fi

echo -e "${GREEN}✅ 打包完成: ${NUPKG}${NC}"

# ---- 推送 ----
echo -e "\n🚀 推送中..."
dotnet nuget push "$NUPKG" \
    --api-key "$API_KEY" \
    --source "$SOURCE" \
    --skip-duplicate

echo -e "\n${GREEN}✅ 发布成功!${NC}"
echo "   查看: https://www.nuget.org/packages/${PACKAGE_ID}"
