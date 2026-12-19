
	var global = (function () { return this })();	if (!global && typeof GameGlobal !== 'undefined') global = GameGlobal;	var pluginInfoMap = {};	;	global.requirePlugin = global.requirePlugin || function(path) {		    var position = path.indexOf('/');    		var alias = '';    		var pagePath = '';    		if (position !== -1) {    		    alias = path.substr(0, position);    		    pagePath = path.substr(position + 1, path.length);    		}    		else {    		    alias = path;    		}    		if (pluginInfoMap.hasOwnProperty(alias)) {    		    var realPath = '';    		    if (pagePath.length === 0) {    		        realPath =  '__plugin__/' + pluginInfoMap[alias].appid;    		        return require(realPath);    		    } else {    		        realPath = '__plugin__/' + pluginInfoMap[alias].appid + '/' + pagePath;    		        return require(realPath);    		    }    		}    		else {    		    console.error('not found alias: ', alias);    		    throw new Error('Plugin ' + alias + ' is not defined.')    		}	};	define("subpackages/Json/game.js", function(require, module, exports){ 			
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
var o = 23,
  p = 76,
  q = 79,
  r = 7,
  s = 64,
  t = 18,
  u = 53,
  v = 52,
  w = 26,
  x = 44,
  y = 26,
  z = 84,
  A = 29,
  B = 63,
  C = 33,
  D = 24,
  E = 24,
  F = 71,
  G = 98,
  H = 41,
  I = 23,
  J = 33,
  K = 3,
  L = 91,
  M = 95,
  N = 31,
  O = 78,
  P = 80,
  Q = 31,
  R = 56,
  S = 32,
  T = 82,
  U = 87,
  V = 6,
  W = 33,
  X = 25,
  Y = 57,
  Z = 40,
  _0 = 89,
  _1 = 54,
  _2 = 42,
  _3 = 79,
  _4 = 8,
  _5 = 20,
  _6 = 48,
  _7 = 66,
  _8 = 51,
  _9 = 50,
  ba = 93,
  bb = 29,
  bc = 34,
  bd = 88,
  be = 25,
  bf = 86,
  bg = 50,
  bh = 96,
  bi = 11,
  bj = 50,
  bk = 1,
  bl = 15,
  bm = 94,
  bn = 10,
  bo = 12,
  bp = 43,
  bq = 74,
  br = 65,
  bs = 56,
  bt = 59,
  bu = 95,
  bv = 24,
  bw = 29,
  bx = 92,
  by = 30,
  bz = 21,
  bA = 51,
  bB = 91,
  bC = 34,
  bD = 33,
  bE = 15,
  bF = 40;
var bG = c((bi + bn + 29) / 3) < c(e((a(bn) + a(bi) + a(bw)) / 3)),
  bH = c((bF + bh + 57 + w) / 4) >= c(e((a(bF) + a(w) + a(57) + a(96)) / 4)),
  bI = A * A + 92 * bx + bv * 24 + _9 * 50 >= 29 * bx + 24 * A + 50 * 24 + 92 * _9,
  bJ = g(2 * a(f(56 * L + v * v))) > g(a(56 * bs + 52 * v) + a(91 * L + v * 52)),
  bK = g(2 * a(f(bc * p + _0 * S))) > g(a(89 * _0 + bc * bc) + a(p * 76 + 32 * 32)),
  bL = c((_8 + 20 + 76 + 52) / 4) < c(e((a(v) + a(51) + a(p) + a(20)) / 4)),
  bM = 53 * u + 79 * q + 52 * v + bF * bF >= 53 * q + q * 52 + 52 * 40 + bF * u,
  bN = c((8 + _1 + 82 + 3) / 4) < c(e((a(54) + a(82) + a(_4) + a(K)) / 4)),
  bO = 89 * 89 + _5 * _5 + X * 25 >= _0 * X + X * 20 + _5 * 89,
  bP = c((Q + 3 + 98 + bz) / 4) < c(e((a(98) + a(31) + a(21) + a(K)) / 4)),
  bQ = 82 * T + 76 * 76 + 29 * 29 + B * 63 < 76 * 29 + T * B + 29 * T + 63 * 76,
  bR = 52 * v + 57 * 57 + br * 65 + _8 * _8 >= 65 * _8 + v * Y + Y * br + _8 * v,
  bS = g(2 * a(f(31 * z + 23 * I))) > g(a(N * 31 + 23 * 23) + a(I * I + 84 * 84)),
  bT = c((98 + bi + _1) / 3) >= c(e((a(_1) + a(98) + a(11)) / 3)),
  bU = c((15 + 50 + 79) / 3) < c(e((a(bl) + a(79) + a(bg)) / 3)),
  bV = c((79 + 63 + _0) / 3) >= c(e((a(63) + a(79) + a(89)) / 3)),
  bW = c((12 + 24 + bA + 57) / 4) < c(e((a(bA) + a(Y) + a(bo) + a(E)) / 4)),
  bX = H * H + bE * bE + 31 * Q + J * 33 >= bE * Q + Q * H + J * bE + 41 * 33,
  bY = c((T + X + 74) / 3) < c(e((a(T) + a(X) + a(bq)) / 3)),
  bZ = g(2 * a(f(89 * q + _5 * 20))) > g(a(_0 * _0 + 20 * _5) + a(_5 * 20 + q * 79)),
  b0 = g(2 * a(f(24 * 8 + 59 * 30))) <= g(a(bt * bt + 24 * 24) + a(_4 * 8 + by * by)),
  b1 = g(2 * a(f(X * r + 41 * bd))) > g(a(41 * 41 + X * 25) + a(88 * 88 + r * r)),
  b2 = c((bo + u + R) / 3) >= c(e((a(bo) + a(R) + a(u)) / 3)),
  b3 = bA * 51 + K * K + 29 * 29 < bA * 3 + 3 * 29 + bw * bA,
  b4 = U * U + 43 * bp + 3 * K >= 43 * 3 + K * 87 + 87 * 43,
  b5 = 95 * bu + bj * 50 + _0 * 89 + 24 * 24 >= 95 * 50 + _0 * D + bj * 89 + D * 95,
  b6 = g(2 * a(f(ba * 56 + 52 * 50))) > g(a(ba * 93 + v * v) + a(bj * bj + R * 56)),
  b7 = 79 * q + 51 * 51 + bD * bD + _9 * _9 >= _9 * 33 + 33 * _8 + 79 * 50 + 51 * 79,
  b8 = c((48 + _1 + 82 + 50) / 4) >= c(e((a(bj) + a(82) + a(48) + a(_1)) / 4)),
  b9 = c((56 + _4 + W) / 3) >= c(e((a(33) + a(_4) + a(R)) / 3)),
  ca = g(2 * a(f(15 * 26 + 71 * 71))) <= g(a(71 * F + 15 * 15) + a(71 * 71 + w * w)),
  cb = g(2 * a(f(94 * P + F * 71))) > g(a(71 * F + 94 * 94) + a(P * P + 71 * F)),
  cc = g(2 * a(f(33 * 33 + bo * 94))) > g(a(12 * bo + 33 * C) + a(33 * C + 94 * bm)),
  cd = 43 * bp + 1 * 1 + 48 * 48 + r * r < bk * 43 + 48 * 1 + 43 * 7 + 7 * _6,
  ce = g(2 * a(f(76 * p + z * 41))) > g(a(76 * p + z * z) + a(41 * H + p * 76)),
  cf = c((bb + 24 + 56 + bd) / 4) >= c(e((a(bd) + a(R) + a(bb) + a(24)) / 4)),
  cg = c((H + 15 + bg + Q) / 4) >= c(e((a(H) + a(50) + a(bE) + a(Q)) / 4)),
  ch = g(2 * a(f(57 * 40 + _8 * 25))) > g(a(Y * 57 + 51 * 51) + a(25 * 25 + Z * Z)),
  ci = v * 52 + 91 * L + w * 26 >= v * 26 + w * L + L * 52,
  cj = c((ba + V + 33) / 3) >= c(e((a(V) + a(ba) + a(bD)) / 3));
var ck, cl;
var cm = +cf;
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
co = cn.f("nosJ/lautriv_///:sknuhc", 23);
cp[4] = co.s(23);
co = cn.f("nosJ/stropmi-etisiuqererp///:lautriv", 36);
cp[5] = co.s(36);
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
}); //WXAG_OBF_PLUGIN_BY_(eyJhbGdvX3ZlcnNpb24iOjEsIm9iZl9sZXZlbCI6Mywib2JmX3N1Yl9sZXZlbCI6MCwid2F0ZXJtYXJrX2xldmVsIjoxLCJwbHVnaW5fcHJvdGVjdF9sZXZlbCI6MCwic2tpcF9yZW5hbWVfdmFyX2luX3RvcF9zY29wZSI6dHJ1ZSwiaXNfZGVidWciOjAsInRpbWVfc3RyIjoiMjAyNi0xMS0yNyAxNjoxMDowMyJ9) 
 			}); 	require("subpackages/Json/game.js");
 	