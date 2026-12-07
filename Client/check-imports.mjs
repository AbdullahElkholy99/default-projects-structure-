// Usage (from the Client folder):  node check-imports.mjs [paths...]
// Default paths: the Weekly Plan feature files. Checks relative imports resolve to a real file,
// and that every named/default import is actually exported by the target file.
import fs from "node:fs";
import path from "node:path";

const roots = process.argv.slice(2);
if (!roots.length) roots.push("src/pages/WeeklyPlan", "src/pages/PlanApprovals", "src/App.jsx", "src/components/Sidebar.jsx", "src/routers");
const EXT = [".js", ".jsx", ".json"];
const files = [];
const walk = (p) => {
  if (!fs.existsSync(p)) return;
  const st = fs.statSync(p);
  if (st.isDirectory()) fs.readdirSync(p).forEach((f) => walk(path.join(p, f)));
  else if (/\.(jsx?|mjs)$/.test(p)) files.push(p);
};
roots.forEach(walk);

const resolveRel = (from, spec) => {
  const base = path.resolve(path.dirname(from), spec);
  const c = [base, ...EXT.map((e) => base + e), ...EXT.map((e) => path.join(base, "index" + e))];
  return c.find((f) => fs.existsSync(f) && fs.statSync(f).isFile());
};
const exportsOf = (file) => {
  const src = fs.readFileSync(file, "utf8");
  const names = new Set(); let def = false, star = false;
  for (const m of src.matchAll(/export\s+(?:async\s+)?(?:const|let|var|function\*?|class)\s+([A-Za-z0-9_$]+)/g)) names.add(m[1]);
  for (const m of src.matchAll(/export\s*\{([\s\S]*?)\}/g))
    m[1].split(",").map((s) => s.trim()).filter(Boolean).forEach((s) => {
      const parts = s.split(/\s+as\s+/); const n = parts[parts.length - 1].trim();
      if (n === "default") def = true; else names.add(n);
    });
  if (/export\s+default\b/.test(src)) def = true;
  if (/export\s*\*\s*from/.test(src)) star = true;
  return { names, def, star };
};

let problems = 0;
const bad = (f, line, msg) => { problems++; console.log(`${f}:${line}  ${msg}`); };
for (const f of files) {
  const src = fs.readFileSync(f, "utf8");
  const lineOf = (i) => src.slice(0, i).split("\n").length;
  for (const m of src.matchAll(/(?:import|export)\s+([\s\S]*?)\s+from\s+["']([^"']+)["']/g)) {
    const spec = m[2];
    if (!spec.startsWith(".")) continue;
    const target = resolveRel(f, spec);
    const line = lineOf(m.index);
    if (!target) { bad(f, line, `cannot resolve "${spec}"`); continue; }
    if (!/\.jsx?$/.test(target)) continue;
    const ex = exportsOf(target);
    const clause = m[1].trim();
    if (clause.startsWith("*")) continue;
    const dm = clause.match(/^([A-Za-z0-9_$]+)\s*(?:,|$)/);
    if (dm && !clause.startsWith("{") && !ex.def && !ex.star) bad(f, line, `default import "${dm[1]}" but ${path.relative(".", target)} has no default export`);
    const nm = clause.match(/\{([\s\S]*)\}/);
    if (nm && !ex.star)
      nm[1].split(",").map((s) => s.trim()).filter(Boolean).forEach((s) => {
        const n = s.split(/\s+as\s+/)[0].trim();
        if (n !== "default" && !ex.names.has(n)) bad(f, line, `"${n}" is not exported by ${path.relative(".", target)}`);
      });
  }
}
console.log(problems ? `\n${problems} problem(s) in ${files.length} files` : `OK: ${files.length} files checked, no import problems`);
process.exit(problems ? 1 : 0);
