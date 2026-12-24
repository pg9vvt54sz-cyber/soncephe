import json, os, subprocess
S = '/tmp/claude-0/s/063057783081/scratchpad/v53/O/'; F = json.load(open(S + 'ara/fuzeatar_olcu.json')); J = json.load(open(S + 'ara/jet_olcu.json')); K = json.load(open(S + 'kit.json')); ol = lambda k: [round(b - a, 3) for a, b in zip(*k)]; M = K['model']
M['Fuzeatar'] = dict(tur='silah', dosya='Fuzeatar.glb', olcu=ol(F['kutu']), sinir=F['kutu'], lod=[f'Fuzeatar_LOD{d}' for d in range(3)], ucgen=F['ucgen']['Fuzeatar'], malzeme=['fuzeatar'], kutular=[], bos=F['bos'], **{'not': 'M416 ekseni: namlu +z, y yukarı, sol +x; kök M416 ile aynı yerde, sağ el kabzası (0,-.038,-.147) M416 kabzasıyla aynı nokta; boru ekseni x=.015 y=.112'})
M['FuzeOmuz'] = dict(tur='fuze', dosya='Fuzeatar.glb', olcu=ol(F['fkutu']), sinir=F['fkutu'], lod=['FuzeOmuz_LOD0', 'FuzeOmuz_LOD1'], ucgen=F['ucgen']['FuzeOmuz'], malzeme=['fuzeatar'], kutular=[], alev=[0, 0, -.60], **{'not': '+z yönünde uçar, kök gövde ortası'})
u = J['ucgen']; M['SavasJeti'] = dict(tur='ucak', dosya='SavasJeti.glb', olcu=ol(J['kutu']), sinir=J['kutu'], dugum=['govde', 'pervane', 'fuzeler'], lod=['govde_LOD0', 'govde_LOD1', 'govde_LOD2'], ucgen=[u['govde'][d] + u['fuzeler'][d] for d in range(3)], malzeme=['jet'], bos=J['bos'], kutular=[[-.95, .95, -.75, .75, -6.7, 7.3], [-1.55, 1.55, -.65, .45, -6.95, 2.75], [-4.9, 4.9, -.2, .15, -3.3, 1.0]], **{'not': 'kök ağırlık merkezinde, burun +z, sol kanat +x; pervane BOŞ düğüm (eski kod döndürse de zararsız); fuzeler düğümü 4 bomba + 2 füze, atılınca gizle; Bomba örnekleri BombaYeri_1-4 noktalarından bırakılır; egzoz alevi EgzozSol/Sag'})
M['Bomba'] = dict(tur='bomba', dosya='SavasJeti.glb', olcu=ol(J['bkutu']), sinir=J['bkutu'], lod=['Bomba_LOD0', 'Bomba_LOD1'], ucgen=u['Bomba'], malzeme=['jet'], kutular=[], **{'not': 'burun +z, kök ortada; düşerken burnu hız yönüne çevir'})
K['dosya'].update(fuzeatar='Fuzeatar.glb', jet='SavasJeti.glb'); json.dump(K, open(S + 'kit.json', 'w'), ensure_ascii=False, indent=1)
b = {a: os.path.getsize(f'{S}cikti/{a}.glb') / 1e6 for a in ('Fuzeatar', 'SavasJeti')}; t = open(S + 'DURUM.md').read().split('\n## Ek (istek 58)')[0].rstrip()
r = lambda a: f"| {a} | {' · '.join(map(str, M[a]['olcu']))} | {' / '.join(map(str, M[a]['ucgen']))} | {', '.join(M[a]['malzeme'])} |"
open(S + 'DURUM.md', 'w').write(t + f"""

## Ek (istek 58): Fuzeatar.glb {b['Fuzeatar']:.2f} MB · SavasJeti.glb {b['SavasJeti']:.2f} MB (geometri ve doku kodla üretildi, dış kaynak yok)
- Fuzeatar.glb düğümleri: Fuzeatar (altında Fuzeatar_LOD0/1/2 + boş: {', '.join(F['bos'])}), FuzeOmuz (FuzeOmuz_LOD0/1). M416 ile aynı eksen ve kök; sağ el noktası aynı.
- Boş düğüm konumları: {json.dumps(F['bos'])}
- SavasJeti.glb düğümleri: SavasJeti > govde, fuzeler (her biri _LOD0/1/2), pervane (BOŞ), {', '.join(J['bos'])}; ayrı kökler Bomba (Bomba_LOD0/1), Fuze (Fuze_LOD0/1/2; bu dosyadaki kendi boyasıyla).
- Bomba/füze yerleri: {json.dumps({k: v for k, v in J['bos'].items()})}

| Model | ölçü x·y·z (m) | üçgen LOD0/1/2 | malzeme |
|---|---|---|---|
{r('Fuzeatar')}
{r('FuzeOmuz')}
{r('SavasJeti')}
{r('Bomba')}
"""); print(t[-60:]); print(open(S + 'DURUM.md').read()[-1900:])
