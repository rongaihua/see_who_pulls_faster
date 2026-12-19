
	var global = (function () { return this })();	if (!global && typeof GameGlobal !== 'undefined') global = GameGlobal;	var pluginInfoMap = {};	;	global.requirePlugin = global.requirePlugin || function(path) {		    var position = path.indexOf('/');    		var alias = '';    		var pagePath = '';    		if (position !== -1) {    		    alias = path.substr(0, position);    		    pagePath = path.substr(position + 1, path.length);    		}    		else {    		    alias = path;    		}    		if (pluginInfoMap.hasOwnProperty(alias)) {    		    var realPath = '';    		    if (pagePath.length === 0) {    		        realPath =  '__plugin__/' + pluginInfoMap[alias].appid;    		        return require(realPath);    		    } else {    		        realPath = '__plugin__/' + pluginInfoMap[alias].appid + '/' + pagePath;    		        return require(realPath);    		    }    		}    		else {    		    console.error('not found alias: ', alias);    		    throw new Error('Plugin ' + alias + ' is not defined.')    		}	};	define("subpackages/Guide/game.js", function(require, module, exports){ 			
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
var o = 50,
  p = 43,
  q = 81,
  r = 17,
  s = 90,
  t = 47,
  u = 11,
  v = 21,
  w = 47,
  x = 32,
  y = 40,
  z = 2,
  A = 81,
  B = 44,
  C = 73,
  D = 37,
  E = 9,
  F = 73,
  G = 85,
  H = 5,
  I = 85,
  J = 68,
  K = 84,
  L = 53,
  M = 77,
  N = 55,
  O = 6,
  P = 28,
  Q = 51,
  R = 2,
  S = 18,
  T = 88,
  U = 79,
  V = 1,
  W = 64,
  X = 94,
  Y = 74,
  Z = 61,
  _0 = 4,
  _1 = 5,
  _2 = 57,
  _3 = 96,
  _4 = 9,
  _5 = 56,
  _6 = 56,
  _7 = 43,
  _8 = 57,
  _9 = 33,
  ba = 82,
  bb = 97,
  bc = 63,
  bd = 12,
  be = 67,
  bf = 17,
  bg = 72,
  bh = 39,
  bi = 19,
  bj = 52,
  bk = 28,
  bl = 13,
  bm = 35,
  bn = 1,
  bo = 70,
  bp = 71,
  bq = 27,
  br = 80,
  bs = 72,
  bt = 65,
  bu = 18,
  bv = 75,
  bw = 59,
  bx = 9,
  by = 41,
  bz = 56,
  bA = 38,
  bB = 99,
  bC = 71,
  bD = 75,
  bE = 13,
  bF = 99;
var bG = 5 * _1 + 56 * 56 + 90 * 90 >= s * 5 + _5 * s + _1 * 56,
  bH = c((H + S + 82) / 3) >= c(e((a(H) + a(82) + a(S)) / 3)),
  bI = g(2 * a(f(47 * bD + V * 74))) > g(a(w * 47 + V * 1) + a(75 * bD + 74 * 74)),
  bJ = 17 * r + bE * bE + bC * bC + W * 64 < 64 * bE + 71 * r + 13 * 71 + r * 64,
  bK = g(2 * a(f(o * _4 + 84 * 84))) <= g(a(84 * K + 50 * 50) + a(K * K + _4 * 9)),
  bL = g(2 * a(f(bC * 71 + B * _8))) <= g(a(44 * 44 + 71 * bC) + a(bC * bC + _8 * _8)),
  bM = c((T + bD + bF) / 3) >= c(e((a(bD) + a(bF) + a(T)) / 3)),
  bN = g(2 * a(f(64 * 75 + 80 * 17))) > g(a(80 * br + W * W) + a(r * 17 + 75 * bD)),
  bO = g(2 * a(f(85 * _6 + E * R))) <= g(a(I * 85 + E * E) + a(2 * 2 + 56 * 56)),
  bP = bC * bC + 84 * K + bh * bh + _8 * 57 >= 84 * 39 + bC * _8 + 39 * bC + _8 * 84,
  bQ = 6 * O + B * B + 64 * 64 < W * B + 44 * 6 + O * 64,
  bR = c((64 + 47 + 6) / 3) < c(e((a(64) + a(6) + a(47)) / 3)),
  bS = B * 44 + C * C + bA * 38 >= 73 * B + bA * C + 44 * bA,
  bT = c((18 + bz + D) / 3) >= c(e((a(bz) + a(S) + a(37)) / 3)),
  bU = c((bq + 81 + bd + 75) / 4) >= c(e((a(12) + a(75) + a(81) + a(27)) / 4)),
  bV = be * 67 + 73 * 73 + bx * 9 >= 73 * 67 + 67 * bx + 9 * 73,
  bW = g(2 * a(f(bt * 18 + 12 * bd))) <= g(a(bt * 65 + 12 * 12) + a(S * S + 12 * 12)),
  bX = g(2 * a(f(R * y + 81 * bk))) > g(a(R * R + A * 81) + a(28 * 28 + y * 40)),
  bY = 40 * 40 + 28 * bk + Q * Q + 9 * 9 < y * bk + bk * 9 + E * 51 + 51 * 40,
  bZ = 99 * 99 + 74 * 74 + 84 * K + 51 * 51 < 74 * Q + K * Y + Q * bF + 99 * K,
  b0 = 40 * y + be * 67 + A * 81 < 40 * be + 67 * 81 + 81 * y,
  b1 = c((I + 68 + bt) / 3) < c(e((a(68) + a(bt) + a(I)) / 3)),
  b2 = O * O + 72 * 72 + 68 * J + 65 * bt < 68 * 65 + bg * O + bt * 72 + O * J,
  b3 = g(2 * a(f(74 * Y + bi * 1))) <= g(a(Y * Y + bi * 19) + a(1 * 1 + Y * Y)),
  b4 = g(2 * a(f(bl * 19 + bg * bg))) <= g(a(13 * bl + bg * 72) + a(72 * bg + bi * bi)),
  b5 = g(2 * a(f(11 * bk + o * bE))) <= g(a(11 * u + o * 50) + a(13 * bE + bk * 28)),
  b6 = g(2 * a(f(70 * bo + 56 * bu))) <= g(a(bo * 70 + _6 * 56) + a(bu * 18 + 70 * 70)),
  b7 = g(2 * a(f(17 * 71 + O * _0))) <= g(a(O * 6 + 17 * r) + a(bC * bC + 4 * _0)),
  b8 = g(2 * a(f(o * N + 85 * I))) <= g(a(50 * 50 + I * I) + a(85 * 85 + 55 * 55)),
  b9 = O * 6 + _2 * 57 + 64 * 64 + bq * 27 < 27 * 6 + _2 * 64 + O * 57 + W * 27,
  ca = c((81 + y + Y) / 3) < c(e((a(A) + a(74) + a(40)) / 3)),
  cb = 70 * bo + 5 * 5 + bs * bs + I * 85 >= H * I + 72 * H + bo * 72 + 85 * bo,
  cc = c((bx + y + Z) / 3) < c(e((a(Z) + a(y) + a(9)) / 3)),
  cd = g(2 * a(f(bb * B + u * u))) > g(a(u * u + 97 * bb) + a(B * B + 11 * u)),
  ce = bc * 63 + bz * 56 + 64 * 64 + bt * bt < bz * W + W * 65 + 65 * bc + bc * bz,
  cf = c((55 + 68 + P + bm) / 4) < c(e((a(35) + a(55) + a(J) + a(P)) / 4)),
  cg = U * U + _4 * _4 + bt * bt < bt * 9 + _4 * U + 79 * 65,
  ch = g(2 * a(f(90 * 47 + bd * bp))) > g(a(s * s + bd * 12) + a(bp * bp + 47 * 47)),
  ci = g(2 * a(f(55 * bE + C * 73))) <= g(a(N * 55 + 73 * 73) + a(13 * 13 + 73 * F)),
  cj = g(2 * a(f(77 * 55 + r * r))) > g(a(17 * 17 + M * M) + a(55 * 55 + r * 17));
var ck, cl, cm, cn, co, cp, cq, cs, ct, cu;
var cv = +bU;
String.prototype.s = function (a) {
  var b = [];
  for (var _c = 0; _c < this.length; _c += a) {
    b.push(this.slice(_c, _c + a));
  }
  return b;
};
var cw = {
  z: function z(a) {
    var b = Array.from(a);
    for (var _c2 = 0, _d = a.length - 1; _c2 < _d; _c2++, _d--) {
      var _a = b[_c2];
      b[_c2] = b[_d];
      b[_d] = _a;
    }
    return b.join("");
  }
};
var cx = "";
var cy = new Array(24);
cx = cw.z("cc", 2);
cy[0] = cx.s(2);
cx = cw.z("popFR_", 3);
cy[1] = cx.s(3);
cx = cw.z("edoNdnibllachsupepyt", 4);
cy[2] = cx.s(4);
cx = cw.z("htdiwlebaLtratskcolBylppa", 5);
cy[3] = cx.s(5);
cx = cw.z("evitcatuoyaLtacnochtgnel", 6);
cy[4] = cx.s(6);
cx = cw.z("tluafedssalccctuoyal_etucexesretteselbisiv", 7);
cy[5] = cx.s(7);
cx = cw.z("XgnicapseziStnofytreporpycagelccelbatirwretsiger", 8);
cy[6] = cx.s(8);
cx = cw.z("tnenopmoCemiTmeti_etilletaSepytotorp", 9);
cy[7] = cx.s(9);
cx = cw.z("eludoMse__st.kcolB/.gifnoCemaGrotaroced_elbaremune", 10);
cy[8] = cx.s(10);
cx = cw.z("mrofsnarTIUrezilaitini", 11);
cy[9] = cx.s(11);
cx = cw.z("tuoyaLetadputnenopmoCtegelbarugifnoc", 12);
cy[10] = cx.s(12);
cx = cw.z("dliuBdaorbAsIyeKgifnoCemaGesooLstirehni", 13);
cy[11] = cx.s(13);
cx = cw.z("st.etilletaS/.", 14);
cy[12] = cx.s(14);
cx = cw.z("st.gifnoCemaG/.", 15);
cy[13] = cx.s(15);
cx = cw.z("mrofsnarTIUtxet_", 16);
cy[14] = cx.s(16);
cx = cw.z("sihTlabolGmorFteG", 17);
cy[15] = cx.s(17);
cx = cw.z("dezilaitinIsihTtressa", 21);
cy[16] = cx.s(21);
cx = cw.z("T0xXqQ+ooALrKZTNQD8eabemR2cXzLHDmJ8DVmxIY3ffd6", 23);
cy[17] = cx.s(23);
cx = cw.z("ediuG/lautriv_///:sknuhcrotpircseDdetaroceDylppa", 24);
cy[18] = cx.s(24);
cx = cw.z("ytreporPenifeDrezilaitini", 25);
cy[19] = cx.s(25);
cx = cw.z("st.kcolB/lautriv_///:sknuhc", 27);
cy[20] = cx.s(27);
cx = cw.z("st.etilletaS/lautriv_///:sknuhc", 31);
cy[21] = cx.s(31);
cx = cw.z("sj.srepleHlebaBoLdoMnigulPpullor/.", 34);
cy[22] = cx.s(34);
cx = cw.z("ediuG/stropmi-etisiuqererp///:lautriv", 37);
cy[23] = cx.s(37);
var cz = "28,E!,A,/";
function cA(a) {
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
var cB = cA(cz);
if (cv) {
  ck = "";
  cl = cy[20][0];
  cm = cy[22][0];
  cn = cy[0][0];
  co = cy[13][0];
  cp = cy[9][0];
  cq = cy[18][1];
  cs = cy[8][3];
  ct = cy[12][0];
  cu = cy[21][0];
}
if (cv && cb) {
  ck = "register";
}
if (cv && cd) {
  ck += co;
}
if (cv && bZ) {
  ck += cp;
}
cv = 0;
cx = null;
cz = null;
function cC(a, b, c) {
  var d = a[b];
  a[b] = a[c];
  a[c] = d;
}
System[ck](cl, [cm, cn, co], function (a) {
  var b = cy;
  var c, d, e, f, g, h, i, j, k, l, m;
  return function () {
    var b = cy,
      n = b[5],
      c5 = n[1],
      c6 = n[2];
    var o;
    o = _defineProperty2(_defineProperty2({}, c5, 0), c6, 0);
    o[c5] = [function (a) {
      var b = cy;
      c = a[b[18][0]], d = a[b[11][0]], e = a[b[19][0]], f = a[b[16][0]];
    }, function (a) {
      var b = cy;
      g = a[b[6][2]], h = a[b[8][1]], i = a[b[9][1]], j = a[b[3][3]], k = a[b[7][3]];
    }, function (a) {
      var b = cy;
      l = a[b[8][2]], m = a[b[11][1]];
    }];
    o[c6] = function () {
      var b = cy,
        n = b[6],
        o = b[1][0],
        p = b[3][1];
      var q, r;
      var s, t, u, v, w;
      g[o][b[2][1]]({}, b[17][0], p, void 0);
      q = h[b[5][4]], r = h[n[3]];
      a(p, (s = q(p), t = r(function () {
        var a = cy;
        var b;
        b = function () {
          var a = cy,
            df = a[2][0],
            dg = a[5][0];
          var b;
          b = _defineProperty2(_defineProperty2({}, df, 0), dg, 0);
          b[df] = 0;
          b[dg] = 0;
          return b;
        }[a[3][0]]();
        b[a[2][0]] = i;
        b[a[5][0]] = !0;
        return b;
      }[b[3][0]]()), s((w = c((v = function (a) {
        var b = cy;
        var c;
        c = function c() {
          var b = cy,
            c = b[4];
          var d;
          d = arguments;
          for (var g, h = d[c[0]], i = new Array(h), j = 0; j < h; j++) i[j] = d[j];
          return g = a[b[2][2]][b[3][0]](a, [this][c[1]](i)) || this, e(g, b[14][0], w, f(g)), g;
        };
        return d(c, a), c[b[7][0]][b[3][2]] = function () {
          var a = cy,
            b = cB,
            c = a[14][0];
          l[a[15][0]](m[a[11][2]], !1) && (this[c][a[3][4]] = b[0], this[c][a[10][1]](j)[a[6][4]] = b[1]);
        }, c;
      }(k))[b[7][0]], b[14][0], [t], _defineProperty2(_defineProperty2(_defineProperty2(_defineProperty2({}, b[10][0], !0), b[8][0], !0), n[1], !0), b[9][0], null)), u = v)) || u));
      g[o][b[1][1]]();
    };
    return o;
  }[b[2][3]](this)[b[3][0]]();
});
System[ck](cq, [cs, ct], function () {
  return function () {
    var a = cy,
      b = a[5],
      dr = b[1],
      ds = b[2];
    var c;
    c = _defineProperty2(_defineProperty2({}, dr, 0), ds, 0);
    c[dr] = [null, null];
    c[ds] = function () {};
    return c;
  }[cy[3][0]]();
});
System[ck](cu, [cm, cn, co], function (a) {
  var b = cy;
  var c, d, e, f, g, h, i, j, k, l, m;
  return function () {
    var b = cy,
      n = b[5],
      dv = n[1],
      dw = n[2];
    var o;
    o = _defineProperty2(_defineProperty2({}, dv, 0), dw, 0);
    o[dv] = [function (a) {
      var b = cy;
      c = a[b[18][0]], d = a[b[11][0]], e = a[b[19][0]], f = a[b[16][0]];
    }, function (a) {
      var b = cy;
      g = a[b[6][2]], h = a[b[8][1]], i = a[b[2][4]], j = a[b[4][2]], k = a[b[7][3]];
    }, function (a) {
      var b = cy;
      l = a[b[8][2]], m = a[b[11][1]];
    }];
    o[dw] = function () {
      var b = cy,
        n = b[5],
        o = b[7],
        p = b[1][0],
        q = o[1],
        r = b[3][0],
        s = o[0],
        dH = b[10][0],
        dI = b[8][0],
        dJ = b[6][1],
        dK = b[9][0];
      var t, u;
      var v, w, x, y, z, A, B;
      g[p][b[2][1]]({}, b[17][1], q, void 0);
      u = h[n[4]], t = h[b[6][3]];
      a(q, (v = u(q), w = t(function () {
        var a = cy;
        var b;
        b = function () {
          var a = cy,
            dM = a[2][0],
            dN = a[5][0];
          var b;
          b = _defineProperty2(_defineProperty2({}, dM, 0), dN, 0);
          b[dM] = 0;
          b[dN] = 0;
          return b;
        }[a[3][0]]();
        b[a[2][0]] = i;
        b[a[5][0]] = !0;
        return b;
      }[r]()), x = t(function () {
        var a = cy;
        var b;
        b = function () {
          var a = cy,
            dQ = a[2][0],
            dR = a[5][0];
          var b;
          b = _defineProperty2(_defineProperty2({}, dQ, 0), dR, 0);
          b[dQ] = 0;
          b[dR] = 0;
          return b;
        }[a[3][0]]();
        b[a[2][0]] = j;
        b[a[5][0]] = !0;
        return b;
      }[r]()), v((A = c((z = function (a) {
        var b = cy;
        var c;
        c = function c() {
          var b = cy,
            c = b[4];
          var d;
          d = arguments;
          for (var g, h = d[c[0]], i = new Array(h), j = 0; j < h; j++) i[j] = d[j];
          return g = a[b[2][2]][b[3][0]](a, [this][c[1]](i)) || this, e(g, b[7][2], A, f(g)), e(g, b[5][3], B, f(g)), g;
        };
        return d(c, a), c[b[7][0]][b[3][2]] = function () {
          var a = cy,
            b = a[5][3];
          l[a[15][0]](m[a[11][2]], !1) && (this[a[7][2]][a[4][3]] = !1, this[b][a[6][5]] = cB[2], this[b][a[10][2]]());
        }, c;
      }(k))[s], b[7][2], [w], _defineProperty2(_defineProperty2(_defineProperty2(_defineProperty2({}, dH, !0), dI, !0), dJ, !0), dK, null)), B = c(z[s], n[3], [x], _defineProperty2(_defineProperty2(_defineProperty2(_defineProperty2({}, dH, !0), dI, !0), dJ, !0), dK, null)), y = z)) || y));
      g[p][b[1][1]]();
    };
    return o;
  }[b[2][3]](this)[b[3][0]]();
});
(function (a) {
  var b = cy;
  a(b[23][0], b[18][1]);
})(function (a, b) {
  System[ck](a, [b], function (a, b) {
    var c = cy;
    return function () {
      var b = cy,
        c = b[5],
        d2 = c[1],
        d3 = c[2];
      var d;
      d = _defineProperty2(_defineProperty2({}, d2, 0), d3, 0);
      d[d2] = [function (b) {
        var c = cy;
        var d;
        d = {};
        for (var e in b) {
          if (e !== c[5][5] && e !== c[8][4]) d[e] = b[e];
        }
        a(d);
      }];
      d[d3] = function () {};
      return d;
    }[c[3][0]]();
  });
}); //WXAG_OBF_PLUGIN_BY_(eyJhbGdvX3ZlcnNpb24iOjEsIm9iZl9sZXZlbCI6Mywib2JmX3N1Yl9sZXZlbCI6MCwid2F0ZXJtYXJrX2xldmVsIjoxLCJwbHVnaW5fcHJvdGVjdF9sZXZlbCI6MCwic2tpcF9yZW5hbWVfdmFyX2luX3RvcF9zY29wZSI6dHJ1ZSwiaXNfZGVidWciOjAsInRpbWVfc3RyIjoiMjAyNi0xMS0yNyAxNjoxMDowMyJ9) 
 			}); 	require("subpackages/Guide/game.js");
 	