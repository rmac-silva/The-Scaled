#!/usr/bin/env python3
"""
make_icon_variants.py

Takes pairs of images named:
    X.png          -> the icon
    X_outline.png  -> the outline for that icon

Both must be 256x256 with an alpha channel (transparent background).
The outline sits *below* the icon when overlapped.

For every pair found, produces three output files:
    X_large.png          256x256, icon composited on top of its outline
    X_small.png            94x94, icon only (no outline), resized
    X_small_outline.png     94x94, outline only, resized

Usage:
    python make_icon_variants.py INPUT_DIR [-o OUTPUT_DIR]

If -o/--output is omitted, outputs are written into INPUT_DIR.
"""

import argparse
import sys
from pathlib import Path

from PIL import Image

EXPECTED_SIZE = (256, 256)
SMALL_SIZE = (94, 94)


def find_pairs(input_dir: Path):
    """Find all X.png / X_outline.png pairs in input_dir.

    Returns a list of (base_name, icon_path, outline_path).
    """
    outline_files = sorted(input_dir.glob("*_outline.png"))
    pairs = []
    for outline_path in outline_files:
        base_name = outline_path.stem[: -len("_outline")]
        icon_path = input_dir / f"{base_name}.png"
        if not icon_path.exists():
            print(f"  [skip] no matching icon for {outline_path.name} "
                  f"(expected {icon_path.name})", file=sys.stderr)
            continue
        pairs.append((base_name, icon_path, outline_path))
    return pairs


def load_rgba(path: Path, expect_size=None) -> Image.Image:
    img = Image.open(path).convert("RGBA")
    if expect_size is not None and img.size != expect_size:
        print(f"  [warn] {path.name} is {img.size}, expected {expect_size} "
              f"- continuing anyway", file=sys.stderr)
    return img


def process_pair(base_name: str, icon_path: Path, outline_path: Path, out_dir: Path):
    icon = load_rgba(icon_path, EXPECTED_SIZE)
    outline = load_rgba(outline_path, EXPECTED_SIZE)

    # Make sure both are the same size before compositing (use the
    # outline's size as the canvas since it typically extends slightly
    # beyond the icon's edges).
    if icon.size != outline.size:
        icon = icon.resize(outline.size, Image.LANCZOS)

    # 1. Large image: icon on top of outline.
    large = Image.alpha_composite(outline, icon)
    large_path = out_dir / f"{base_name}_large.png"
    large.save(large_path)

    # 2. Small icon, no outline.
    small_icon = icon.resize(SMALL_SIZE, Image.LANCZOS)
    small_icon_path = out_dir / f"{base_name}_small.png"
    small_icon.save(small_icon_path)

    # 3. Small outline only.
    small_outline = outline.resize(SMALL_SIZE, Image.LANCZOS)
    small_outline_path = out_dir / f"{base_name}_small_outline.png"
    small_outline.save(small_outline_path)

    return large_path, small_icon_path, small_outline_path


def main():
    parser = argparse.ArgumentParser(description=__doc__,
                                      formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("input_dir", type=Path,
                         help="Directory containing X.png / X_outline.png pairs")
    parser.add_argument("-o", "--output", type=Path, default=None,
                         help="Output directory (defaults to input_dir)")
    args = parser.parse_args()

    input_dir = args.input_dir
    if not input_dir.is_dir():
        parser.error(f"{input_dir} is not a directory")

    out_dir = args.output or input_dir
    out_dir.mkdir(parents=True, exist_ok=True)

    pairs = find_pairs(input_dir)
    if not pairs:
        print(f"No X.png/X_outline.png pairs found in {input_dir}")
        return

    print(f"Found {len(pairs)} pair(s). Writing output to {out_dir}\n")
    for base_name, icon_path, outline_path in pairs:
        print(f"Processing '{base_name}'...")
        outputs = process_pair(base_name, icon_path, outline_path, out_dir)
        for p in outputs:
            print(f"  -> {p.name}")

    print("\nDone.")


if __name__ == "__main__":
    main()