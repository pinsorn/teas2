// tools/golden-capture/normalize.mjs
const DROP = new Set(['id', 'companyId', 'createdAt', 'updatedAt', 'postedAt', 'version', 'rowVersion', 'traceId', 'createdBy', 'updatedBy']);
const DATE = /^\d{4}-\d{2}-\d{2}$/;
const DOCNO = /^\d{2}-\d{4}-([A-Z]{2,5})(?:-[A-Z0-9-]+)?-\d{4,6}$/;

const dayDiff = (a, b) => Math.round((Date.parse(b) - Date.parse(a)) / 86400000);

function normValue(v, ctx) {
  if (typeof v !== 'string') return v;
  if (DATE.test(v)) { const d = dayDiff(ctx.runDate, v); return `D${d >= 0 ? '+' : ''}${d}`; }
  const m = v.match(DOCNO);
  if (m) {
    const prefix = m[1];
    if (!ctx.series.has(v)) {
      const n = [...ctx.series.values()].filter((x) => x.startsWith(`{${prefix}}#`)).length + 1;
      ctx.series.set(v, `{${prefix}}#${n}`);
    }
    return ctx.series.get(v);
  }
  return v;
}

export function normalize(value, ctx) {
  if (Array.isArray(value)) return value.map((x) => normalize(x, ctx));
  if (value && typeof value === 'object') {
    const out = {};
    for (const [k, v] of Object.entries(value)) {
      if (DROP.has(k) || k.endsWith('Id') && typeof v === 'number') continue;
      out[k] = normalize(v, ctx);
    }
    return out;
  }
  return normValue(value, ctx);
}
