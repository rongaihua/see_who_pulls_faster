
	var global = (function () { return this })();	if (!global && typeof GameGlobal !== 'undefined') global = GameGlobal;	var pluginInfoMap = {};	;	global.requirePlugin = global.requirePlugin || function(path) {		    var position = path.indexOf('/');    		var alias = '';    		var pagePath = '';    		if (position !== -1) {    		    alias = path.substr(0, position);    		    pagePath = path.substr(position + 1, path.length);    		}    		else {    		    alias = path;    		}    		if (pluginInfoMap.hasOwnProperty(alias)) {    		    var realPath = '';    		    if (pagePath.length === 0) {    		        realPath =  '__plugin__/' + pluginInfoMap[alias].appid;    		        return require(realPath);    		    } else {    		        realPath = '__plugin__/' + pluginInfoMap[alias].appid + '/' + pagePath;    		        return require(realPath);    		    }    		}    		else {    		    console.error('not found alias: ', alias);    		    throw new Error('Plugin ' + alias + ' is not defined.')    		}	};	define("subpackages/DialogsG3/game.js", function(require, module, exports){ 			
"use strict";

var _regeneratorRuntime2 = require("../../@babel/runtime/helpers/regeneratorRuntime");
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
var o = 17,
  p = 90,
  q = 74,
  r = 92,
  s = 95,
  t = 17,
  u = 44,
  v = 30,
  w = 41,
  x = 94,
  y = 44,
  z = 69,
  A = 72,
  B = 52,
  C = 68,
  D = 74,
  E = 95,
  F = 41,
  G = 44,
  H = 5,
  I = 59,
  J = 47,
  K = 58,
  L = 25,
  M = 19,
  N = 17,
  O = 4,
  P = 24,
  Q = 99,
  R = 86,
  S = 61,
  T = 17,
  U = 78,
  V = 49,
  W = 65,
  X = 80,
  Y = 87,
  Z = 4,
  _0 = 29,
  _1 = 73,
  _2 = 62,
  _3 = 44,
  _4 = 3,
  _5 = 50,
  _6 = 70,
  _7 = 24,
  _8 = 43,
  _9 = 33,
  ba = 51,
  bb = 57,
  bc = 43,
  bd = 91,
  be = 81,
  bf = 5,
  bg = 68,
  bh = 43,
  bi = 4,
  bj = 12,
  bk = 22,
  bl = 99,
  bm = 59,
  bn = 89,
  bo = 10,
  bp = 37,
  bq = 90,
  br = 8,
  bs = 65,
  bt = 26,
  bu = 40,
  bv = 40,
  bw = 34,
  bx = 81,
  by = 90,
  bz = 45,
  bA = 20,
  bB = 57,
  bC = 39,
  bD = 10,
  bE = 61,
  bF = 7;
var bG = V * V + 81 * be + 74 * 74 + 37 * 37 < 49 * be + be * bp + 74 * V + bp * q,
  bH = c((_8 + G + 43 + Z) / 4) < c(e((a(43) + a(Z) + a(44) + a(43)) / 4)),
  bI = g(2 * a(f(Y * y + be * 59))) > g(a(Y * 87 + be * 81) + a(y * 44 + I * 59)),
  bJ = g(2 * a(f(90 * 43 + 99 * F))) > g(a(90 * 90 + bl * 99) + a(_8 * _8 + F * F)),
  bK = c((J + B + bl + bB) / 4) < c(e((a(52) + a(57) + a(J) + a(99)) / 4)),
  bL = c((U + bE + z) / 3) >= c(e((a(61) + a(z) + a(U)) / 3)),
  bM = g(2 * a(f(47 * J + bk * 41))) <= g(a(47 * J + 22 * bk) + a(47 * J + w * w)),
  bN = I * I + H * H + 44 * 44 < u * H + 5 * I + I * 44,
  bO = bn * bn + 26 * bt + bg * bg + be * 81 >= 89 * bt + 81 * bg + 68 * bn + bt * be,
  bP = g(2 * a(f(_7 * 72 + bm * bm))) > g(a(_7 * 24 + 59 * bm) + a(bm * bm + 72 * A)),
  bQ = c((_1 + 47 + v) / 3) >= c(e((a(_1) + a(J) + a(30)) / 3)),
  bR = c((ba + 17 + U) / 3) >= c(e((a(51) + a(U) + a(17)) / 3)),
  bS = g(2 * a(f(90 * 90 + 40 * 91))) > g(a(bv * 40 + p * p) + a(bd * 91 + p * 90)),
  bT = c((99 + 34 + bC + O) / 4) >= c(e((a(4) + a(bC) + a(bw) + a(99)) / 4)),
  bU = g(2 * a(f(43 * ba + 80 * bc))) <= g(a(bh * bh + 80 * 80) + a(43 * bc + ba * 51)),
  bV = c((4 + bm + bb + bo) / 4) < c(e((a(Z) + a(57) + a(bo) + a(bm)) / 4)),
  bW = 59 * 59 + q * q + v * 30 >= bm * 74 + q * 30 + v * bm,
  bX = c((bm + 40 + 47) / 3) >= c(e((a(47) + a(59) + a(40)) / 3)),
  bY = g(2 * a(f(K * u + 87 * 17))) > g(a(K * 58 + 87 * Y) + a(44 * u + 17 * t)),
  bZ = g(2 * a(f(45 * _0 + 34 * _1))) <= g(a(34 * 34 + bz * 45) + a(_0 * 29 + 73 * 73)),
  b0 = 61 * 61 + 40 * bu + 17 * 17 >= bu * 17 + S * 40 + N * S,
  b1 = g(2 * a(f(41 * 41 + _9 * Q))) <= g(a(_9 * 33 + 41 * w) + a(w * w + 99 * Q)),
  b2 = g(2 * a(f(58 * 74 + 29 * 65))) <= g(a(K * K + 29 * 29) + a(74 * 74 + 65 * 65)),
  b3 = Z * Z + J * 47 + bF * 7 < J * Z + bF * J + Z * bF,
  b4 = g(2 * a(f(99 * V + 5 * 40))) <= g(a(5 * bf + Q * 99) + a(V * V + bv * 40)),
  b5 = _2 * 62 + 89 * bn + F * F >= bn * F + F * 62 + 62 * bn,
  b6 = g(2 * a(f(69 * G + 92 * r))) > g(a(r * 92 + 69 * z) + a(44 * 44 + r * r)),
  b7 = g(2 * a(f(_4 * 95 + 29 * E))) > g(a(3 * _4 + 29 * 29) + a(95 * s + 95 * E)),
  b8 = 20 * bA + 41 * F + 69 * 69 < 69 * F + bA * 69 + F * 20,
  b9 = g(2 * a(f(10 * 34 + 4 * 81))) > g(a(bo * bo + 4 * O) + a(bw * bw + be * 81)),
  ca = 4 * 4 + bp * bp + H * H + 34 * bw >= Z * bw + H * 37 + 34 * H + bp * 4,
  cb = _1 * 73 + bm * bm + 74 * q < 74 * 73 + 59 * q + 73 * 59,
  cc = c((51 + 12 + 95) / 3) < c(e((a(12) + a(ba) + a(95)) / 3)),
  cd = c((bB + 73 + w + q) / 4) < c(e((a(w) + a(bB) + a(q) + a(_1)) / 4)),
  ce = g(2 * a(f(bB * bu + br * br))) > g(a(57 * bB + 8 * 8) + a(40 * bu + 8 * 8)),
  cf = g(2 * a(f(J * M + 62 * bc))) <= g(a(62 * _2 + J * J) + a(43 * bc + 19 * 19)),
  cg = 90 * 90 + 5 * H + U * 78 >= by * H + H * 78 + U * 90,
  ch = g(2 * a(f(20 * bA + x * K))) <= g(a(bA * bA + x * x) + a(58 * K + 20 * bA)),
  ci = 90 * p + H * H + 37 * 37 < 37 * H + 90 * 37 + 5 * p,
  cj = 4 * Z + M * M + 17 * 17 + bx * bx >= o * bx + 4 * M + 19 * o + 81 * 4;
var ck, cl, cm, cn, co, cp, cq, cs, ct, cu, cv, cw, cx, cy;
var cz, cA, cB, cC;
var cD = +ca;
String.prototype.s = function (a) {
  var b = [];
  for (var _c = 0; _c < this.length; _c += a) {
    b.push(this.slice(_c, _c + a));
  }
  return b;
};
var cE = {
  Q: function Q(a) {
    var b = Array.from(a);
    for (var _c2 = 0, _d = a.length - 1; _c2 < _d; _c2++, _d--) {
      var _a = b[_c2];
      b[_c2] = b[_d];
      b[_d] = _a;
    }
    return b.join("");
  }
};
var cF = "";
var cG = new Array(30);
cF = cE.Q("kpcc", 2);
cG[0] = cF.s(2);
cF = cE.Q("xamgolpopwontxeFR_", 3);
cG[1] = cF.s(3);
cF = cE.Q("gnp.OREZ3ceVedoNdnibepytllachsupnikSneht", 4);
cG[2] = cF.s(4);
cF = cE.Q("egamilebaLerahsylppa", 5);
cG[3] = cF.s(5);
cF = cE.Q("retooBevitcagnirtsnepOnotacnochtgneletirpSmarap_DIniks", 6);
cG[4] = cF.s(6);
cF = cE.Q("tluafederutxetDIemehtssalcccerahSodetucexesrettes", 7);
cG[5] = cF.s(7);
cF = cE.Q("sgnitteSemaNkcinnoitisopeniLniammroftalPDIratavaaremaCiuytreporpycagelccedoNcsedretsigerelbatirw", 8);
cG[6] = cF.s(8);
cF = cE.Q("tneraPtesD2erutxeT1GsgolaiDlrUratavaemiTnepo_epytotorp", 9);
cG[7] = cF.s(9);
cF = cE.Q("eludoMse__nikSegnahcemaNeldnuBetomeRdaolgolaiDedihtnuoCerahSepyTgolaiDmroFesaBIUrotaroced_etirpSogolesolCkcilcegamIerahselbaremune", 10);
cG[8] = cF.s(10);
cF = cE.Q("edoMkraDtesemehTegnahcogol.niaMIUETIRPS_NIKSofnIresUtegmroftalPrucmrofsnarTIUemarFetirpSst.retooB/.emarFetirpsrezilaitiniecnatsnIteg", 11);
cG[9] = cF.s(11);
cF = cE.Q("ratavAegnahctnenopmoCtegreganaMtessaecnOeludehcsrellortnoCIUetirpSratavaelbarugifnoc", 12);
cG[10] = cF.s(12);
cF = cE.Q("reganaMeldnuBst.sgnitteS/.dItnemeveihcAst.mroftalP/.esooLstirehnist.tnatsnoC/.tupnIllAkcolbgolaiDlairTIUlebaLemankcingolaiDerahSIU", 13);
cG[11] = cF.s(13);
cF = cE.Q("nikSlairTylppaeziStnetnoCtesedoNegamIerahSreganaMeliforPetirpSntBylppaedoNtneraPcsedetirpSyhporTkp", 14);
cG[12] = cF.s(14);
cF = cE.Q("st.mroFesaBIU/.emarFetirpSdaol", 15);
cG[13] = cF.s(15);
cF = cE.Q("rotareneGoTcnysa", 16);
cG[14] = cF.s(16);
cF = cE.Q("paMdIelzzuPDInikSst.etirpSnikSIU/.nerdlihCllAevomerst.rellortnoCIU/.edoNemaNdnAratava", 17);
cG[15] = cF.s(17);
cF = cE.Q("st.reganaMeldnuB/.st.golaiDlairTIU/.st.golaiDerahSIU/.", 18);
cG[16] = cF.s(18);
cF = cE.Q("ntBemaGtratS.niaMIUemarFetirpSyhporTkpst.edoNegamIerahS/.st.reganaMeliforP/.etirpSlianbmuhTniks", 19);
cG[17] = cF.s(19);
cF = cE.Q("etirpSyhporTeniLniam", 20);
cG[18] = cF.s(20);
cF = cE.Q("dezilaitinIsihTtressaetirpSnoitaroceDemarf", 21);
cG[19] = cF.s(21);
cF = cE.Q("ssergorPtnemeveihcAdda", 22);
cG[20] = cF.s(22);
cF = cE.Q("S3hB3EERzAqwF1EkGXee4a5rHeHym2BhsY9Jx0S30320a2", 23);
cG[21] = cF.s(23);
cF = cE.Q("rotpircseDdetaroceDylppaetirpSnoitaroceDntBylppa", 24);
cG[22] = cF.s(24);
cF = cE.Q("emarFetirpSyhporTeniLniamytreporPenifeDrezilaitini", 25);
cG[23] = cF.s(25);
cF = cE.Q("3GsgolaiD/lautriv_///:sknuhc", 28);
cG[24] = cF.s(28);
cF = cE.Q("noitaroceDntBemaGtratS.niaMIU", 29);
cG[25] = cF.s(29);
cF = cE.Q("sj.srepleHlebaBoLdoMnigulPpullor/.", 34);
cG[26] = cF.s(34);
cF = cE.Q("st.golaiDlairTIU/lautriv_///:sknuhcst.golaiDerahSIU/lautriv_///:sknuhc", 35);
cG[27] = cF.s(35);
cF = cE.Q("/selzzuP/segamI/golaiDytivitcAylhtnoMIU", 39);
cG[28] = cF.s(39);
cF = cE.Q("3GsgolaiD/stropmi-etisiuqererp///:lautriv/sgFelzzuP/segamI/golaiDytivitcAylhtnoMIU", 41);
cG[29] = cF.s(41);
var cH = "125,A,J%";
function cI(a) {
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
var cJ = cI(cH);
if (cD) {
  ck = cG[6][1];
  cl = cG[24][0];
  cm = cG[16][0];
  cn = cG[16][1];
  co = cG[27][0];
  cp = cG[26][0];
  cq = cG[0][0];
  cs = cG[13][1];
  ct = cG[15][1];
  cu = cG[11][6];
  cv = cG[17][1];
  cw = cG[17][2];
  cx = cG[9][3];
  cy = cG[11][4];
  cz = cG[27][1];
  cA = cG[16][2];
  cB = cG[15][3];
  cC = cG[11][8];
}
cD = 0;
cF = null;
cH = null;
function cK(a, b, c) {
  var d = a[b];
  a[b] = a[c];
  a[c] = d;
}
System[ck](cl, [cm, cn], function () {
  return function () {
    var a = cG,
      b = a[5],
      fA = b[0],
      fB = b[1];
    var c;
    c = _defineProperty2(_defineProperty2({}, fA, 0), fB, 0);
    c[fA] = [null, null];
    c[fB] = function () {};
    return c;
  }[cG[3][0]]();
});
System[ck](co, [cp, cq, cs, ct, cu, cv, cw, cx, cy], function (a) {
  var b = cG;
  var c, d, e, f, g, h, i, j, k, l, m, n, o, p, q, r, s, t, u, v, w, x, y;
  return function () {
    var b = cG,
      z = b[5],
      fE = z[0],
      fF = z[1];
    var A;
    A = _defineProperty2(_defineProperty2({}, fE, 0), fF, 0);
    A[fE] = [function (a) {
      var b = cG;
      c = a[b[22][1]], d = a[b[11][5]], e = a[b[23][0]], f = a[b[19][1]], g = a[b[14][0]];
    }, function (a) {
      var b = cG,
        c = b[2],
        d = b[9];
      h = a[b[6][3]], i = a[b[8][4]], j = a[b[4][2]], k = a[c[6]], l = a[b[3][2]], m = a[c[7]], n = a[b[10][4]], o = a[d[4]], p = a[b[7][4]], q = a[d[5]];
    }, function (a) {
      r = a[cG[8][5]];
    }, function (a) {
      var b = cG;
      s = a[b[10][2]], t = a[b[8][6]];
    }, function (a) {
      u = a[cG[6][7]];
    }, function (a) {
      v = a[cG[12][3]];
    }, function (a) {
      w = a[cG[12][4]];
    }, function (a) {
      x = a[cG[4][8]];
    }, function (a) {
      y = a[cG[11][7]];
    }];
    A[fF] = function () {
      var b = cG,
        z = b[12],
        A = b[1][0],
        B = b[11][0],
        C = b[7][0],
        fQ = b[10][0],
        fR = b[8][0],
        fS = b[6][0],
        fT = b[9][1];
      var D, E;
      var F, G, H, I, J, K, L, M, N, O, P, Q, R, S, T, U, V;
      h[A][b[2][2]]({}, b[21][0], B, void 0);
      D = i[b[5][3]], E = i[b[6][4]];
      a(B, (F = D(B), G = E(j), H = E(j), I = E(k), J = E(k), K = E(j), L = E(l), M = E(w), F((P = c((O = function (a) {
        var b = cG;
        var c;
        var h;
        h = function h() {
          var b = cG,
            c = b[4],
            d = b[12];
          var g;
          g = arguments;
          for (var h, i = g[c[3]], j = new Array(i), k = 0; k < i; k++) j[k] = g[k];
          return h = a[b[2][3]][b[3][0]](a, [this][c[4]](j)) || this, e(h, b[18][0], P, f(h)), e(h, d[0], Q, f(h)), e(h, d[1], R, f(h)), e(h, b[15][0], S, f(h)), e(h, b[10][1], T, f(h)), e(h, b[11][1], U, f(h)), e(h, b[8][1], V, f(h)), h[b[7][1]] = 0, h;
        };
        d(h, a);
        c = h[b[7][0]];
        return c[b[4][5]] = function () {
          var a;
          a = g( /*#__PURE__*/_regeneratorRuntime2().mark(function _callee(a) {
            var b, c, d, e, f, g, h, i, j, k, l, r, t, v, w, x, y, z;
            return _regeneratorRuntime2().wrap(function _callee$(_context) {
              while (1) switch (_context.prev = _context.next) {
                case 0:
                  b = cG, c = b[7], d = b[1], e = b[9], f = b[11], g = b[4], h = b[15], i = b[6], j = b[12], k = j[0], l = b[9][2], r = b[18][0], t = b[2][4], v = j[1], w = b[6][2], x = b[7][2];
                  z = this;
                  this[c[1]] = Date[d[2]](), s[e[0]]()[f[3]](!0), this[k][l] = null, this[r][l] = null, this[b[10][1]][l] = null, this[f[1]][g[6]] = "", this[h[0]][g[7]] = !1, i[8] === a[t] ? this[r][l] = a[b[23][1]] : b[0][1] === a[t] && (this[k][l] = a[b[17][3]]), this[v][h[2]](), console[d[4]](a[w]), a[w] && (a[w][c[5]](this[v]), a[w][i[9]] = m[b[2][8]]);
                  _context.next = 5;
                  return u[e[6]][e[7]](!0);
                case 5:
                  y = _context.sent;
                  y[x] ? n[b[8][9]](y[x], function () {
                    var a = cG;
                    var b;
                    b = function () {
                      var a = cG,
                        gf = a[1][1];
                      var b;
                      b = _defineProperty2({}, gf, 0);
                      b[gf] = 0;
                      return b;
                    }[a[3][0]]();
                    b[a[1][1]] = a[2][9];
                    return b;
                  }[b[3][0]](), function (a, b) {
                    var c = cG,
                      d = cJ,
                      e = c[4],
                      f = d[0],
                      g = c[5][2],
                      h = c[10][1];
                    if (a) z[g]();else {
                      var i, j;
                      z[c[15][0]][e[7]] = !0;
                      j = new o(), i = new p();
                      i[c[3][3]] = b, j[c[5][5]] = i, z[h][c[9][2]] = j, z[h][c[10][5]](q)[c[12][5]](f, f), z[c[11][1]][e[6]] = y[c[6][10]], z[g]();
                    }
                  }) : this[b[5][2]]();
                case 7:
                case "end":
                  return _context.stop();
              }
            }, _callee, this);
          }));
          return function (b) {
            var c;
            c = arguments;
            return a[cG[3][0]](this, c);
          };
        }(), c[b[5][2]] = function () {
          var a = cG,
            b = a[1],
            c = a[10][3];
          var d, e;
          d = this, e = Math[b[5]](0, .2 - (Date[b[2]]() - this[a[7][1]]) / cJ[1]);
          e > 0 ? this[c](function () {
            var a = cG;
            d[a[8][1]][a[3][1]](x[a[9][0]]()[a[6][5]])[a[2][0]](function () {
              var a = cG,
                b = a[9][0];
              v[b]()[a[20][0]](y[a[8][7]]), s[b]()[a[11][3]](!1);
            });
          }, e) : this[c](function () {
            var a = cG;
            d[a[8][1]][a[3][1]](x[a[9][0]]()[a[6][5]])[a[2][0]](function () {
              var a = cG,
                b = a[9][0];
              v[b]()[a[20][0]](y[a[8][7]]), s[b]()[a[11][3]](!1);
            });
          });
        }, c[b[8][2]] = function () {
          var a = cG;
          s[a[9][0]]()[a[8][8]](t[a[11][0]]);
        }, h;
      }(r))[C], b[18][0], [G], _defineProperty2(_defineProperty2(_defineProperty2(_defineProperty2({}, fQ, !0), fR, !0), fS, !0), fT, function () {
        return null;
      })), Q = c(O[C], z[0], [H], _defineProperty2(_defineProperty2(_defineProperty2(_defineProperty2({}, fQ, !0), fR, !0), fS, !0), fT, function () {
        return null;
      })), R = c(O[C], z[1], [I], _defineProperty2(_defineProperty2(_defineProperty2(_defineProperty2({}, fQ, !0), fR, !0), fS, !0), fT, function () {
        return null;
      })), S = c(O[C], b[15][0], [J], _defineProperty2(_defineProperty2(_defineProperty2(_defineProperty2({}, fQ, !0), fR, !0), fS, !0), fT, function () {
        return null;
      })), T = c(O[C], b[10][1], [K], _defineProperty2(_defineProperty2(_defineProperty2(_defineProperty2({}, fQ, !0), fR, !0), fS, !0), fT, function () {
        return null;
      })), U = c(O[C], b[11][1], [L], _defineProperty2(_defineProperty2(_defineProperty2(_defineProperty2({}, fQ, !0), fR, !0), fS, !0), fT, function () {
        return null;
      })), V = c(O[C], b[8][1], [M], _defineProperty2(_defineProperty2(_defineProperty2(_defineProperty2({}, fQ, !0), fR, !0), fS, !0), fT, function () {
        return null;
      })), N = O)) || N));
      h[A][b[1][3]]();
    };
    return A;
  }[b[2][5]](this)[b[3][0]]();
});
System[ck](cz, [cp, cq, cs, ct, cA, cy, cB, cC, cv], function (a) {
  var b = cG;
  var c, d, e, f, g, h, i, j, k, l, m, n, o, p, q, r, s;
  return function () {
    var b = cG,
      t = b[5],
      gy = t[0],
      gz = t[1];
    var u;
    u = _defineProperty2(_defineProperty2({}, gy, 0), gz, 0);
    u[gy] = [function (a) {
      var b = cG;
      c = a[b[22][1]], d = a[b[11][5]], e = a[b[23][0]], f = a[b[19][1]], g = a[b[14][0]];
    }, function (a) {
      var b = cG;
      h = a[b[6][3]], i = a[b[8][4]], j = a[b[4][2]];
    }, function (a) {
      k = a[cG[8][5]];
    }, function (a) {
      var b = cG;
      l = a[b[10][2]], m = a[b[8][6]];
    }, function (a) {
      var b = cG;
      n = a[b[11][9]], o = a[b[8][10]];
    }, function (a) {
      p = a[cG[15][4]];
    }, function (a) {
      q = a[cG[9][8]];
    }, function (a) {
      r = a[cG[6][11]];
    }, function (a) {
      s = a[cG[12][3]];
    }];
    u[gz] = function () {
      var b = cG,
        t = b[1][0],
        u = b[11][2],
        v = b[7][0],
        gI = b[10][0],
        gJ = b[8][0],
        gK = b[6][0],
        gL = b[9][1];
      var w, x;
      var y, z, A, B, C, D, E, F, G, H, I, J, K;
      h[t][b[2][2]]({}, b[21][1], u, void 0);
      x = i[b[5][3]], w = i[b[6][4]];
      a(u, (y = x(u), z = w(j), A = w(j), B = w(j), C = w(j), D = w(j), y((G = c((F = function (a) {
        var b = cG;
        var c;
        var h;
        h = function h() {
          var b = cG,
            c = b[4];
          var d;
          d = arguments;
          for (var g, h = d[c[3]], i = new Array(h), j = 0; j < h; j++) i[j] = d[j];
          return g = a[b[2][3]][b[3][0]](a, [this][c[4]](i)) || this, e(g, b[8][3], G, f(g)), e(g, b[17][0], H, f(g)), e(g, b[19][0], I, f(g)), e(g, b[12][2], J, f(g)), e(g, b[22][0], K, f(g)), g[c[1]] = null, g;
        };
        d(h, a);
        c = h[b[7][0]];
        return c[b[4][5]] = function () {
          var a;
          a = g( /*#__PURE__*/_regeneratorRuntime2().mark(function _callee2(a) {
            var b, c, d, e, f, g, h, i, j;
            return _regeneratorRuntime2().wrap(function _callee2$(_context2) {
              while (1) switch (_context2.prev = _context2.next) {
                case 0:
                  b = cG, c = b[2], d = b[9][0], e = b[13][0], f = c[1], g = b[4][0], h = c[0], i = b[7][3];
                  j = this;
                  this[b[4][1]] = a, n[d]()[e](f + a[g], q[a[g]][b[9][9]])[h](function (a) {
                    var b = cG;
                    j[b[8][3]][b[9][2]] = a;
                  }), n[d]()[e](o[i], b[28][0] + p[a[g]])[h](function (a) {
                    var b = cG,
                      c = b[17][0];
                    j[c] && (j[c][b[9][2]] = a);
                  }), n[d]()[e](o[i], b[29][0] + p[a[g]])[h](function (a) {
                    var b = cG,
                      c = b[19][0];
                    j[c] && (j[c][b[9][2]] = a);
                  }), n[d]()[e](f + a[g], q[a[g]][b[17][4]])[h](function (a) {
                    var b = cG,
                      c = b[12][2];
                    j[c] && (j[c][b[9][2]] = a);
                  }), n[d]()[e](f + a[g], q[a[g]][b[25][0]])[h](function (a) {
                    var b = cG,
                      c = b[22][0];
                    j[c] && (j[c][b[9][2]] = a);
                  });
                case 3:
                case "end":
                  return _context2.stop();
              }
            }, _callee2, this);
          }));
          return function (b) {
            var c;
            c = arguments;
            return a[cG[3][0]](this, c);
          };
        }(), c[b[3][0]] = function () {
          var a = cG,
            b = a[9],
            c = a[8],
            d = a[4],
            e = d[1],
            f = a[5][4],
            g = d[0],
            h = a[6][6];
          this[e][f] && r[b[10]](this[e][f]), this[e][g] && r[c[11]](this[e][g]), this[e][h] && r[a[10][6]](this[e][h]), r[b[11]](!1), s[b[0]]()[a[12][6]](this[e][g]), this[c[2]]();
        }, c[b[8][2]] = function () {
          var a = cG;
          l[a[9][0]]()[a[8][8]](m[a[11][2]]);
        }, h;
      }(k))[v], b[8][3], [z], _defineProperty2(_defineProperty2(_defineProperty2(_defineProperty2({}, gI, !0), gJ, !0), gK, !0), gL, function () {
        return null;
      })), H = c(F[v], b[17][0], [A], _defineProperty2(_defineProperty2(_defineProperty2(_defineProperty2({}, gI, !0), gJ, !0), gK, !0), gL, function () {
        return null;
      })), I = c(F[v], b[19][0], [B], _defineProperty2(_defineProperty2(_defineProperty2(_defineProperty2({}, gI, !0), gJ, !0), gK, !0), gL, function () {
        return null;
      })), J = c(F[v], b[12][2], [C], _defineProperty2(_defineProperty2(_defineProperty2(_defineProperty2({}, gI, !0), gJ, !0), gK, !0), gL, function () {
        return null;
      })), K = c(F[v], b[22][0], [D], _defineProperty2(_defineProperty2(_defineProperty2(_defineProperty2({}, gI, !0), gJ, !0), gK, !0), gL, function () {
        return null;
      })), E = F)) || E));
      h[t][b[1][3]]();
    };
    return u;
  }[b[2][5]](this)[b[3][0]]();
});
(function (a) {
  var b = cG;
  a(b[29][1], b[24][0]);
})(function (a, b) {
  var c = cG;
  System[c[6][1]](a, [b], function (a, b) {
    var c = cG;
    return function () {
      var b = cG,
        c = b[5],
        hk = c[0],
        hl = c[1];
      var d;
      d = _defineProperty2(_defineProperty2({}, hk, 0), hl, 0);
      d[hk] = [function (b) {
        var c = cG;
        var d;
        d = {};
        for (var e in b) {
          if (e !== c[5][6] && e !== c[8][12]) d[e] = b[e];
        }
        a(d);
      }];
      d[hl] = function () {};
      return d;
    }[c[3][0]]();
  });
}); //WXAG_OBF_PLUGIN_BY_(eyJhbGdvX3ZlcnNpb24iOjEsIm9iZl9sZXZlbCI6Mywib2JmX3N1Yl9sZXZlbCI6MCwid2F0ZXJtYXJrX2xldmVsIjoxLCJwbHVnaW5fcHJvdGVjdF9sZXZlbCI6MCwic2tpcF9yZW5hbWVfdmFyX2luX3RvcF9zY29wZSI6dHJ1ZSwiaXNfZGVidWciOjAsInRpbWVfc3RyIjoiMjAyNi0xMS0yNyAxNjowOTo1MyJ9) 
 			}); 	require("subpackages/DialogsG3/game.js");
 	