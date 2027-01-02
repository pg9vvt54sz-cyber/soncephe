// SON CEPHE – gece görüşü ve ortak saat.
// Kasktaki dörtlü gözlük modelin kendi parçasıdır: yükleme sırasında bir kez menteşeden ayrılır, gece gözün önüne iner, gündüz kalkar.
// Görüntünün yeşile dönmesi ton eşlemenin içinde yapılır: ek çizim geçişi, ikinci kamera ya da ekran filtresi yoktur.
import * as T from './lib/three.module.js';

// ---------------------------------------------------------------- ton eşleme: pozlama sayısının 100'lükleri gece görüşü oranını taşır (0..10 → %0..%100), 2000'liği HDR açık demektir
T.ShaderChunk.tonemapping_pars_fragment = T.ShaderChunk.tonemapping_pars_fragment.replace(/vec3 CustomToneMapping\( vec3 color \) \{ return color; \}/, `vec3 CustomToneMapping( vec3 color ) {
  float pz = mod( toneMappingExposure, 4000.0 ), hd = step( 2000.0, pz ); pz -= hd * 2000.0; float nk = floor( pz / 100.0 ); float ex = pz - nk * 100.0; nk *= 0.1;
  const mat3 A = mat3( vec3( 0.59719, 0.07600, 0.02840 ), vec3( 0.35458, 0.90834, 0.13383 ), vec3( 0.04823, 0.01566, 0.83777 ) );
  const mat3 B = mat3( vec3( 1.60475, -0.10208, -0.00327 ), vec3( -0.53108, 1.10813, -0.07276 ), vec3( -0.07367, -0.00605, 1.07602 ) );
  color *= ex / 0.6; color = A * color; color = RRTAndODTFit( color ); color = clamp( B * color, 0.0, 1.0 );
  if ( hd > 0.5 ) { float hl = dot( color, vec3( 0.2126, 0.7152, 0.0722 ) ); color = mix( vec3( hl ), color, 1.20 ); color = clamp( mix( color, color * color * ( 3.0 - 2.0 * color ), 0.32 ) + 0.018 * smoothstep( 0.7, 1.0, hl ), 0.0, 1.0 ); }
  float l = dot( color, vec3( 0.34, 0.5, 0.16 ) ); l = pow( l, 0.82 ) * 1.18; vec3 y = vec3( 0.10, 0.86, 0.24 ) * l + vec3( 0.45, 0.55, 0.42 ) * smoothstep( 0.62, 1.15, l );
  return mix( color, clamp( y, 0.0, 1.0 ), nk ); }
vec3 geceRenk( vec3 c ) { float pz = mod( toneMappingExposure, 4000.0 ), nk = floor( ( pz - step( 2000.0, pz ) * 2000.0 ) / 100.0 ) * 0.1, l = pow( max( 0.0, dot( c, vec3( 0.34, 0.5, 0.16 ) ) ), 0.82 ) * 1.18;
  return mix( c, clamp( vec3( 0.10, 0.86, 0.24 ) * l + vec3( 0.45, 0.55, 0.42 ) * smoothstep( 0.62, 1.15, l ), 0.0, 1.0 ), nk ); }`);
// sis ton eşlemeden sonra karışır: gözlük takılıyken o da yeşile döner (uzak ağaç ve kişiler lila görünmez)
T.ShaderChunk.fog_fragment = T.ShaderChunk.fog_fragment.replace('gl_FragColor.rgb = mix( gl_FragColor.rgb, fogColor, fogFactor );', `vec3 sisR = fogColor;
#ifdef TONE_MAPPING
  sisR = geceRenk( fogColor );
#endif
	gl_FragColor.rgb = mix( gl_FragColor.rgb, sisR, fogFactor );`) ;
