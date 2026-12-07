/**
 * Color consistency checker for the Client application.
 * 
 * Fails on:
 *   1. Hardcoded hex / rgb / rgba / hsl / hsla colors in Client/src (and index.html outside src/index.css)
 *   2. Tailwind arbitrary color values like bg-[#1e3a8a]
 *   3. Default Tailwind palette classes: bg-blue-600, text-gray-500, etc.
 * 
 * Ignores: node_modules, dist, asset files (svg, png, jpg, etc.)
 */

import { createReadStream } from "node:fs";
import { createInterface } from "node:readline";
import { resolve } from "node:path";
import { execSync } from "node:child_process";

// ---------- Configuration ----------
const PROJECT_ROOT = resolve("./");
const CLIENT_SRC = resolve(PROJECT_ROOT, "Client/src");
const INDEX_HTML = resolve(PROJECT_ROOT, "Client/index.html");
const IGNORE_DIRS = new Set(["node_modules", "dist"]);
const IGNORE_EXT = new Set([
  ".svg",
  ".png",
  ".jpg",
  ".jpeg",
  ".gif",
  ".ico",
  ".webp",
]);
const HEX_RE = /#(?:[0-9a-fA-F]{3}|[0-9a-fA-F]{6}|[0-9a-fA-F]{8})/g;
const RGB_RE = /rgba?\(\s*[\d\s%,]+\)/g;
const HSL_RE = /hsla?\(\s*[\d\s%,]+\)/g;
const NAMED_COLORS = new Set([
  "aliceblue",
  "antiquewhite",
  "aqua",
  "aquamarine",
  "azure",
  "beige",
  "bisque",
  "black",
  "blanchedalmond",
  "blue",
  "blueviolet",
  "brown",
  "burlywood",
  "cadetblue",
  "chartreuse",
  "chocolate",
  "coral",
  "cornflowerblue",
  "cornsilk",
  "crimson",
  "cyan",
  "darkblue",
  "darkcyan",
  "darkgoldenrod",
  "darkgray",
  "darkgreen",
  "darkgrey",
  "darkkhaki",
  "darkmagenta",
  "darkolivegreen",
  "darkorange",
  "darkorchid",
  "darkred",
  "darksalmon",
  "darkseagreen",
  "darkslateblue",
  "darkslategray",
  "darkslategrey",
  "darkturquoise",
  "darkviolet",
  "deeppink",
  "deepskyblue",
  "dimgray",
  "dimgrey",
  "dodgerblue",
  "firebrick",
  "floralwhite",
  "forestgreen",
  "fuchsia",
  "gainsboro",
  "ghostwhite",
  "gold",
  "goldenrod",
  "gray",
  "green",
  "greenyellow",
  "grey",
  "honeydew",
  "hotpink",
  "indianred",
  "indigo",
  "ivory",
  "khaki",
  "lavender",
  "lavenderblush",
  "lawngreen",
  "lemonchiffon",
  "lightblue",
  "lightcyan",
  "lightgoldenrodyellow",
  "lightgray",
  "lightgreen",
  "lightgrey",
  "lightpink",
  "lightsalmon",
  "lightseagreen",
  "lightskyblue",
  "lightslategray",
  "lightslategrey",
  "lightsteelblue",
  "lightyellow",
  "lime",
  "limegreen",
  "linen",
  "magenta",
  "maroon",
  "mediumaquamarine",
  "mediumblue",
  "mediumorchid",
  "mediumpurple",
  "mediumseagreen",
  "mediumslateblue",
  "mediumspringgreen",
  "mediumturquoise",
  "mediumvioletred",
  "mintcream",
  "mistyrose",
  "moccasin",
  "navajowhite",
  "oldlace",
  "olive",
  "olivedrab",
  "orange",
  "orangered",
  "orchid",
  "palegoldenrod",
  "palegreen",
  "paleturquoise",
  "palevioletred",
  "papayawhip",
  "peachpuff",
  "peru",
  "pink",
  "plum",
  "powderblue",
  "purple",
  "rebeccapurple",
  "red",
  "rosybrown",
  "royalblue",
  "saddlebrown",
  "salmon",
  "sandybrown",
  "seagreen",
  "seashell",
  "sienna",
  "silver",
  "skyblue",
  "slateblue",
  "slategray",
  "slategrey",
  "snow",
  "springgreen",
  "steelblue",
  "tan",
  "teal",
  "thistle",
  "tomato",
  "turquoise",
  "violet",
  "wheat",
  "white",
  "whitesmoke",
  "yellow",
  "yellowgreen",
]);
// ---------- Helpers ----------

