// SON CEPHE – ekran kartı yükü: görüntüyü değiştirmeden piksel başına ışık işini azaltır.
// 1) Gündüz sönük duran sokak lambaları, fener ve namlu ışığı; gece menzil dışındaki lambalar: ışık hesabı atlanır (eskiden sonucu sıfır olsa da her pikselde yapılıyordu).
// 2) Güneşe arkası dönük yüzeyde gölge haritası okunmaz (sonuç zaten sıfırdı).
// 3) Telefonda gölge kenarı 16 yerine 4 okumayla yumuşatılır.
import * as T from './lib/three.module.js';
const C = T.ShaderChunk, kapali = /[?&]isik0/.test(location.search);
export const GOLGE_TEL = { acik: false };
if (!kapali) {
  let s = C.lights_fragment_begin; const once = s; let n = 0;
  s = s.replace(/getPointLightInfo\( pointLight, geometryPosition, directLight \);/, () => { n++; return 'directLight.visible = false;\n\t\tif ( pointLight.color.r + pointLight.color.g > 0.0 ) getPointLightInfo( pointLight, geometryPosition, directLight );'; });
  s = s.replace(/getSpotLightInfo\( spotLight, geometryPosition, directLight \);/, () => { n++; return 'directLight.visible = false;\n\t\tif ( spotLight.color.r + spotLight.color.g > 0.0 ) getSpotLightInfo( spotLight, geometryPosition, directLight );'; });
  const nokta = s.indexOf('NUM_POINT_LIGHTS > 0'), yon = s.indexOf('NUM_DIR_LIGHTS > 0'); // yalnız nokta ve spot döngüleri
  s = s.slice(0, nokta) + s.slice(nokta, yon).replace(/RE_Direct\( directLight,/g, () => { n++; return 'if ( directLight.visible ) RE_Direct( directLight,'; }) + s.slice(yon).replace('( directLight.visible && receiveShadow )', () => { n++; return '( directLight.visible && receiveShadow && dot( geometryNormal, directLight.direction ) > 0.0 )'; });
  if (n === 5) C.lights_fragment_begin = s; else console.warn('[ışık] gölgelendirici beklenenden farklı', n, once.length);
}
export function golgeTuru(renderer, telefon) { // açılışta bir kez: tür değişirse bütün gölgelendiriciler yeniden derlenir
  if (kapali || !telefon) return; const a = C.shadowmap_pars_fragment, i = a.indexOf('vec2 texelSize', a.indexOf('SHADOWMAP_TYPE_PCF )')), j = a.indexOf('#elif defined( SHADOWMAP_TYPE_PCF_SOFT )'); if (i < 0 || j < i) return;
  C.shadowmap_pars_fragment = a.slice(0, i) + `vec2 texelSize = vec2( 1.0 ) / shadowMapSize; vec2 gk = shadowCoord.xy * shadowMapSize - 0.5, gf = fract( gk ), gu = ( floor( gk ) + 0.5 ) * texelSize;
			shadow = mix( mix( texture2DCompare( shadowMap, gu, shadowCoord.z ), texture2DCompare( shadowMap, gu + vec2( texelSize.x, 0.0 ), shadowCoord.z ), gf.x ), mix( texture2DCompare( shadowMap, gu + vec2( 0.0, texelSize.y ), shadowCoord.z ), texture2DCompare( shadowMap, gu + texelSize, shadowCoord.z ), gf.x ), gf.y );
		` + a.slice(j); renderer.shadowMap.type = T.PCFShadowMap; GOLGE_TEL.acik = true; }
