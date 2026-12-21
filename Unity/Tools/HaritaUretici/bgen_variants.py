# SON CEPHE - building variant list (name, fn, positional args after name, kwargs)
import bgen_plans as P
VARIANTS = [
    ('Apt_A1', P.apartment, (16.0, 12.0, 4, 101), dict(ground='lobby', facade='Siva_Bej', damage=0)),
    ('Apt_A2', P.apartment, (18.0, 12.5, 5, 102), dict(ground='shops', facade='Siva_Gri', damage=2)),
]
import bgen_plans2 as P2
VARIANTS += [
    ('Okul_1', P2.corridor_block, (30.0, 3, 201), dict(kind='okul', damage=1)),
    ('Hastane_1', P2.corridor_block, (36.0, 3, 202), dict(kind='hastane', damage=2)),
]
VARIANTS += [
    ('Ev_1', P2.house, (10.0, 8.0, 1, 301), dict(facade='Siva_Beyaz', damage=0)),
    ('Ev_2', P2.house, (11.0, 9.0, 2, 302), dict(facade='Siva_Pembe', damage=2)),
    ('Ev_3', P2.house, (10.5, 9.0, 2, 303), dict(facade='Siva_Bej', roof='duz', damage=1)),
    ('Dukkan_1', P2.shop_row, (4, 5.0, 9.0, 401), dict(damage=2)),
]
VARIANTS += [
    ('Depo_1', P2.warehouse, (24.0, 30.0, 501), dict(kind='depo', roof='testere', damage=1)),
    ('Fabrika_1', P2.warehouse, (30.0, 22.0, 502), dict(kind='fabrika', roof='ucgen', wall='Metal_Oluklu_Kirmizi', plinth='Tugla', damage=2)),
]
VARIANTS += [
    ('Otopark_1', P2.garage, (34.0, 32.0, 3, 601), dict(damage=1)),
    ('Benzinlik_1', P2.gas_station, (701,), dict(damage=1)),
    ('Kule_1', P2.watchtower, (801,), dict()),
]
