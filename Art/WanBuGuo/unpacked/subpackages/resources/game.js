
	var global = (function () { return this })();	if (!global && typeof GameGlobal !== 'undefined') global = GameGlobal;	var pluginInfoMap = {};	;	global.requirePlugin = global.requirePlugin || function(path) {		    var position = path.indexOf('/');    		var alias = '';    		var pagePath = '';    		if (position !== -1) {    		    alias = path.substr(0, position);    		    pagePath = path.substr(position + 1, path.length);    		}    		else {    		    alias = path;    		}    		if (pluginInfoMap.hasOwnProperty(alias)) {    		    var realPath = '';    		    if (pagePath.length === 0) {    		        realPath =  '__plugin__/' + pluginInfoMap[alias].appid;    		        return require(realPath);    		    } else {    		        realPath = '__plugin__/' + pluginInfoMap[alias].appid + '/' + pagePath;    		        return require(realPath);    		    }    		}    		else {    		    console.error('not found alias: ', alias);    		    throw new Error('Plugin ' + alias + ' is not defined.')    		}	};	define("subpackages/resources/game.js", function(require, module, exports){ 			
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
var o = 87,
  p = 15,
  q = 75,
  r = 70,
  s = 28,
  t = 32,
  u = 81,
  v = 79,
  w = 76,
  x = 17,
  y = 15,
  z = 7,
  A = 60,
  B = 54,
  C = 5,
  D = 18,
  E = 74,
  F = 91,
  G = 30,
  H = 47,
  I = 74,
  J = 93,
  K = 62,
  L = 83,
  M = 80,
  N = 54,
  O = 2,
  P = 9,
  Q = 3,
  R = 88,
  S = 23,
  T = 40,
  U = 68,
  V = 79,
  W = 90,
  X = 97,
  Y = 82,
  Z = 9,
  _0 = 56,
  _1 = 7,
  _2 = 17,
  _3 = 39,
  _4 = 73,
  _5 = 54,
  _6 = 98,
  _7 = 27,
  _8 = 59,
  _9 = 58,
  ba = 18,
  bb = 37,
  bc = 48,
  bd = 6,
  be = 35,
  bf = 13,
  bg = 19,
  bh = 88,
  bi = 82,
  bj = 85,
  bk = 49,
  bl = 53,
  bm = 48,
  bn = 63,
  bo = 57,
  bp = 23,
  bq = 77,
  br = 20,
  bs = 59,
  bt = 27,
  bu = 19,
  bv = 2,
  bw = 45,
  bx = 18,
  by = 51,
  bz = 69,
  bA = 63,
  bB = 39,
  bC = 17,
  bD = 85,
  bE = 27,
  bF = 86;
var bG = g(2 * a(f(85 * 58 + C * 68))) <= g(a(C * C + 85 * bD) + a(68 * U + 58 * _9)),
  bH = c((70 + O + 82 + bF) / 4) < c(e((a(82) + a(bF) + a(r) + a(2)) / 4)),
  bI = U * 68 + u * 81 + 58 * 58 < 81 * _9 + _9 * 68 + U * 81,
  bJ = g(2 * a(f(17 * _2 + bm * 15))) <= g(a(17 * 17 + 48 * bm) + a(17 * 17 + y * y)),
  bK = g(2 * a(f(3 * 88 + _4 * 27))) <= g(a(3 * 3 + 73 * 73) + a(bh * 88 + bt * 27)),
  bL = c((o + bq + 97 + bB) / 4) >= c(e((a(39) + a(bq) + a(o) + a(97)) / 4)),
  bM = c((P + bo + S + W) / 4) < c(e((a(S) + a(9) + a(W) + a(57)) / 4)),
  bN = g(2 * a(f(bA * 63 + t * 88))) > g(a(32 * t + bA * 63) + a(bA * bA + bh * 88)),
  bO = c((2 + 57 + 15 + 85) / 4) < c(e((a(15) + a(bv) + a(bD) + a(bo)) / 4)),
  bP = bd * bd + Z * Z + _8 * 59 + 83 * L >= bd * 59 + 59 * L + 9 * 6 + 83 * Z,
  bQ = w * 76 + I * I + R * R >= w * 88 + 88 * 74 + I * 76,
  bR = c((5 + 15 + Z) / 3) < c(e((a(Z) + a(C) + a(15)) / 3)),
  bS = c((57 + 37 + 74) / 3) >= c(e((a(bb) + a(57) + a(I)) / 3)),
  bT = 15 * y + 20 * 20 + K * K + M * 80 < M * br + br * 15 + y * 62 + 62 * 80,
  bU = c((be + 5 + V + 51) / 4) < c(e((a(be) + a(79) + a(C) + a(51)) / 4)),
  bV = g(2 * a(f(s * W + 17 * 17))) > g(a(17 * x + 28 * s) + a(17 * x + W * 90)),
  bW = c((_5 + X + bn) / 3) < c(e((a(63) + a(_5) + a(X)) / 3)),
  bX = c((47 + 62 + 86 + bk) / 4) >= c(e((a(K) + a(49) + a(H) + a(86)) / 4)),
  bY = 81 * 81 + 45 * 45 + 56 * 56 < u * _0 + 56 * 45 + bw * u,
  bZ = g(2 * a(f(_1 * by + Y * bA))) > g(a(_1 * _1 + 82 * Y) + a(bA * 63 + by * 51)),
  b0 = 7 * _1 + bl * 53 + A * A < A * _1 + bl * 60 + _1 * 53,
  b1 = g(2 * a(f(27 * 45 + br * 47))) <= g(a(br * 20 + 27 * 27) + a(bw * bw + H * H)),
  b2 = L * L + br * 20 + 88 * R + 32 * t >= 88 * t + 20 * L + L * R + t * 20,
  b3 = 91 * 91 + bb * 37 + 81 * 81 + _8 * 59 >= _8 * 37 + F * u + 81 * 59 + bb * 91,
  b4 = g(2 * a(f(r * bx + 30 * 19))) > g(a(r * r + 30 * G) + a(19 * 19 + 18 * 18)),
  b5 = 30 * G + 19 * bu + bi * bi + 86 * bF >= 82 * 30 + bu * bF + bF * bi + 30 * 19,
  b6 = c((85 + _7 + 47 + _9) / 4) < c(e((a(47) + a(_7) + a(bD) + a(58)) / 4)),
  b7 = c((74 + bp + 19 + 48) / 4) >= c(e((a(E) + a(19) + a(bc) + a(bp)) / 4)),
  b8 = g(2 * a(f(30 * bk + B * 54))) > g(a(G * 30 + B * 54) + a(bk * bk + B * 54)),
  b9 = g(2 * a(f(E * 37 + bn * 9))) <= g(a(63 * bn + 74 * 74) + a(37 * 37 + Z * Z)),
  ca = g(2 * a(f(_2 * _2 + 73 * _7))) > g(a(_2 * 17 + _4 * _4) + a(_2 * _2 + _7 * _7)),
  cb = g(2 * a(f(bx * 75 + 15 * 15))) <= g(a(15 * p + 18 * bx) + a(q * 75 + 15 * 15)),
  cc = c((70 + J + bm) / 3) >= c(e((a(J) + a(bm) + a(r)) / 3)),
  cd = c((86 + u + 59) / 3) >= c(e((a(59) + a(81) + a(bF)) / 3)),
  ce = u * 81 + 51 * by + bh * bh + B * 54 < 81 * bh + B * u + bh * 51 + by * B,
  cf = bl * bl + v * v + O * O + 23 * S < 23 * 2 + 2 * 79 + v * 53 + bl * 23,
  cg = V * V + 18 * ba + by * 51 >= V * by + 51 * ba + ba * V,
  ch = 74 * 74 + 9 * Z + bi * 82 < I * bi + 82 * 9 + Z * I,
  ci = c((V + P + 82 + 49) / 4) >= c(e((a(82) + a(P) + a(V) + a(bk)) / 4)),
  cj = c((28 + 18 + _3) / 3) >= c(e((a(_3) + a(D) + a(28)) / 3));
var ck, cl, cm, cn, co, cp, cq, cs, ct, cu;
var cv;
var cw = +ci,
  cx = +ci,
  cy = +ci;
String.prototype.s = function (a) {
  var b = [];
  for (var _c = 0; _c < this.length; _c += a) {
    b.push(this.slice(_c, _c + a));
  }
  return b;
};
var cz = {
  B: function B(a) {
    var b = Array.from(a);
    for (var _c2 = 0, _d = a.length - 1; _c2 < _d; _c2++, _d--) {
      var _a = b[_c2];
      b[_c2] = b[_d];
      b[_d] = _a;
    }
    return b.join("");
  }
};
var cA = "";
var cB = new Array(21);
cA = cz.B("ccdi", 2);
cB[0] = cA.s(2);
cA = cz.B("popFR_", 3);
cB[1] = cA.s(3);
cA = cz.B("dnibnioCspiTedontinillachsupedoNepyt", 4);
cB[2] = cA.s(4);
cA = cz.B("seniLrewoPlebaLtnuocylppa", 5);
cB[3] = cA.s(5);
cA = cz.B("gnirtstacnochtgneldImetIevitca", 6);
cB[4] = cA.s(6);
cA = cz.B("tluafedssalcccetucexesretteselbisiv", 7);
cB[5] = cA.s(7);
cA = cz.B("gnirtSotytreporpycagelccnioCnocispiTnociretsigerelbatirw", 8);
cB[6] = cA.s(8);
cA = cz.B("tnenopmoCseniLnocirewoPnociepytotorp", 9);
cB[7] = cA.s(9);
cA = cz.B("eludoMse__rotaroced_tnuoCmeti_elbaremune", 10);
cB[8] = cA.s(10);
cA = cz.B("tnuoCmetIIUlebaLtnuoc_rezilaitini", 11);
cB[9] = cA.s(11);
cA = cz.B("elbarugifnoc", 12);
cB[10] = cA.s(12);
cA = cz.B("esooLstirehnist.tnatsnoC/.", 13);
cB[11] = cA.s(13);
cA = cz.B("st.tnuoCmetIIU/.", 16);
cB[12] = cA.s(16);
cA = cz.B("dezilaitinIsihTtressa", 21);
cB[13] = cA.s(21);
cA = cz.B("juZiLYc2QTa8Jlzqq303158", 23);
cB[14] = cA.s(23);
cA = cz.B("rotpircseDdetaroceDylppa", 24);
cB[15] = cA.s(24);
cA = cz.B("ytreporPenifeDrezilaitini", 25);
cB[16] = cA.s(25);
cA = cz.B("secruoser/lautriv_///:sknuhc", 28);
cB[17] = cA.s(28);
cA = cz.B("st.tnuoCmetIIU/lautriv_///:sknuhc", 33);
cB[18] = cA.s(33);
cA = cz.B("sj.srepleHlebaBoLdoMnigulPpullor/.", 34);
cB[19] = cA.s(34);
cA = cz.B("secruoser/stropmi-etisiuqererp///:lautriv", 41);
cB[20] = cA.s(41);
var cC = "undefined,";
function cD(a) {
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
var cE = cD(cC);
if (cw) {
  ck = cB[6][1];
  cl = cB[17][0];
  cm = cB[12][0];
  cn = cB[18][0];
  co = cB[19][0];
  cp = cB[0][1];
  cq = cB[11][0];
  cs = "";
  ct = "x";
  cu = cB[4][0];
  cv = cB[9][0];
}
cw = 0;
cA = null;
cC = null;
function cF(a, b, c) {
  var d = a[b];
  a[b] = a[c];
  a[c] = d;
}
System[ck](cl, [cm], function () {
  return function () {
    var a = cB,
      b = a[5],
      cO = b[1],
      cP = b[2];
    var c;
    c = _defineProperty2(_defineProperty2({}, cO, 0), cP, 0);
    c[cO] = [null];
    c[cP] = function () {};
    return c;
  }[cB[3][0]]();
});
System[ck](cn, [co, cp, cq], function (a) {
  if (cx && bI) {
    cs += cv;
  }
  cx = 0;
  var b = cB;
  var c, d, e, f, g, h, i, j, k, l;
  return function () {
    if (cy && bQ) {
      cs = "iconTips";
    }
    if (cy && ch) {
      cs += cu;
    }
    cy = 0;
    var b = cB,
      m = b[5],
      cS = m[1],
      cT = m[2];
    var n;
    n = _defineProperty2(_defineProperty2({}, cS, 0), cT, 0);
    n[cS] = [function (a) {
      var b = cB;
      c = a[b[15][0]], d = a[b[11][1]], e = a[b[16][0]], f = a[b[13][0]];
    }, function (a) {
      var b = cB;
      g = a[b[6][4]], h = a[b[8][2]], i = a[b[3][2]], j = a[b[2][1]], k = a[b[7][3]];
    }, function (a) {
      l = a[cB[4][1]];
    }];
    n[cT] = function () {
      var b = cB,
        m = b[6],
        n = b[7],
        o = b[9],
        p = b[1][0],
        q = o[2],
        r = b[3][0],
        s = b[7][0],
        c4 = b[10][0],
        c5 = b[8][0],
        c6 = b[6][0],
        c7 = o[0];
      var t, u;
      var v, w, x, y, z, A, B, C, D, E, F, G, H;
      g[p][b[2][2]]({}, b[14][0], q, void 0);
      t = h[b[5][3]], u = h[m[5]];
      a(q, (v = t(q), w = u(function () {
        var a = cB;
        var b;
        b = function () {
          var a = cB,
            c9 = a[2][0],
            da = a[5][0];
          var b;
          b = _defineProperty2(_defineProperty2({}, c9, 0), da, 0);
          b[c9] = 0;
          b[da] = 0;
          return b;
        }[a[3][0]]();
        b[a[2][0]] = i;
        b[a[5][0]] = !0;
        return b;
      }[r]()), x = u(function () {
        var a = cB;
        var b;
        b = function () {
          var a = cB,
            dd = a[2][0],
            de = a[5][0];
          var b;
          b = _defineProperty2(_defineProperty2({}, dd, 0), de, 0);
          b[dd] = 0;
          b[de] = 0;
          return b;
        }[a[3][0]]();
        b[a[2][0]] = j;
        b[a[5][0]] = !0;
        return b;
      }[r]()), y = u(function () {
        var a = cB;
        var b;
        b = function () {
          var a = cB,
            dh = a[2][0],
            di = a[5][0];
          var b;
          b = _defineProperty2(_defineProperty2({}, dh, 0), di, 0);
          b[dh] = 0;
          b[di] = 0;
          return b;
        }[a[3][0]]();
        b[a[2][0]] = j;
        b[a[5][0]] = !0;
        return b;
      }[r]()), z = u(function () {
        var a = cB;
        var b;
        b = function () {
          var a = cB,
            dl = a[2][0],
            dm = a[5][0];
          var b;
          b = _defineProperty2(_defineProperty2({}, dl, 0), dm, 0);
          b[dl] = 0;
          b[dm] = 0;
          return b;
        }[a[3][0]]();
        b[a[2][0]] = j;
        b[a[5][0]] = !0;
        return b;
      }[r]()), A = u(function () {
        var a = cB;
        var b;
        b = function () {
          var a = cB,
            dq = a[2][0],
            dr = a[5][0];
          var b;
          b = _defineProperty2(_defineProperty2({}, dq, 0), dr, 0);
          b[dq] = 0;
          b[dr] = 0;
          return b;
        }[a[3][0]]();
        b[a[2][0]] = j;
        b[a[5][0]] = !0;
        return b;
      }[r]()), v((D = c((C = function (a) {
        var b = cB;
        var c;
        c = function c() {
          var b = cB,
            c = b[4],
            d = b[7];
          var g;
          g = arguments;
          for (var h, i = g[c[2]], j = new Array(i), k = 0; k < i; k++) j[k] = g[k];
          return h = a[b[2][3]][b[3][0]](a, [this][c[3]](j)) || this, e(h, b[9][1], D, f(h)), e(h, d[1], E, f(h)), e(h, cs, F, f(h)), e(h, d[2], G, f(h)), e(h, b[6][3], H, f(h)), h[b[8][1]] = null, h;
        };
        return d(c, a), c[b[7][0]][b[2][4]] = function (a) {
          var b = cB,
            c = b[3],
            d = b[6],
            e = b[2],
            f = b[7],
            g = b[9][1],
            h = b[3][1],
            i = b[4][0],
            j = b[0][0];
          this[b[8][1]] = a, this[g][b[4][4]] = ct + a[h][d[6]](), this[g][e[5]][i] = a[h] >= 1, this[f[1]][i] = a[j] == l[c[3]], this[cs][i] = a[j] == l[e[6]], this[f[2]][i] = a[j] == l[c[4]], this[d[3]][i] = a[j] == l[e[7]];
        }, c;
      }(k))[s], b[9][1], [w], _defineProperty2(_defineProperty2(_defineProperty2(_defineProperty2({}, c4, !0), c5, !0), c6, !0), c7, function () {
        return null;
      })), E = c(C[s], n[1], [x], _defineProperty2(_defineProperty2(_defineProperty2(_defineProperty2({}, c4, !0), c5, !0), c6, !0), c7, null)), F = c(C[s], cs, [y], _defineProperty2(_defineProperty2(_defineProperty2(_defineProperty2({}, c4, !0), c5, !0), c6, !0), c7, null)), G = c(C[s], n[2], [z], _defineProperty2(_defineProperty2(_defineProperty2(_defineProperty2({}, c4, !0), c5, !0), c6, !0), c7, null)), H = c(C[s], m[3], [A], _defineProperty2(_defineProperty2(_defineProperty2(_defineProperty2({}, c4, !0), c5, !0), c6, !0), c7, null)), B = C)) || B));
      g[p][b[1][1]]();
    };
    return n;
  }[b[2][8]](this)[b[3][0]]();
});
(function (a) {
  var b = cB;
  a(b[20][0], b[17][0]);
})(function (a, b) {
  var c = cB;
  System[c[6][1]](a, [b], function (a, b) {
    var c = cB;
    return function () {
      var b = cB,
        c = b[5],
        dL = c[1],
        dM = c[2];
      var d;
      d = _defineProperty2(_defineProperty2({}, dL, 0), dM, 0);
      d[dL] = [function (b) {
        var c = cB;
        var d;
        d = {};
        for (var e in b) {
          if (e !== c[5][4] && e !== c[8][3]) d[e] = b[e];
        }
        a(d);
      }];
      d[dM] = function () {};
      return d;
    }[c[3][0]]();
  });
}); //WXAG_OBF_PLUGIN_BY_(eyJhbGdvX3ZlcnNpb24iOjEsIm9iZl9sZXZlbCI6Mywib2JmX3N1Yl9sZXZlbCI6MCwid2F0ZXJtYXJrX2xldmVsIjoxLCJwbHVnaW5fcHJvdGVjdF9sZXZlbCI6MCwic2tpcF9yZW5hbWVfdmFyX2luX3RvcF9zY29wZSI6dHJ1ZSwiaXNfZGVidWciOjAsInRpbWVfc3RyIjoiMjAyNi0xMS0yNyAxNjoxMDozMyJ9) 
 			}); 	require("subpackages/resources/game.js");
 	