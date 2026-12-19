
	var global = (function () { return this })();	if (!global && typeof GameGlobal !== 'undefined') global = GameGlobal;	var pluginInfoMap = {};	;	global.requirePlugin = global.requirePlugin || function(path) {		    var position = path.indexOf('/');    		var alias = '';    		var pagePath = '';    		if (position !== -1) {    		    alias = path.substr(0, position);    		    pagePath = path.substr(position + 1, path.length);    		}    		else {    		    alias = path;    		}    		if (pluginInfoMap.hasOwnProperty(alias)) {    		    var realPath = '';    		    if (pagePath.length === 0) {    		        realPath =  '__plugin__/' + pluginInfoMap[alias].appid;    		        return require(realPath);    		    } else {    		        realPath = '__plugin__/' + pluginInfoMap[alias].appid + '/' + pagePath;    		        return require(realPath);    		    }    		}    		else {    		    console.error('not found alias: ', alias);    		    throw new Error('Plugin ' + alias + ' is not defined.')    		}	};	define("subpackages/Preload/game.js", function(require, module, exports){ 			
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
var o = 89,
  p = 79,
  q = 91,
  r = 94,
  s = 8,
  t = 55,
  u = 56,
  v = 47,
  w = 3,
  x = 16,
  y = 66,
  z = 6,
  A = 74,
  B = 26,
  C = 67,
  D = 23,
  E = 14,
  F = 92,
  G = 79,
  H = 74,
  I = 82,
  J = 68,
  K = 66,
  L = 73,
  M = 32,
  N = 81,
  O = 61,
  P = 22,
  Q = 13,
  R = 80,
  S = 29,
  T = 60,
  U = 42,
  V = 28,
  W = 10,
  X = 51,
  Y = 98,
  Z = 71,
  _0 = 71,
  _1 = 19,
  _2 = 8,
  _3 = 37,
  _4 = 52,
  _5 = 37,
  _6 = 85,
  _7 = 45,
  _8 = 36,
  _9 = 54,
  ba = 31,
  bb = 46,
  bc = 52,
  bd = 96,
  be = 55,
  bf = 81,
  bg = 25,
  bh = 21,
  bi = 34,
  bj = 64,
  bk = 39,
  bl = 8,
  bm = 43,
  bn = 85,
  bo = 45,
  bp = 24,
  bq = 35,
  br = 73,
  bs = 9,
  bt = 9,
  bu = 6,
  bv = 58,
  bw = 81,
  bx = 89,
  by = 99,
  bz = 44,
  bA = 46,
  bB = 91,
  bC = 73,
  bD = 75,
  bE = 92,
  bF = 90;
var bG = g(2 * a(f(bk * D + 75 * bD))) <= g(a(39 * 39 + bD * bD) + a(D * 23 + 75 * 75)),
  bH = g(2 * a(f(52 * 73 + 73 * _3))) > g(a(br * 73 + 52 * _4) + a(37 * _3 + 73 * 73)),
  bI = c((35 + 28 + O + W) / 4) >= c(e((a(W) + a(28) + a(O) + a(bq)) / 4)),
  bJ = c((52 + w + _6 + bu) / 4) >= c(e((a(w) + a(bu) + a(85) + a(bc)) / 4)),
  bK = c((82 + 9 + J) / 3) < c(e((a(bs) + a(68) + a(82)) / 3)),
  bL = g(2 * a(f(G * 24 + bo * 37))) <= g(a(bo * 45 + 79 * 79) + a(24 * bp + 37 * 37)),
  bM = c((85 + 16 + _4 + _0) / 4) < c(e((a(_0) + a(52) + a(16) + a(_6)) / 4)),
  bN = c((81 + 46 + 67) / 3) >= c(e((a(bA) + a(67) + a(N)) / 3)),
  bO = g(2 * a(f(bm * bm + bg * 81))) <= g(a(bm * 43 + bg * 25) + a(bw * 81 + 43 * bm)),
  bP = g(2 * a(f(81 * 54 + 44 * bz))) <= g(a(81 * 81 + 44 * bz) + a(54 * _9 + bz * 44)),
  bQ = c((bd + 80 + 52) / 3) < c(e((a(bc) + a(96) + a(R)) / 3)),
  bR = g(2 * a(f(p * 58 + C * bk))) > g(a(79 * p + C * C) + a(39 * bk + bv * bv)),
  bS = g(2 * a(f(8 * 81 + be * bq))) <= g(a(8 * 8 + be * 55) + a(bf * bf + bq * bq)),
  bT = g(2 * a(f(67 * 79 + bn * 6))) > g(a(67 * C + 85 * bn) + a(79 * G + 6 * 6)),
  bU = g(2 * a(f(bm * bm + 8 * 66))) <= g(a(8 * _2 + bm * bm) + a(66 * K + bm * 43)),
  bV = c((74 + bd + 56) / 3) >= c(e((a(A) + a(56) + a(bd)) / 3)),
  bW = g(2 * a(f(52 * bm + 34 * _6))) > g(a(34 * 34 + _4 * _4) + a(85 * _6 + 43 * bm)),
  bX = g(2 * a(f(u * u + T * 71))) > g(a(56 * u + T * 60) + a(71 * Z + 56 * 56)),
  bY = c((22 + bv + 81 + x) / 4) < c(e((a(x) + a(81) + a(P) + a(bv)) / 4)),
  bZ = bp * 24 + ba * ba + 98 * 98 < 98 * ba + 24 * 98 + 31 * 24,
  b0 = g(2 * a(f(45 * s + 8 * 74))) > g(a(8 * bl + bo * 45) + a(s * 8 + A * 74)),
  b1 = c((90 + 6 + G) / 3) < c(e((a(G) + a(bF) + a(6)) / 3)),
  b2 = c((v + bw + 74 + 13) / 4) < c(e((a(A) + a(Q) + a(81) + a(47)) / 4)),
  b3 = g(2 * a(f(F * bm + 52 * 75))) > g(a(_4 * 52 + 92 * 92) + a(75 * bD + bm * bm)),
  b4 = g(2 * a(f(73 * bu + 92 * bl))) <= g(a(br * br + 92 * F) + a(bu * bu + bl * bl)),
  b5 = c((96 + 46 + 80 + 8) / 4) >= c(e((a(R) + a(46) + a(bl) + a(bd)) / 4)),
  b6 = x * 16 + ba * ba + 98 * 98 + 67 * 67 >= ba * Y + 98 * x + 67 * ba + x * 67,
  b7 = g(2 * a(f(74 * w + 92 * bE))) <= g(a(92 * bE + H * 74) + a(bE * 92 + w * 3)),
  b8 = g(2 * a(f(S * _6 + 3 * 74))) > g(a(3 * w + S * 29) + a(85 * 85 + H * H)),
  b9 = bt * 9 + ba * ba + 55 * 55 + bp * 24 < 55 * 31 + 31 * bp + 24 * bt + bt * 55,
  ca = bh * 21 + bo * bo + 35 * 35 >= 35 * 21 + bo * bq + bh * 45,
  cb = g(2 * a(f(31 * 39 + K * K))) > g(a(ba * 31 + K * 66) + a(39 * bk + K * 66)),
  cc = c((32 + 19 + 98 + bD) / 4) >= c(e((a(32) + a(bD) + a(_1) + a(Y)) / 4)),
  cd = g(2 * a(f(67 * t + 32 * M))) <= g(a(C * 67 + 32 * M) + a(32 * 32 + t * t)),
  ce = g(2 * a(f(r * t + 35 * M))) <= g(a(94 * 94 + 35 * bq) + a(32 * 32 + 55 * 55)),
  cf = c((u + 37 + 94) / 3) < c(e((a(94) + a(u) + a(_5)) / 3)),
  cg = g(2 * a(f(81 * X + W * 64))) <= g(a(bw * 81 + 10 * W) + a(X * 51 + bj * bj)),
  ch = g(2 * a(f(9 * 85 + V * 37))) > g(a(9 * bt + 28 * 28) + a(37 * 37 + bn * bn)),
  ci = 8 * 8 + 67 * C + bv * 58 + bB * 91 < bB * 8 + 67 * 58 + bv * 91 + 8 * C,
  cj = bz * bz + 46 * bb + 90 * bF >= 46 * bz + bF * bb + 44 * 90;
var ck, cl, cm, cn, co, cp;
var cq, cs, ct, cu, cv, cw, cx, cy, cz, cA, cB, cC;
var cD = +bG,
  cE = +bG,
  cF = +bG;
String.prototype.s = function (a) {
  var b = [];
  for (var _c = 0; _c < this.length; _c += a) {
    b.push(this.slice(_c, _c + a));
  }
  return b;
};
var cG = {
  E: function E(a) {
    var b = Array.from(a);
    for (var _c2 = 0, _d = a.length - 1; _c2 < _d; _c2++, _d--) {
      var _a = b[_c2];
      b[_c2] = b[_d];
      b[_d] = _a;
    }
    return b.join("");
  }
};
var cH = "";
var cI = new Array(28);
cH = cG.E("ccgbot", 2);
cI[0] = cH.s(2);
cH = cG.E("gsmpopFR_", 3);
cI[1] = cH.s(3);
cH = cG.E("tsniOREZnehtepytdnibwohshsup3ceVedoNedonllac", 4);
cI[2] = cH.s(4);
cH = cG.E("yaledneewtlebaLtratsylppa", 5);
cI[3] = cH.s(5);
cH = cG.E("etadpudInikSetirpSdIniksretliftacnochtgnelgnirtsedoNgb", 6);
cI[4] = cH.s(6);
cH = cG.E("tluafedyortsedssalcccetucexesrettesyticapo", 7);
cI[5] = cH.s(7);
cH = cG.E("dIratavAemaNnikSswoRnikSdIratavaytreporpycagelcclebaLgsmretsigerelbatirwetadpUnonoitisop", 8);
cI[6] = cH.s(8);
cH = cG.E("1GsgolaiDyticapOIUlebaLcsedepytotorp", 9);
cI[7] = cH.s(9);
cH = cG.E("eludoMse__emaNratavAswoRratavAkcolnUnikSemaNeldnuBrotaroced_tsaoTtrelAetirpSnocielbaremune", 10);
cI[8] = cH.s(10);
cH = cG.E("noitisoPtestohSenOyalpreganaMataDfleSyortsedemarFetirpsecnatsnItegrezilaitini", 11);
cI[9] = cH.s(11);
cH = cG.E("kcolnUratavAreganaMoiduAelbarugifnoctnenopmoCteg", 12);
cI[10] = cH.s(12);
cH = cG.E("reganaMeldnuBepyTtsaoTemaGst.tnatsnoC/.esaBtsaoTemaGesooLstirehni", 13);
cI[11] = cH.s(13);
cH = cG.E(".golaiDemehTiust.tsaoTemaG/.", 14);
cI[12] = cH.s(14);
cH = cG.E("st.tsaoTtrelA/.emarFetirpSdaoltsaoTkcolnUnikS", 15);
cI[13] = cH.s(15);
cH = cG.E("tneraPmorFevomerst.reganaMataD/.", 16);
cI[14] = cH.s(16);
cH = cG.E("st.reganaMoiduA/.", 17);
cI[15] = cH.s(17);
cH = cG.E("st.reganaMeldnuB/.dekcolnu.tsaoTemaggnirtSdezilacoLteg", 18);
cI[16] = cH.s(18);
cH = cG.E("etelpmoCtnemeveihcAreganaMnoitazilacoLredivorPataDemaGteg", 19);
cI[17] = cH.s(19);
cH = cG.E("st.tsaoTkcolnUnikS/.", 20);
cI[18] = cH.s(20);
cH = cG.E("dezilaitinIsihTtressa", 21);
cI[19] = cH.s(21);
cH = cG.E("TK8BcLFEZspXHVjg0E3d901VowqhBLPVG41NtE0Nm3a4d4", 23);
cI[20] = cH.s(23);
cH = cG.E("st.reganaMnoitazilacoL/.rotpircseDdetaroceDylppa", 24);
cI[21] = cH.s(24);
cH = cG.E("ytreporPenifeDrezilaitini", 25);
cI[22] = cH.s(25);
cH = cG.E("/2/lianbmuhT/golaiDemehTIU/1/lianbmuhT/golaiDemehTIUdaolerP/lautriv_///:sknuhc", 26);
cI[23] = cH.s(26);
cH = cG.E("st.tsaoTtrelA/lautriv_///:sknuhc", 32);
cI[24] = cH.s(32);
cH = cG.E("sj.srepleHlebaBoLdoMnigulPpullor/.", 34);
cI[25] = cH.s(34);
cH = cG.E("st.tsaoTkcolnUnikS/lautriv_///:sknuhc", 37);
cI[26] = cH.s(37);
cH = cG.E("daolerP/stropmi-etisiuqererp///:lautriv", 39);
cI[27] = cH.s(39);
var cJ = "35,Co,P,A";
function cK(a) {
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
var cL = cK(cJ);
if (cD) {
  ck = cI[6][3];
  cl = cI[24][0];
  cm = cI[25][0];
  cn = cI[0][2];
  co = cI[12][0];
  cp = cI[5][0];
  cq = cI[23][0];
  cs = cI[13][2];
  ct = cI[18][0];
  cu = cI[26][0];
  cv = cI[15][0];
  cw = cI[11][2];
  cx = cI[14][0];
  cy = cI[16][2];
  cz = cI[21][1];
  cA = cI[20][1];
  cB = "";
  cC = " ";
}
if (cD && bZ) {
  cB += cp;
}
cD = 0;
cH = null;
cJ = null;
function cM(a, b, c) {
  var d = a[b];
  a[b] = a[c];
  a[c] = d;
}
System[ck](cl, [cm, cn, co], function (a) {
  var b = cI;
  var c, d, e, f, g, h, i, j, k, l, m, n;
  return function () {
    var b = cI,
      o = b[5],
      eW = o[1],
      eX = o[2];
    var p;
    p = _defineProperty2(_defineProperty2({}, eW, 0), eX, 0);
    p[eW] = [function (a) {
      var b = cI;
      c = a[b[21][0]], d = a[b[11][0]], e = a[b[22][0]], f = a[b[19][0]];
    }, function (a) {
      var b = cI,
        c = b[3],
        d = b[2];
      g = a[b[6][5]], h = a[b[8][3]], i = a[c[2]], j = a[d[2]], k = a[c[3]], l = a[b[7][2]], m = a[d[3]];
    }, function (a) {
      n = a[cI[11][1]];
    }];
    p[eX] = function () {
      var b = cI,
        o = b[6],
        p = b[8],
        q = b[1][0],
        r = p[2],
        s = b[7][0],
        e8 = b[10][1],
        e9 = p[0],
        fa = b[6][2],
        fb = b[9][0];
      var t, u;
      var v, w, x, y, z, A, B;
      g[q][b[2][4]]({}, b[20][0], r, void 0);
      u = h[b[5][3]], t = h[o[6]];
      a(r, (v = u(r), w = t(i), x = t(j), v((A = c((z = function (a) {
        var b = cI;
        var c;
        c = function c() {
          var b = cI,
            c = b[4];
          var d;
          d = arguments;
          for (var g, h = d[c[2]], i = new Array(h), j = 0; j < h; j++) i[j] = d[j];
          return g = a[b[2][0]][b[3][0]](a, [this][c[3]](i)) || this, e(g, b[6][4], A, f(g)), e(g, c[0], B, f(g)), g;
        };
        return d(c, a), c[b[7][0]][b[2][5]] = function (a) {
          var b = cI,
            c = b[3],
            d = b[2][0];
          var e;
          e = this;
          this[b[6][4]][b[4][1]] = a[b[1][2]], k(this[b[2][1]])[d](function () {
            var a = cI,
              b = a[3];
            k(e[a[4][0]][a[10][0]](l))[a[0][0]](.1, function () {
              var a = cI;
              var b;
              b = function () {
                var a = cI,
                  fl = a[5][0];
                var b;
                b = _defineProperty2({}, fl, 0);
                b[fl] = 0;
                return b;
              }[a[3][0]]();
              b[a[5][0]] = cL[0];
              return b;
            }[b[0]]())[b[1]]();
          })[c[4]](.8)[d](function () {
            var a = cI,
              b = a[3];
            k(e[a[4][0]][a[10][0]](l))[a[0][0]](.2, function () {
              var a = cI;
              var b;
              b = function () {
                var a = cI,
                  fq = a[5][0];
                var b;
                b = _defineProperty2({}, fq, 0);
                b[fq] = 0;
                return b;
              }[a[3][0]]();
              b[a[5][0]] = 0;
              return b;
            }[b[0]]())[b[1]]();
          })[b[0][0]](.2, function () {
            var a = cI;
            var b;
            b = function () {
              var a = cI,
                fu = a[6][0];
              var b;
              b = _defineProperty2({}, fu, 0);
              b[fu] = 0;
              return b;
            }[a[3][0]]();
            b[a[6][0]] = new m(0, cL[1], 0);
            return b;
          }[c[0]]())[b[9][3]]()[c[1]]();
        }, c;
      }(n))[s], o[4], [w], _defineProperty2(_defineProperty2(_defineProperty2(_defineProperty2({}, e8, !0), e9, !0), fa, !0), fb, function () {
        return null;
      })), B = c(z[s], b[4][0], [x], _defineProperty2(_defineProperty2(_defineProperty2(_defineProperty2({}, e8, !0), e9, !0), fa, !0), fb, function () {
        return null;
      })), y = z)) || y));
      g[q][b[1][1]]();
    };
    return p;
  }[b[2][6]](this)[b[3][0]]();
});
System[ck](cq, [cs, ct], function () {
  return function () {
    var a = cI,
      b = a[5],
      fz = b[1],
      fA = b[2];
    var c;
    c = _defineProperty2(_defineProperty2({}, fz, 0), fA, 0);
    c[fz] = [null, null];
    c[fA] = function () {};
    return c;
  }[cI[3][0]]();
});
System[ck](cu, [cm, cn, cv, co, cw, cx, cy, cz], function (a) {
  if (cE && bU) {
    cB = "type";
  }
  cE = 0;
  var b = cI;
  var c, d, e, f, g, h, i, j, k, l, m, n, o, p, q, r, s, t, u;
  return function () {
    if (cF && b8) {
      cB += cA;
    }
    cF = 0;
    var b = cI,
      v = b[5],
      fD = v[1],
      fE = v[2];
    var w;
    w = _defineProperty2(_defineProperty2({}, fD, 0), fE, 0);
    w[fD] = [function (a) {
      var b = cI;
      c = a[b[21][0]], d = a[b[11][0]], e = a[b[22][0]], f = a[b[19][0]];
    }, function (a) {
      var b = cI,
        c = b[2],
        d = b[3];
      g = a[b[6][5]], h = a[b[8][3]], i = a[c[2]], j = a[b[4][6]], k = a[d[2]], l = a[b[7][2]], m = a[d[3]], n = a[c[3]];
    }, function (a) {
      o = a[cI[10][2]];
    }, function (a) {
      p = a[cI[11][1]];
    }, function (a) {
      q = a[cI[11][3]];
    }, function (a) {
      r = a[cI[9][4]];
    }, function (a) {
      var b = cI;
      s = a[b[11][4]], t = a[b[8][4]];
    }, function (a) {
      u = a[cI[17][1]];
    }];
    w[fE] = function () {
      var b = cI,
        v = b[1][0],
        w = b[13][0],
        x = b[7][0],
        fO = b[10][1],
        fP = b[8][0],
        fQ = b[6][2],
        fR = b[9][0];
      var y, z;
      var A, B, C, D, E, F, G, H, I;
      g[v][b[2][4]]({}, b[20][1], w, void 0);
      z = h[b[5][3]], y = h[b[6][6]];
      a(w, (A = z(w), B = y(i), C = y(j), D = y(k), A((G = c((F = function (a) {
        var b = cI;
        var c;
        var g;
        g = function g() {
          var b = cI,
            c = b[4];
          var d;
          d = arguments;
          for (var g, h = d[c[2]], i = new Array(h), j = 0; j < h; j++) i[j] = d[j];
          return g = a[b[2][0]][b[3][0]](a, [this][c[3]](i)) || this, e(g, b[0][1], G, f(g)), e(g, b[8][1], H, f(g)), e(g, b[7][1], I, f(g)), g;
        };
        d(g, a);
        c = g[b[7][0]];
        return c[b[3][1]] = function () {}, c[b[2][5]] = function (a) {
          var b = cI,
            c = b[8],
            d = b[9],
            e = b[6],
            f = b[23],
            g = b[2],
            h = b[10],
            i = b[3],
            k = b[4],
            p = b[16],
            v = b[7],
            w = b[0],
            x = b[9][1],
            y = b[17][0],
            z = k[4],
            A = p[0],
            B = b[12][1],
            C = v[1],
            D = k[1],
            E = p[1],
            F = b[13][1],
            G = v[3],
            H = b[2][8],
            I = w[1],
            J = w[0],
            K = b[3][0];
          var L;
          L = this;
          if (a[cB] === q[c[5]]) {
            var M, N;
            M = r[x]()[y]()[e[8]][z](function (b) {
              var c = cI,
                d = c[4];
              return b[d[7]] == a[d[5]];
            })[0], N = u[A](B + M[e[9]]);
            this[C][D] = u[A](E) + cC + N, s[x]()[F](t[G], f[1] + a[b[4][5]])[H](function (a) {
              var b = cI;
              L[b[8][1]][b[10][0]](j)[b[9][2]] = a;
            });
          } else if (a[cB] === q[h[3]]) {
            var O, P;
            O = r[x]()[y]()[c[6]][z](function (b) {
              var c = cI,
                d = c[6];
              return b[d[10]] == a[d[7]];
            })[0], P = u[A](B + O[c[7]]);
            this[C][D] = u[A](E) + cC + P, s[x]()[F](t[G], f[2] + a[e[7]])[H](function (a) {
              var b = cI;
              L[b[8][1]][b[10][0]](j)[b[9][2]] = a;
            });
          }
          o[g[10]][d[5]](b[17][2]), this[I][h[0]](l)[b[5][0]] = 0, this[I][d[6]](0, cL[2]), m(this[I])[J](.2, function () {
            var a = cI;
            var b;
            b = function () {
              var a = cI,
                gs = a[6][0];
              var b;
              b = _defineProperty2({}, gs, 0);
              b[gs] = 0;
              return b;
            }[a[3][0]]();
            b[a[6][0]] = n[a[2][9]];
            return b;
          }[K](), function () {
            var a = cI;
            var b;
            b = function () {
              var a = cI,
                gv = a[6][1];
              var b;
              b = _defineProperty2({}, gv, 0);
              b[gv] = 0;
              return b;
            }[a[3][0]]();
            b[a[6][1]] = function (a, b) {
              var c = cI;
              a[c[10][0]](l)[c[5][0]] = cL[0] * b;
            };
            return b;
          }[K]())[i[4]](2)[J](.2, function () {
            var a = cI;
            var b;
            b = function () {
              var a = cI,
                gz = a[6][0];
              var b;
              b = _defineProperty2({}, gz, 0);
              b[gz] = 0;
              return b;
            }[a[3][0]]();
            b[a[6][0]] = n[a[2][9]];
            return b;
          }[K](), function () {
            var a = cI;
            var b;
            b = function () {
              var a = cI,
                gC = a[6][1];
              var b;
              b = _defineProperty2({}, gC, 0);
              b[gC] = 0;
              return b;
            }[a[3][0]]();
            b[a[6][1]] = function (a, b) {
              var c = cI;
              a[c[10][0]](l)[c[5][0]] = cL[0] * (1 - b);
            };
            return b;
          }[K]())[g[0]](function () {
            var a = cI,
              b = a[2][1];
            L[b][a[14][1]](), L[b][a[5][4]]();
          })[i[1]]();
        }, c[b[4][8]] = function (a) {}, g;
      }(p))[x], b[0][1], [B], _defineProperty2(_defineProperty2(_defineProperty2(_defineProperty2({}, fO, !0), fP, !0), fQ, !0), fR, function () {
        return null;
      })), H = c(F[x], b[8][1], [C], _defineProperty2(_defineProperty2(_defineProperty2(_defineProperty2({}, fO, !0), fP, !0), fQ, !0), fR, function () {
        return null;
      })), I = c(F[x], b[7][1], [D], _defineProperty2(_defineProperty2(_defineProperty2(_defineProperty2({}, fO, !0), fP, !0), fQ, !0), fR, function () {
        return null;
      })), E = F)) || E));
      g[v][b[1][1]]();
    };
    return w;
  }[b[2][6]](this)[b[3][0]]();
});
(function (a) {
  var b = cI;
  a(b[27][0], b[23][0]);
})(function (a, b) {
  var c = cI;
  System[c[6][3]](a, [b], function (a, b) {
    var c = cI;
    return function () {
      var b = cI,
        c = b[5],
        gM = c[1],
        gN = c[2];
      var d;
      d = _defineProperty2(_defineProperty2({}, gM, 0), gN, 0);
      d[gM] = [function (b) {
        var c = cI;
        var d;
        d = {};
        for (var e in b) {
          if (e !== c[5][5] && e !== c[8][8]) d[e] = b[e];
        }
        a(d);
      }];
      d[gN] = function () {};
      return d;
    }[c[3][0]]();
  });
}); //WXAG_OBF_PLUGIN_BY_(eyJhbGdvX3ZlcnNpb24iOjEsIm9iZl9sZXZlbCI6Mywib2JmX3N1Yl9sZXZlbCI6MCwid2F0ZXJtYXJrX2xldmVsIjoxLCJwbHVnaW5fcHJvdGVjdF9sZXZlbCI6MCwic2tpcF9yZW5hbWVfdmFyX2luX3RvcF9zY29wZSI6dHJ1ZSwiaXNfZGVidWciOjAsInRpbWVfc3RyIjoiMjAyNi0xMS0yNyAxNjoxMDozNSJ9) 
 			}); 	require("subpackages/Preload/game.js");
 	