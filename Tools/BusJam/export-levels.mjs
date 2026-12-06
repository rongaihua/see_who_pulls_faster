// 从网页版 bus-jam 工程导出 Unity 用的 levels.json。
// 用法（在 Unity 工程根目录）：
//   node Tools/BusJam/export-levels.mjs <bus-jam 工程根目录> [输出 json]
// 例：
//   node Tools/BusJam/export-levels.mjs D:/Work/MyProjects/bus-jam
import fs from 'fs';
import path from 'path';

const root = process.argv[2];
if (!root) {
  console.error('usage: node Tools/BusJam/export-levels.mjs <bus-jam root> [out json]');
  process.exit(1);
}

const out = process.argv[3] || path.join(
  process.cwd(), 'Assets', 'Games', 'BusJam', 'Resources', 'BusJam', 'Levels', 'levels.json');

const url = 'file:///' + root.replace(/\\/g, '/').replace(/\/+$/, '') + '/site/js/levels.js';
const { LEVELS } = await import(url);

const levels = LEVELS.map((lv, i) => ({
  number: i + 1,
  w: lv.w,
  h: lv.h,
  shape: lv.shape,
  ring: lv.ring.map(c => (c < 0 ? '.' : String(c))).join(''),
  streams: lv.streams.map(q => q.join('')),
  vehicles: lv.vehicles.map(v => ({
    x: v.x, y: v.y, dir: v.dir, len: v.len, seats: v.seats, color: v.color, mystery: v.m ? 1 : 0,
  })),
}));

const payload = { levels };
fs.mkdirSync(path.dirname(out), { recursive: true });
fs.writeFileSync(out, JSON.stringify(payload));

const riders = levels.map(l =>
  l.ring.split('').filter(c => c !== '.').length + l.streams.reduce((a, q) => a + q.length, 0));
console.log('levels', levels.length, 'bytes', fs.statSync(out).size);
console.log('vehicles', Math.min(...levels.map(l => l.vehicles.length)), '-',
  Math.max(...levels.map(l => l.vehicles.length)));
console.log('riders', Math.min(...riders), '-', Math.max(...riders));