export const TON_VAR = /RRTAndODTFit\( color \); color = clamp\( B/.test(T.ShaderChunk.tonemapping_pars_fragment);
export const TON = { hdr: 0, stil: 0 };
export const pozlama = (e, k = 0) => TON.stil * 4000 + (TON.hdr ? 2000 : 0) + Math.min(99, e) + 100 * Math.round(Math.max(0, Math.min(1, k)) * 10);

// Doku netliği: bir üst ayrıntı basamağına kaydırılır. Çözünürlük düşse de kumaş, yüz ve zemin bulanık görünmez; ek çizim geçişi yoktur.
T.ShaderChunk.map_fragment = T.ShaderChunk.map_fragment.replace('texture2D( map, vMapUv )', 'texture2D( map, vMapUv, -0.6 )').replace('diffuseColor *= sampledDiffuseColor;', `#if !defined( USE_ALPHATEST ) && !defined( AZ_AYRINTI )
	float ayB = 0.32 + 0.05 * clamp( floor( ( floor( toneMappingExposure / 4000.0 ) - 10.0 ) * 0.5 ), 0.0, 4.0 ); // (159) düzey yükseldikçe doku daha belirgin: Akıcı 0,32 … Ultra HD 0,52
	sampledDiffuseColor.rgb = max( vec3( 0.0 ), sampledDiffuseColor.rgb * ( 1.0 + ayB ) - texture2D( map, vMapUv, 2.4 ).rgb * ayB ); /* (115) harita yüzeylerinde ayrıntı belirginliği: dokunun kendi bulanık basamağından farkı güçlendirilir; yapraklar değişmez; kişiler AZ_AYRINTI ile dışarıda kalır (karlod.js) */
#endif
	diffuseColor *= sampledDiffuseColor;`);

// ---------------------------------------------------------------- renk stili (Ayarlar › Grafik › Stil; 56 ve 57'de yalnız Renkli vardı, 58'de seçim geri geldi)
// CSS filtresiyle aynı hesap, ekrana yazılan son renkte. Eskiden bütün ekrana filtre olarak uygulanıyordu: telefon her karede görüntüyü tam çözünürlükte bir kez daha işliyordu.
// Numara, pozlama sayısının 4000'liğinde taşınır (0-5 yalnız stil, 6-11 Akıcı + stil, 12-19 Dengeli, HD, HDR, Ultra HD + Renkli'nin iki hâli); doku hedefine çizerken (dürbün, gölge) sıfırlanır (stilBagla), yoksa renk iki kez uygulanırdı.
T.ShaderChunk.colorspace_pars_fragment += `
#ifndef TONE_MAPPING
uniform float toneMappingExposure;
#endif
vec3 stilHesap( vec3 c, float kay ) { float k = floor( toneMappingExposure / 4000.0 ); // 6..19: maç görüntüsü (159). Düzey yükseldikçe renk canlanır, gölge ile ışık daha çok ayrılır; ortalama parlaklık aynı kalır ki göz yorulmasın. P: renk, doygun renkten inen pay, orta tonu aydınlatma, karşıtlık
  if ( k >= 6.0 ) {
    vec4 P = vec4( 0.04, 0.22, 0.20, 0.30 ); if ( k < 12.0 ) k -= 6.0; else { float dz = floor( ( k - 12.0 ) * 0.5 ); k = k - 11.0 - dz * 2.0;
      P = dz < 0.5 ? vec4( 0.10, 0.20, 0.20, 0.38 ) : dz < 1.5 ? vec4( 0.17, 0.18, 0.20, 0.46 ) : dz < 2.5 ? vec4( 0.12, 0.16, 0.42, 0.42 ) : vec4( 0.19, 0.15, 0.44, 0.52 ); }
    float gri = dot( c, vec3( 0.2126, 0.7152, 0.0722 ) );
    float fark = max( c.r, max( c.g, c.b ) ) - min( c.r, min( c.g, c.b ) );
    float canli = P.x - P.y * smoothstep( 0.10, 0.45, fark );
    c = clamp( c + ( c - vec3( gri ) ) * canli, 0.0, 1.0 ); c += c * ( 1.0 - c ) * ( P.z + P.w * ( 2.0 * c - 1.0 ) );
  }
  if ( k < 0.5 || k > 5.5 ) return c; mat3 M; vec3 o; float ust = 1.0;
  if ( k < 1.5 ) { M = mat3( vec3(1.33922,-0.07828,-0.07828),vec3(-0.26276,1.15474,-0.26276),vec3(-0.02646,-0.02646,1.39104) ); o = vec3( -0.02500, -0.02500, -0.02500 ); ust = 1.00; } // renkli
  else if ( k < 2.5 ) { M = mat3( vec3(1.21316,-0.03874,-0.03874),vec3(-0.13006,1.12184,-0.13006),vec3(-0.01310,-0.01310,1.23880) ); o = vec3( -0.03500 ); } // renkli, büyük harita: fotoğraf dokuları zaten doygun, toprak turuncuya dönmesin
  else if ( k < 3.5 ) { M = mat3( vec3(0.98380,0.02777,0.02777),vec3(0.09321,1.04925,0.09321),vec3(0.00939,0.00939,0.96542) ); o = vec3( -0.05820, -0.05820, -0.05820 ); ust = 0.97; } // gercekci
  else if ( k < 4.5 ) { M = mat3( vec3(0.89394,0.01626,0.01626),vec3(0.05457,0.93225,0.05457),vec3(0.00550,0.00550,0.88318) ); o = vec3( 0.05300, 0.05300, 0.05300 ); ust = 1.00; } // yumusak
  else { M = mat3( vec3(0.82799,0.10315,0.08880),vec3(0.28708,0.98654,0.23846),vec3(0.04646,0.04274,0.75284) ); o = vec3( -0.07575, -0.07385, -0.07044 ); ust = 0.95; } // sinematik
  return clamp( M * c + o * kay, 0.0, ust ); } // ust: CSS süzgecinin ara kırpması
vec3 stilRenk( vec3 c ) { return stilHesap( c, 1.0 ); }
vec3 stilEk( vec3 c ) { return stilHesap( c, min( 1.0, 12.0 * max( c.r, max( c.g, c.b ) ) ) ); } // saydam ve toplanan yüzeyler: siyah yer siyah kalır, ışık resminin çevresinde kare görünmez
`;
const STIL_SON = `
#ifdef OPAQUE
	gl_FragColor.rgb = stilRenk( gl_FragColor.rgb );
#else
	gl_FragColor.rgb = stilEk( gl_FragColor.rgb );
#endif
`;
T.ShaderChunk.fog_fragment += STIL_SON; // three'nin bütün hazır malzemeleri bu parçayla biter (sis kapalı olsa da)
for (const k of ['background', 'backgroundCube']) T.ShaderLib[k].fragmentShader = T.ShaderLib[k].fragmentShader.replace('#include <colorspace_fragment>', '#include <colorspace_fragment>\n	gl_FragColor.rgb = stilRenk( gl_FragColor.rgb );');
export const STIL_NO = { klasik: 0, renkli: 1, savas: 2, gercekci: 3, yumusak: 4, sinematik: 5 }; // savas: Renkli'nin büyük harita ve lobi hâli
// duzey: 0 yalnız stil, 1 Akıcı, 2 Dengeli, 3 HD, 4 HDR, 5 Ultra HD (2 ve üstü yalnız Renkli stilinde)
export const stilAyar = (R, no, duzey = 0) => { TON.stil = duzey > 1 && (no === 1 || no === 2) ? 9 + duzey * 2 + no - 2 : no + (duzey ? 6 : 0); R.toneMappingExposure = R.toneMappingExposure % 4000 + (R.getRenderTarget() ? 0 : TON.stil * 4000); };
export function stilBagla(R) { const sr = R.setRenderTarget; R.setRenderTarget = function (h, a, b) { if (TON.stil) R.toneMappingExposure = R.toneMappingExposure % 4000 + (h ? 0 : TON.stil * 4000); return sr.call(R, h, a, b); }; }

// ---------------------------------------------------------------- maç saati: bütün haritalarda hep gündüz
// t: uçağa binildiğinden beri geçen saniye (sunucudan; herkeste aynı): sabahtan öğleden sonraya
export const macSaat = t => 9.6 + 5 * Math.min(1, Math.max(0, t || 0) / 1500);

// ---------------------------------------------------------------- gözlük
const PIV = [-0.092, 0.2125, 0.0036], ACI = 2.16, KAY = [-0.021, -0.019, 0]; // kaskın ölçülü uzayında (ön = −x)
// objektif uçları (merkez, yarıçap); inik hâlde öne bakar
const UC = [[-0.0905, 0.2795, 0.0398, 0.0095], [-0.0905, 0.2795, -0.0326, 0.0095]];
let isima = null; function isimaDoku() { if (isima) return isima; const c = document.createElement('canvas'); c.width = c.height = 64; const g = c.getContext('2d'), r = g.createRadialGradient(32, 32, 1, 32, 32, 31); r.addColorStop(0, 'rgba(190,255,200,1)'); r.addColorStop(0.22, 'rgba(70,255,110,.75)'); r.addColorStop(1, 'rgba(20,220,70,0)'); g.fillStyle = r; g.fillRect(0, 0, 64, 64); isima = new T.CanvasTexture(c); isima.colorSpace = T.SRGBColorSpace; return isima; }
// sahne: ASSETS.Kask.scene (bir kez değiştirilir), olculu: normalized('Kask') kopyası
export function kaskAyir(sahne, olculu) {
  let m = null, n = null; sahne.traverse(o => { if (o.isMesh && !m) m = o; }); olculu.updateMatrixWorld(true); olculu.traverse(o => { if (o.isMesh && !n) n = o; });
  if (!m || !n || m.getObjectByName('nvgM')) return false; const G = m.geometry, A = G.attributes.position, I = G.index; if (!I) return false;
  const M = n.matrixWorld, ters = M.clone().invert(), a = new T.Vector3(), govde = [], gozluk = [], v = new T.Vector3();
  const gozlukMu = (I, i) => { v.set(0, 0, 0); for (let k = 0; k < 3; k++) v.add(a.fromBufferAttribute(A, I.getX(i + k))); v.multiplyScalar(1 / 3).applyMatrix4(M); return (v.x + 0.088) * -0.62 + (v.y - 0.211) * 0.785 > 0.002 && v.x < -0.0765 && !(Math.abs(v.z - 0.0036) > 0.047 && v.x > -0.1 && v.y < 0.243); };
  for (let i = 0; i < I.count; i += 3) { const s = gozlukMu(I, i); (s ? gozluk : govde).push(I.getX(i), I.getX(i + 1), I.getX(i + 2)); }
  if (gozluk.length < 3000 || gozluk.length > 12000) return false; // model değiştiyse dokunma
  G.computeBoundingBox(); const yeni = d => { const g = new T.BufferGeometry(); for (const k in G.attributes) g.setAttribute(k, G.attributes[k]); g.setIndex(d); g.boundingBox = G.boundingBox.clone(); g.computeBoundingSphere(); return g; };
  const bol = istenen => ({ ad: A.count + ':' + I.count, al: (ix, i) => gozlukMu(ix, i) === istenen }); // uzak ayrıntı düzeyleri (lod.bin) bölünmüş kaska da uygulansın (karlod.js)
  m.geometry = yeni(govde); m.geometry.userData.lodBol = bol(false); const P = new T.Vector3(...PIV).applyMatrix4(ters), O = new T.Vector3(), eks = new T.Vector3(0, 0, 1).transformDirection(ters), kay = new T.Vector3(...KAY).applyMatrix4(ters).sub(O.set(0, 0, 0).applyMatrix4(ters)), olc = 1 / new T.Vector3().setFromMatrixScale(M).x;
  const H = new T.Group(); H.name = 'nvgM'; H.position.copy(P); H.userData = { nvg: 1, p: P.toArray(), e: eks.toArray(), k: kay.toArray() };
  const gz = new T.Mesh(yeni(gozluk), m.material); gz.geometry.userData.lodBol = bol(true); gz.position.copy(P).negate(); gz.name = 'nvgG'; /* gölge düşürmez: kask gölgesinin içinde kalır */ H.add(gz);
  const L = new T.Group(); L.name = 'nvgL'; L.visible = false; const cam = new T.MeshBasicMaterial({ color: 0x46ff78, toneMapped: false, side: T.DoubleSide }), par = new T.SpriteMaterial({ map: isimaDoku(), blending: T.AdditiveBlending, depthWrite: false, transparent: true, toneMapped: false, fog: false });
  const yon = new T.Vector3(0.555, 0.832, 0).transformDirection(ters); for (const [x, y, z, r] of UC) { const u = new T.Vector3(x, y, z).applyMatrix4(ters).sub(P), d = new T.Mesh(new T.CircleGeometry(r * olc, 18), cam); d.position.copy(u); d.quaternion.setFromUnitVectors(new T.Vector3(0, 0, 1), yon); d.userData.nvg = 1; L.add(d); const s = new T.Sprite(par); s.position.copy(u).addScaledVector(yon, 0.003 * olc); s.scale.setScalar(0.055 * olc); s.userData.nvg = 1; L.add(s); }
  H.add(L); m.add(H); return true; }
const q = new T.Quaternion(), e = new T.Vector3();
// hedef: gözlük insin mi. 0,45 sn'de iner; değişmiyorsa hiç hesap yapmaz.
export function gozlukGuncelle(rig, hedef, dt) { const k0 = rig.nvgK ?? 0, hd = hedef ? 1 : 0; if (k0 === hd && rig.nvgH) return; const k = rig.nvgK = hd > k0 ? Math.min(1, k0 + dt / 0.45) : Math.max(0, k0 - dt / 0.45);
  const h = rig.nvgH ??= rig.helmetMesh?.getObjectByName('nvgM') || null; if (!h) return; const s = k * k * (3 - 2 * k), U = h.userData; h.quaternion.copy(q.setFromAxisAngle(e.fromArray(U.e), ACI * s)); const t = Math.max(0, s * 1.6 - 0.6); h.position.set(U.p[0] + U.k[0] * t, U.p[1] + U.k[1] * t, U.p[2] + U.k[2] * t);
  const L = h.getObjectByName('nvgL'); if (L) L.visible = k > 0.55; }
