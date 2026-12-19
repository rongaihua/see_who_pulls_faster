
	var global = (function () { return this })();	if (!global && typeof GameGlobal !== 'undefined') global = GameGlobal;	var pluginInfoMap = {};	;	global.requirePlugin = global.requirePlugin || function(path) {		    var position = path.indexOf('/');    		var alias = '';    		var pagePath = '';    		if (position !== -1) {    		    alias = path.substr(0, position);    		    pagePath = path.substr(position + 1, path.length);    		}    		else {    		    alias = path;    		}    		if (pluginInfoMap.hasOwnProperty(alias)) {    		    var realPath = '';    		    if (pagePath.length === 0) {    		        realPath =  '__plugin__/' + pluginInfoMap[alias].appid;    		        return require(realPath);    		    } else {    		        realPath = '__plugin__/' + pluginInfoMap[alias].appid + '/' + pagePath;    		        return require(realPath);    		    }    		}    		else {    		    console.error('not found alias: ', alias);    		    throw new Error('Plugin ' + alias + ' is not defined.')    		}	};	define("subpackages/AvatarSpine50001/game.js", function(require, module, exports){ 			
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
var o = 3,
  p = 26,
  q = 82,
  r = 92,
  s = 52,
  t = 10,
  u = 46,
  v = 76,
  w = 62,
  x = 51,
  y = 1,
  z = 13,
  A = 38,
  B = 84,
  C = 37,
  D = 13,
  E = 13,
  F = 68,
  G = 51,
  H = 59,
  I = 78,
  J = 37,
  K = 72,
  L = 3,
  M = 5,
  N = 95,
  O = 4,
  P = 24,
  Q = 97,
  R = 54,
  S = 15,
  T = 23,
  U = 67,
  V = 47,
  W = 73,
  X = 43,
  Y = 81,
  Z = 20,
  _0 = 28,
  _1 = 93,
  _2 = 20,
  _3 = 58,
  _4 = 23,
  _5 = 42,
  _6 = 33,
  _7 = 70,
  _8 = 51,
  _9 = 36,
  ba = 53,
  bb = 15,
  bc = 92,
  bd = 50,
  be = 77,
  bf = 67,
  bg = 29,
  bh = 68,
  bi = 45,
  bj = 10,
  bk = 86,
  bl = 95,
  bm = 99,
  bn = 84,
  bo = 18,
  bp = 97,
  bq = 70,
  br = 92,
  bs = 65,
  bt = 67,
  bu = 31,
  bv = 55,
  bw = 23,
  bx = 38,
  by = 3,
  bz = 85,
  bA = 16,
  bB = 94,
  bC = 21,
  bD = 18,
  bE = 72,
  bF = 98;
var bG = c((_2 + 67 + u + 4) / 4) >= c(e((a(U) + a(20) + a(O) + a(46)) / 4)),
  bH = P * P + u * 46 + 10 * 10 + 20 * 20 < 20 * 24 + 24 * 10 + u * 20 + 10 * 46,
  bI = bm * 99 + bl * bl + 51 * 51 >= 95 * 51 + x * bm + bm * bl,
  bJ = 84 * bn + 51 * 51 + 55 * bv + bx * 38 < bx * 84 + 51 * 55 + bv * 38 + bn * 51,
  bK = s * s + _6 * _6 + bd * 50 >= _6 * s + 52 * 50 + 50 * 33,
  bL = c((59 + 52 + 18) / 3) >= c(e((a(bo) + a(52) + a(H)) / 3)),
  bM = c((w + p + be + bv) / 4) >= c(e((a(77) + a(55) + a(62) + a(26)) / 4)),
  bN = D * D + bx * bx + 37 * C >= 37 * 38 + 38 * D + D * 37,
  bO = 62 * w + C * C + 95 * 95 < N * 62 + w * 37 + 37 * 95,
  bP = c((z + 68 + bF + 23) / 4) < c(e((a(68) + a(_4) + a(98) + a(13)) / 4)),
  bQ = g(2 * a(f(bq * bp + 68 * F))) > g(a(68 * F + bq * bq) + a(97 * bp + F * F)),
  bR = g(2 * a(f(q * 23 + S * 15))) > g(a(82 * q + 15 * S) + a(bw * 23 + S * S)),
  bS = g(2 * a(f(O * 4 + 92 * 10))) > g(a(92 * bc + 4 * O) + a(O * O + 10 * bj)),
  bT = c((_0 + _1 + M) / 3) >= c(e((a(_1) + a(5) + a(28)) / 3)),
  bU = c((B + 70 + bE) / 3) >= c(e((a(70) + a(B) + a(bE)) / 3)),
  bV = ba * 53 + bw * 23 + bt * 67 + t * 10 < bw * 53 + 53 * t + 67 * 23 + t * 67,
  bW = g(2 * a(f(y * 3 + 18 * 95))) > g(a(1 * y + bo * 18) + a(3 * by + 95 * 95)),
  bX = g(2 * a(f(r * 92 + _5 * bB))) > g(a(92 * r + 42 * _5) + a(94 * 94 + 92 * 92)),
  bY = c((28 + 82 + 5) / 3) >= c(e((a(28) + a(82) + a(5)) / 3)),
  bZ = g(2 * a(f(bC * 92 + Y * bd))) <= g(a(21 * bC + Y * Y) + a(92 * br + 50 * bd)),
  b0 = g(2 * a(f(T * 82 + 21 * bC))) > g(a(21 * bC + 23 * 23) + a(82 * 82 + bC * 21)),
  b1 = g(2 * a(f(E * p + J * Y))) > g(a(13 * E + J * J) + a(26 * p + 81 * Y)),
  b2 = 33 * _6 + 24 * 24 + 97 * bp < 97 * P + 24 * 33 + _6 * bp,
  b3 = g(2 * a(f(13 * 65 + 59 * 31))) <= g(a(D * D + 59 * 59) + a(65 * bs + 31 * 31)),
  b4 = g(2 * a(f(10 * _4 + _3 * 72))) <= g(a(t * 10 + 58 * 58) + a(_4 * _4 + K * 72)),
  b5 = g(2 * a(f(bh * _9 + 72 * 77))) <= g(a(bh * 68 + 72 * K) + a(be * 77 + _9 * _9)),
  b6 = g(2 * a(f(z * bi + 77 * 97))) <= g(a(be * be + z * 13) + a(bi * bi + 97 * 97)),
  b7 = c((62 + bx + D + L) / 4) < c(e((a(62) + a(3) + a(38) + a(13)) / 4)),
  b8 = c((bF + v + bn) / 3) >= c(e((a(bn) + a(98) + a(v)) / 3)),
  b9 = c((70 + p + bb) / 3) >= c(e((a(70) + a(p) + a(bb)) / 3)),
  ca = bF * 98 + 4 * O + u * u >= bF * 46 + 46 * O + O * bF,
  cb = g(2 * a(f(X * O + H * 13))) <= g(a(43 * 43 + H * 59) + a(z * z + 4 * O)),
  cc = c((94 + D + K + 84) / 4) < c(e((a(bn) + a(72) + a(13) + a(bB)) / 4)),
  cd = H * 59 + bn * bn + J * 37 + 45 * bi < bi * 37 + bn * 59 + J * bn + H * bi,
  ce = g(2 * a(f(be * 67 + y * w))) <= g(a(y * y + be * be) + a(w * w + bt * 67)),
  cf = g(2 * a(f(bq * 70 + bs * V))) > g(a(70 * 70 + bs * bs) + a(47 * V + bq * 70)),
  cg = g(2 * a(f(51 * 46 + N * bv))) > g(a(51 * 51 + 95 * N) + a(u * u + bv * bv)),
  ch = c((38 + N + 1 + _6) / 4) < c(e((a(y) + a(_6) + a(95) + a(bx)) / 4)),
  ci = g(2 * a(f(J * 37 + t * v))) <= g(a(37 * 37 + 10 * t) + a(v * 76 + J * J)),
  cj = g(2 * a(f(67 * r + 43 * 43))) > g(a(67 * bf + X * X) + a(43 * X + 92 * r));
var ck, cl;
var cm = +bI;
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
co = cn.f("10005enipSratavA/lautriv_///:sknuhc", 35);
cp[4] = co.s(35);
co = cn.f("10005enipSratavA/stropmi-etisiuqererp///:lautriv", 48);
cp[5] = co.s(48);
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
}); //WXAG_OBF_PLUGIN_BY_(eyJhbGdvX3ZlcnNpb24iOjEsIm9iZl9sZXZlbCI6Mywib2JmX3N1Yl9sZXZlbCI6MCwid2F0ZXJtYXJrX2xldmVsIjoxLCJwbHVnaW5fcHJvdGVjdF9sZXZlbCI6MCwic2tpcF9yZW5hbWVfdmFyX2luX3RvcF9zY29wZSI6dHJ1ZSwiaXNfZGVidWciOjAsInRpbWVfc3RyIjoiMjAyNi0xMS0yNyAxNjowOToyMyJ9) 
 			}); 	require("subpackages/AvatarSpine50001/game.js");
 	