/**
 * Check if a file path should be ignored.
 */
function shouldIgnore(path) {
  const parts = path.split("/");
  for (const dir of IGNORE_DIRS) {
    if (parts.includes(dir)) return true;
  }
  const ext = `.${path.split(".").pop()}`;
  if (IGNORE_EXT.has(ext)) return true;
  return false;
}

/**
 * Read file content as text.
 */
function readFile(path) {
  return new Promise((resolve, reject) => {
    try {
      const rl = createInterface({
        input: createReadStream(path, { encoding: "utf8" }),
      });
      let content = "";
      rl.on("line", (line) => (content += line + "\n"));
      rl.on("close", () => resolve(content));
      rl.on("error", (err) => reject(err));
    } catch (e) {
      reject(e);
    }
  });
}

/**
 * Check if content contains hardcoded colors (hex, rgb, hsl, named).
 * Excludes colors inside src/index.css.
 */
async function hasHardcodedColors(content, filePath) {
  // Skip src/index.css entirely
  if (filePath.includes("/src/index.css")) return false;

  // Check for named colors (case-insensitive)
  const lines = content.split("\n");
  for (const line of lines) {
    // Check for named colors (whole word match, case-insensitive)
    for (const named of NAMED_COLORS) {
      const regex = new RegExp(`\\b${named}\\b`, "i");
      if (regex.test(line)) {
        // Allow currentColor, inherit, transparent
        if (
          !regex.test("currentColor") &&
          !regex.test("inherit") &&
          !regex.test("transparent")
        ) {
          return true;
        }
      }
    }

    // Check for rgb/rgba/rgba
    if (RGB_RE.test(line)) {
      return true;
    }

    // Check for hsl/hsla
    if (HSL_RE.test(line)) {
      return true;
    }

    // Check for hex colors (3 or 6 or 8 digit, not var() references)
    // Exclude CSS var() references
    const hexMatches = line.match(/#(?:[0-9a-fA-F]{3}|[0-9a-fA-F]{6}|[0-9a-fA-F]{8})/g);
    if (hexMatches) {
      for (const match of hexMatches) {
        // Skip if it's part of a var() reference
        const before = line.substring(0, match.index);
        if (!/var\(--/.test(before)) {
          return true;
        }
      }
    }
  }
  return false;
}

/**
 * Check for Tailwind arbitrary colors: bg-[#...] or text-[#...] etc.
 */
function hasArbitraryTailwindColors(content) {
  // Pattern: bg-[#...], text-[#...], border-[#...], etc.
  const arbitraryColorPattern = /(?:bg|text|border|fill|stroke|background|color)\s*:\s*#\[[^\]]+\]/gi;
  if (arbitraryColorPattern.test(content)) return true;

  // Pattern: bg-#[...] in class attribute
  const classArbitraryPattern = /(?:bg|text|border|fill|stroke|background|color)=\s*["']?#\[[^\]]+\]?["']?/gi;
  if (classArbitraryPattern.test(content)) return true;

  return false;
}

/**
 * Check for default Tailwind palette classes: bg-blue-600, text-gray-500, etc.
 */
function hasDefaultTailwindPalette(content) {
  // Match classes like bg-blue-600, text-gray-500, border-red-500, etc.
  // But NOT: bg-primary, text-main, border-surface, etc. (semantic tokens)
  const defaultPalettePattern = /(?:bg|text|border|fill|stroke)-\w+-\d+/gi;
  // Filter out known semantic token mappings
  // We'll check if the match looks like a default palette class
  const matches = content.match(defaultPalettePattern);
  if (!matches) return false;

  // These are considered default palette classes if they match the pattern
  // and are NOT already mapped to semantic tokens in the codebase.
  // For the checker, we flag any match as potential issue.
  return true;
}
// ---------- Main ----------

async function main() {
  let hasErrors = false;
  const errors = [];

  // 1. Check Client/src files
  console.log("Checking Client/src/ for hardcoded colors...\n");

  async function walkDir(dirPath, relativePath = "") {
    const entries = await import("node:fs/promises")
      .then((mod) => mod.readdir(dirPath, { withFileTypes: true }))
      .catch(() => []);

    for (const entry of entries) {
      const fullPath = resolve(dirPath, entry.name);
      const newRelativePath =
        relativePath
          ? `${relativePath}/${entry.name}`
          : entry.name;

      if (entry.isDirectory()) {
        if (!shouldIgnore(newRelativePath)) {
          await walkDir(fullPath, newRelativePath);
        }
      } else if (entry.isFile()) {
        if (shouldIgnore(newRelativePath)) continue;

        try {
          const content = await readFile(fullPath);
          if (content.length === 0) continue;

          const hasColors = await hasHardcodedColors(
            content,
            newRelativePath,
          );

          if (hasColors) {
            errors.push({
              file: newRelativePath,
              type: "hardcoded-color",
            });
            hasErrors = true;
            console.error(`  ✗ ${newRelativePath}: contains hardcoded colors`);
          } else {
            // Also check for arbitrary Tailwind colors
            if (hasArbitraryTailwindColors(content)) {
              errors.push({
                file: newRelativePath,
                type: "arbitrary-tailwind-color",
              });
              hasErrors = true;
              console.error(
                `  ✗ ${newRelativePath}: contains arbitrary Tailwind colors`,
              );
            }
            // Check for default Tailwind palette classes
            else if (hasDefaultTailwindPalette(content)) {
              errors.push({
                file: newRelativePath,
                type: "default-tailwind-palette",
              });
              hasErrors = true;
              console.error(
                `  ✗ ${newRelativePath}: contains default Tailwind palette classes`,
              );
            }
          }
        } catch (err) {
          console.error(`Error reading ${newRelativePath}:`, err.message);
        }
      }
    }
  }

  await walkDir(CLIENT_SRC);

  // 2. Check index.html (outside src/index.css)
  console.log("\nChecking index.html...");
  try {
    const htmlContent = await readFile(INDEX_HTML);
    if (htmlContent.length > 0) {
      // Check for hardcoded colors in index.html
      const hasColors = await hasHardcodedColors(
        htmlContent,
        "index.html",
      );
      if (hasColors) {
        errors.push({
          file: "index.html",
          type: "hardcoded-color",
        });
        hasErrors = true;
        console.error("  ✗ index.html: contains hardcoded colors");
      } else {
        console.log("  ✓ index.html: no hardcoded colors");
      }
    }
  } catch (err) {
    console.error("Error reading index.html:", err.message);
  }

  // Summary
  console.log("\n" + "=".repeat(60));
  if (hasErrors) {
    console.error(`COLOR CHECK FAILED: ${errors.length} issues found:`);
    for (const err of errors) {
      console.error(`  - ${err.file} (${err.type})`);
    }
    process.exit(1);
  } else {
    console.log("ALL CHECKS PASSED: No hardcoded colors found.");
    process.exit(0);
  }
}

main().catch((err) => {
  console.error("Unexpected error:", err);
  process.exit(1);
});