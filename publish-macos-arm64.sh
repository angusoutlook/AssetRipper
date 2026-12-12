#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT="$ROOT_DIR/Source/AssetRipper.GUI.Free/AssetRipper.GUI.Free.csproj"
OUTPUT_DIR="$ROOT_DIR/builds/macos-arm64"

dotnet_version="$(dotnet --version)"
if [[ "${dotnet_version%%.*}" != "11" ]]; then
	echo "错误：需要 .NET 11 SDK，当前为 $dotnet_version" >&2
	exit 1
fi

echo "发布 AssetRipper (macOS arm64)..."
echo "输出目录：$OUTPUT_DIR"

rm -rf "$OUTPUT_DIR"
mkdir -p "$OUTPUT_DIR"

dotnet publish "$PROJECT" \
	-c Release \
	-r osx-arm64 \
	-o "$OUTPUT_DIR"

echo "发布完成：$OUTPUT_DIR"
