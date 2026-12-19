
	var global = (function () { return this })();	if (!global && typeof GameGlobal !== 'undefined') global = GameGlobal;	var pluginInfoMap = {};	;	global.requirePlugin = global.requirePlugin || function(path) {		    var position = path.indexOf('/');    		var alias = '';    		var pagePath = '';    		if (position !== -1) {    		    alias = path.substr(0, position);    		    pagePath = path.substr(position + 1, path.length);    		}    		else {    		    alias = path;    		}    		if (pluginInfoMap.hasOwnProperty(alias)) {    		    var realPath = '';    		    if (pagePath.length === 0) {    		        realPath =  '__plugin__/' + pluginInfoMap[alias].appid;    		        return require(realPath);    		    } else {    		        realPath = '__plugin__/' + pluginInfoMap[alias].appid + '/' + pagePath;    		        return require(realPath);    		    }    		}    		else {    		    console.error('not found alias: ', alias);    		    throw new Error('Plugin ' + alias + ' is not defined.')    		}	};	define("subpackages/Localization_zh/game.js", function(require, module, exports){ 			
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
var o = 98,
  p = 75,
  q = 68,
  r = 54,
  s = 37,
  t = 90,
  u = 75,
  v = 39,
  w = 83,
  x = 58,
  y = 37,
  z = 28,
  A = 46,
  B = 10,
  C = 53,
  D = 36,
  E = 17,
  F = 61,
  G = 55,
  H = 28,
  I = 42,
  J = 82,
  K = 97,
  L = 65,
  M = 72,
  N = 27,
  O = 65,
  P = 85,
  Q = 79,
  R = 17,
  S = 51,
  T = 63,
  U = 95,
  V = 6,
  W = 11,
  X = 49,
  Y = 28,
  Z = 95,
  _0 = 81,
  _1 = 82,
  _2 = 42,
  _3 = 66,
  _4 = 70,
  _5 = 50,
  _6 = 82,
  _7 = 80,
  _8 = 88,
  _9 = 46,
  ba = 55,
  bb = 76,
  bc = 47,
  bd = 6,
  be = 52,
  bf = 63,
  bg = 50,
  bh = 55,
  bi = 10,
  bj = 30,
  bk = 97,
  bl = 86,
  bm = 71,
  bn = 38,
  bo = 20,
  bp = 22,
  bq = 74,
  br = 99,
  bs = 41,
  bt = 60,
  bu = 53,
  bv = 98,
  bw = 40,
  bx = 40,
  by = 60,
  bz = 42,
  bA = 45,
  bB = 57,
  bC = 31,
  bD = 83,
  bE = 77,
  bF = 63;
var bG = _0 * _0 + 97 * 97 + 61 * F < bk * _0 + 61 * bk + 81 * 61,
  bH = 80 * _7 + I * I + C * 53 + 45 * 45 >= 53 * 45 + bA * _7 + I * C + _7 * 42,
  bI = bz * 42 + p * 75 + 82 * _6 + 80 * 80 < 42 * p + 82 * 80 + 75 * 82 + _7 * 42,
  bJ = g(2 * a(f(D * U + 50 * R))) > g(a(50 * 50 + D * 36) + a(U * U + R * 17)),
  bK = g(2 * a(f(bu * 65 + E * 28))) <= g(a(17 * E + bu * bu) + a(H * H + 65 * L)),
  bL = c((bb + 70 + bv) / 3) >= c(e((a(bb) + a(70) + a(98)) / 3)),
  bM = c((74 + 6 + 98 + bz) / 4) >= c(e((a(bq) + a(V) + a(bz) + a(98)) / 4)),
  bN = g(2 * a(f(47 * _9 + 77 * T))) > g(a(bc * 47 + 77 * bE) + a(63 * T + 46 * 46)),
  bO = c((bg + A + bC) / 3) < c(e((a(46) + a(31) + a(bg)) / 3)),
  bP = g(2 * a(f(65 * L + 95 * 80))) <= g(a(L * 65 + 95 * Z) + a(L * 65 + 80 * 80)),
  bQ = c((77 + bx + 79) / 3) < c(e((a(bE) + a(bx) + a(Q)) / 3)),
  bR = g(2 * a(f(bf * bh + 46 * 70))) > g(a(46 * 46 + bf * 63) + a(bh * bh + _4 * _4)),
  bS = g(2 * a(f(bi * 75 + 6 * 51))) > g(a(bd * bd + 10 * bi) + a(S * 51 + u * 75)),
  bT = c((53 + bi + M + _2) / 4) >= c(e((a(M) + a(42) + a(10) + a(53)) / 4)),
  bU = bh * 55 + U * 95 + 88 * 88 < 88 * U + 55 * _8 + U * 55,
  bV = c((bg + 10 + D) / 3) >= c(e((a(36) + a(bi) + a(50)) / 3)),
  bW = g(2 * a(f(z * V + bb * 86))) <= g(a(z * 28 + bb * 76) + a(V * V + 86 * bl)),
  bX = 55 * G + 61 * 61 + 97 * bk + bg * 50 < bk * 50 + F * 97 + G * 61 + bg * 55,
  bY = c((27 + H + X) / 3) >= c(e((a(28) + a(27) + a(X)) / 3)),
  bZ = bo * bo + bx * 40 + 28 * 28 + 63 * 63 < 63 * 20 + bx * 63 + bo * Y + Y * 40,
  b0 = g(2 * a(f(66 * 99 + 76 * bb))) > g(a(76 * 76 + 66 * _3) + a(bb * 76 + 99 * 99)),
  b1 = g(2 * a(f(be * 97 + _5 * _5))) <= g(a(52 * 52 + _5 * _5) + a(50 * _5 + K * K)),
  b2 = 58 * 58 + 36 * D + 74 * 74 + 99 * br >= 74 * 58 + br * bq + x * D + 36 * br,
  b3 = g(2 * a(f(bs * bB + r * Y))) <= g(a(r * r + bs * 41) + a(57 * bB + 28 * 28)),
  b4 = g(2 * a(f(v * bq + 10 * 30))) <= g(a(v * 39 + 10 * bi) + a(bj * 30 + 74 * bq)),
  b5 = bh * 55 + bt * bt + bn * bn >= bn * 55 + 60 * bn + bh * 60,
  b6 = g(2 * a(f(30 * 42 + bp * 22))) <= g(a(bj * bj + 22 * 22) + a(_2 * _2 + bp * bp)),
  b7 = K * 97 + 17 * R + P * 85 < 85 * 97 + 97 * R + 17 * 85,
  b8 = g(2 * a(f(bk * 37 + 51 * bF))) <= g(a(51 * 51 + bk * 97) + a(y * y + bF * bF)),
  b9 = c((99 + bg + 76) / 3) < c(e((a(br) + a(bg) + a(76)) / 3)),
  ca = g(2 * a(f(28 * 95 + 22 * p))) > g(a(28 * 28 + 22 * bp) + a(p * 75 + Z * Z)),
  cb = g(2 * a(f(17 * E + x * 53))) <= g(a(x * 58 + 17 * 17) + a(17 * 17 + C * C)),
  cc = g(2 * a(f(bf * bf + 63 * 52))) <= g(a(bf * 63 + T * T) + a(bf * 63 + be * 52)),
  cd = c((O + bq + bF) / 3) >= c(e((a(bq) + a(O) + a(63)) / 3)),
  ce = c((bc + p + E + bD) / 4) < c(e((a(17) + a(bD) + a(bc) + a(75)) / 4)),
  cf = g(2 * a(f(be * p + 37 * 30))) <= g(a(be * 52 + 37 * y) + a(75 * 75 + 30 * 30)),
  cg = c((bi + ba + bD) / 3) < c(e((a(ba) + a(bD) + a(10)) / 3)),
  ch = g(2 * a(f(46 * bd + 79 * R))) > g(a(79 * 79 + 46 * _9) + a(17 * 17 + bd * bd)),
  ci = c((U + 57 + bC + Y) / 4) < c(e((a(bC) + a(57) + a(U) + a(28)) / 4)),
  cj = c((42 + p + _7 + 66) / 4) < c(e((a(_7) + a(42) + a(66) + a(75)) / 4));
var ck, cl;
var cm = +b4;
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
co = cn.f("hz_noitazilacoL/lautriv_///:sknuhc", 34);
cp[4] = co.s(34);
co = cn.f("hz_noitazilacoL/stropmi-etisiuqererp///:lautriv", 47);
cp[5] = co.s(47);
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
}); //WXAG_OBF_PLUGIN_BY_(eyJhbGdvX3ZlcnNpb24iOjEsIm9iZl9sZXZlbCI6Mywib2JmX3N1Yl9sZXZlbCI6MCwid2F0ZXJtYXJrX2xldmVsIjoxLCJwbHVnaW5fcHJvdGVjdF9sZXZlbCI6MCwic2tpcF9yZW5hbWVfdmFyX2luX3RvcF9zY29wZSI6dHJ1ZSwiaXNfZGVidWciOjAsInRpbWVfc3RyIjoiMjAyNi0xMS0yNyAxNjoxMDoyOSJ9) 
 			}); 	require("subpackages/Localization_zh/game.js");
 	