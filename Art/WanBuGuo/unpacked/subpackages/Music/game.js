
	var global = (function () { return this })();	if (!global && typeof GameGlobal !== 'undefined') global = GameGlobal;	var pluginInfoMap = {};	;	global.requirePlugin = global.requirePlugin || function(path) {		    var position = path.indexOf('/');    		var alias = '';    		var pagePath = '';    		if (position !== -1) {    		    alias = path.substr(0, position);    		    pagePath = path.substr(position + 1, path.length);    		}    		else {    		    alias = path;    		}    		if (pluginInfoMap.hasOwnProperty(alias)) {    		    var realPath = '';    		    if (pagePath.length === 0) {    		        realPath =  '__plugin__/' + pluginInfoMap[alias].appid;    		        return require(realPath);    		    } else {    		        realPath = '__plugin__/' + pluginInfoMap[alias].appid + '/' + pagePath;    		        return require(realPath);    		    }    		}    		else {    		    console.error('not found alias: ', alias);    		    throw new Error('Plugin ' + alias + ' is not defined.')    		}	};	define("subpackages/Music/game.js", function(require, module, exports){ 			
"use strict";

var _defineProperty2 = require("../../@babel/runtime/helpers/defineProperty");
var a = Math.log,
  b = Math.pow,
  c = Math.floor,
  d = Math.random,
  e = Math.exp,
  f = Math.abs,
  g = Math.round,
  h = Math.E,
  i = Math.LN10,
  j = Math.LN2,
  k = Math.LOG10E,
  l = Math.PI,
  m = Math.SQRT1_2,
  n = Math.SQRT2;
var o = 88,
  p = 33,
  q = 99,
  r = 75,
  s = 33,
  t = 20,
  u = 65,
  v = 78,
  w = 6,
  x = 67,
  y = 42,
  z = 56,
  A = 12,
  B = 39,
  C = 90,
  D = 16,
  E = 97,
  F = 4,
  G = 63,
  H = 26,
  I = 39,
  J = 59,
  K = 35,
  L = 81,
  M = 77,
  N = 80,
  O = 55,
  P = 79,
  Q = 85,
  R = 29,
  S = 45,
  T = 64,
  U = 41,
  V = 15,
  W = 38,
  X = 3,
  Y = 6,
  Z = 16,
  _0 = 97,
  _1 = 32,
  _2 = 55,
  _3 = 68,
  _4 = 44,
  _5 = 90,
  _6 = 93,
  _7 = 96,
  _8 = 13,
  _9 = 99,
  ba = 10,
  bb = 84,
  bc = 20,
  bd = 98,
  be = 26,
  bf = 57,
  bg = 56,
  bh = 56,
  bi = 34,
  bj = 4,
  bk = 89,
  bl = 22,
  bm = 90,
  bn = 67,
  bo = 28,
  bp = 53,
  bq = 79,
  br = 33,
  bs = 97,
  bt = 84,
  bu = 58,
  bv = 31,
  bw = 8,
  bx = 56,
  by = 43,
  bz = 57,
  bA = 2,
  bB = 28,
  bC = 87,
  bD = 83,
  bE = 20,
  bF = 98;
var bG = c((bp + _7 + 33 + 78) / 4) >= c(e((a(p) + a(_7) + a(v) + a(bp)) / 4)),
  bH = c((84 + 32 + 16) / 3) >= c(e((a(16) + a(32) + a(84)) / 3)),
  bI = 90 * _5 + 80 * 80 + A * A >= _5 * N + N * A + A * _5,
  bJ = g(2 * a(f(43 * 43 + be * E))) <= g(a(43 * by + be * be) + a(97 * 97 + by * by)),
  bK = g(2 * a(f(u * u + 98 * 33))) <= g(a(98 * bd + u * u) + a(65 * u + p * 33)),
  bL = V * V + 83 * 83 + 42 * 42 + _9 * 99 < 15 * y + bD * _9 + _9 * V + 42 * bD,
  bM = g(2 * a(f(35 * bp + 39 * 80))) > g(a(K * K + 39 * I) + a(N * 80 + 53 * bp)),
  bN = 68 * 68 + bo * bo + Y * 6 + 56 * 56 < Y * 28 + _3 * 6 + 28 * bh + bh * 68,
  bO = c((87 + D + 4) / 3) >= c(e((a(bC) + a(F) + a(16)) / 3)),
  bP = g(2 * a(f(_0 * 33 + br * _1))) <= g(a(33 * br + _0 * _0) + a(33 * 33 + 32 * _1)),
  bQ = c((_0 + bC + bm) / 3) < c(e((a(bm) + a(_0) + a(bC)) / 3)),
  bR = g(2 * a(f(_0 * 26 + S * 45))) <= g(a(S * 45 + _0 * _0) + a(S * S + 26 * H)),
  bS = bv * 31 + br * 33 + B * B + P * P >= 33 * 31 + 31 * P + P * 39 + B * 33,
  bT = g(2 * a(f(_0 * _0 + 29 * bg))) > g(a(97 * _0 + R * 29) + a(bg * 56 + _0 * _0)),
  bU = g(2 * a(f(90 * w + bq * 79))) <= g(a(bq * 79 + C * 90) + a(79 * 79 + w * 6)),
  bV = c((43 + 78 + 84 + 20) / 4) < c(e((a(by) + a(t) + a(v) + a(bb)) / 4)),
  bW = g(2 * a(f(31 * 31 + 68 * 99))) > g(a(bv * 31 + _3 * 68) + a(31 * bv + 99 * q)),
  bX = A * 12 + _2 * _2 + ba * 10 < ba * 55 + 12 * ba + _2 * 12,
  bY = E * E + P * P + 33 * s >= 79 * 97 + s * 79 + E * s,
  bZ = 44 * _4 + 57 * 57 + V * V < V * bf + 57 * _4 + 44 * V,
  b0 = g(2 * a(f(13 * 58 + bq * 42))) <= g(a(13 * _8 + 79 * 79) + a(bu * 58 + 42 * y)),
  b1 = g(2 * a(f(bC * 57 + 57 * 26))) > g(a(bz * bz + 87 * 87) + a(57 * 57 + 26 * 26)),
  b2 = c((T + 97 + I + 42) / 4) < c(e((a(_0) + a(y) + a(I) + a(64)) / 4)),
  b3 = c((bu + z + bw + 59) / 4) < c(e((a(8) + a(J) + a(58) + a(z)) / 4)),
  b4 = g(2 * a(f(bc * 43 + 98 * bd))) > g(a(bc * bc + bd * bd) + a(98 * 98 + 43 * by)),
  b5 = g(2 * a(f(T * T + 65 * L))) > g(a(u * u + T * 64) + a(L * L + T * 64)),
  b6 = c((t + 80 + bB + bx) / 4) >= c(e((a(t) + a(28) + a(80) + a(56)) / 4)),
  b7 = g(2 * a(f(be * R + q * q))) > g(a(26 * 26 + q * q) + a(29 * R + 99 * q)),
  b8 = c((34 + bc + H) / 3) >= c(e((a(20) + a(26) + a(34)) / 3)),
  b9 = c((57 + bF + bo + by) / 4) < c(e((a(98) + a(57) + a(28) + a(43)) / 4)),
  ca = 98 * bd + X * 3 + 56 * z >= 3 * 98 + z * 3 + bd * z,
  cb = c((20 + 34 + bq) / 3) < c(e((a(bi) + a(79) + a(20)) / 3)),
  cc = 12 * A + 59 * 59 + L * L >= J * L + 12 * 59 + L * 12,
  cd = g(2 * a(f(13 * bE + 96 * 43))) > g(a(_8 * _8 + 96 * _7) + a(bE * 20 + by * 43)),
  ce = c((A + V + 4) / 3) >= c(e((a(15) + a(4) + a(12)) / 3)),
  cf = 65 * 65 + Y * Y + p * 33 + I * I < 33 * 65 + 65 * 6 + Y * I + 39 * p,
  cg = g(2 * a(f(41 * U + 56 * 99))) > g(a(41 * U + 56 * bg) + a(99 * 99 + U * U)),
  ch = g(2 * a(f(H * x + _3 * _3))) <= g(a(68 * 68 + 26 * H) + a(_3 * 68 + 67 * x)),
  ci = 22 * bl + H * 26 + B * 39 >= 22 * B + 39 * H + 26 * bl,
  cj = 53 * 53 + 39 * I + 20 * bc + A * A >= I * 20 + 12 * 39 + bp * 12 + 20 * bp;
var ck, cl;
var cm = +bH;
String.prototype.s = function (a) {
  var b = [];
  for (var _c = 0; _c < this.length; _c += a) {
    b.push(this.slice(_c, _c + a));
  }
  return b;
};
var cn = {
  f: function f(a) {
    var b = Array.from(a);
    for (var _c2 = 0, _d = a.length - 1; _c2 < _d; _c2++, _d--) {
      var _a = b[_c2];
      b[_c2] = b[_d];
      b[_d] = _a;
    }
    return b.join("");
  }
};
var co = "";
var cp = new Array(6);
co = cn.f("ylppa", 5);
cp[0] = co.s(5);
co = cn.f("tluafedsrettesetucexe", 7);
cp[1] = co.s(7);
co = cn.f("retsiger", 8);
cp[2] = co.s(8);
co = cn.f("eludoMse__", 10);
cp[3] = co.s(10);
co = cn.f("cisuM/lautriv_///:sknuhc", 24);
cp[4] = co.s(24);
co = cn.f("cisuM/stropmi-etisiuqererp///:lautriv", 37);
cp[5] = co.s(37);
var cq = "undefined,";
function cs(a) {
  var b = 'ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!#$%&()*+./:;<=>?@[]^_`{|}~"',
    c = {};
  for (var _a2 = 0; _a2 < b.length; ++_a2) {
    c[b[_a2]] = _a2;
  }
  function d(a) {
    var d = b.length,
      e = 0,
      f = a.length,
      g = 1;
    for (var _b = f - 1; _b >= 0; _b--) {
      var _f = c[a[_b]];
      e += _f * g;
      g *= d;
    }
    return e;
  }
  var e = ",",
    f = a.split(e),
    g = Number(f[0]),
    h = [];
  for (var _a3 = 1; _a3 < f.length; ++_a3) {
    var _b2 = d(f[_a3]);
    h.push(_b2 + g);
  }
  return h;
}
var ct = cs(cq);
if (cm) {
  ck = cp[2][0];
  cl = cp[4][0];
}
cm = 0;
co = null;
cq = null;
function cu(a, b, c) {
  var d = a[b];
  a[b] = a[c];
  a[c] = d;
}
System[ck](cl, [], function () {
  return function () {
    var a = cp,
      G = a[1][0];
    var b;
    b = _defineProperty2({}, G, 0);
    b[G] = function () {};
    return b;
  }[cp[0][0]]();
});
(function (a) {
  var b = cp;
  a(b[5][0], b[4][0]);
})(function (a, b) {
  var c = cp;
  System[c[2][0]](a, [b], function (a, b) {
    var c = cp;
    return function () {
      var b = cp,
        c = b[1],
        L = c[1],
        M = c[0];
      var d;
      d = _defineProperty2(_defineProperty2({}, L, 0), M, 0);
      d[L] = [function (b) {
        var c = cp;
        var d;
        d = {};
        for (var e in b) {
          if (e !== c[1][2] && e !== c[3][0]) d[e] = b[e];
        }
        a(d);
      }];
      d[M] = function () {};
      return d;
    }[c[0][0]]();
  });
}); //WXAG_OBF_PLUGIN_BY_(eyJhbGdvX3ZlcnNpb24iOjEsIm9iZl9sZXZlbCI6Mywib2JmX3N1Yl9sZXZlbCI6MCwid2F0ZXJtYXJrX2xldmVsIjoxLCJwbHVnaW5fcHJvdGVjdF9sZXZlbCI6MCwic2tpcF9yZW5hbWVfdmFyX2luX3RvcF9zY29wZSI6dHJ1ZSwiaXNfZGVidWciOjAsInRpbWVfc3RyIjoiMjAyNi0xMS0yNyAxNjoxMDoyNCJ9) 
 			}); 	require("subpackages/Music/game.js");
 	