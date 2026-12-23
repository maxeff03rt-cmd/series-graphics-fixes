// Copyright (C) 2026 the Kelvaroq contributors.
// SPDX-License-Identifier: GPL-3.0-or-later

// A simple diamond for the independent build.
pub(super) fn raster(height: f32) -> (u32, u32, Vec<u8>) {
    let size = height.max(1.).round() as u32;
    let mut pixels = Vec::with_capacity((size * size) as usize);
    for y in 0..size {
        for x in 0..size {
            let d = (2*x + 1).abs_diff(size) + (2*y + 1).abs_diff(size);
            pixels.push(if d < size { 255 } else if d == size { 128 } else { 0 });
        }
    }
    (size, size, pixels)
}
