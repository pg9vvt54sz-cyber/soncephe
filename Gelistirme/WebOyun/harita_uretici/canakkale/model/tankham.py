# tankglb'nin yalnız kurma bölümü (perçinsiz), enkaz için
import re
from tankag import *; import tankag
_k = open(KOK + '/kod/tankglb.py').read(); _k = _k[:_k.index('SON = []')]; exec(_k)
_d = don3
def don3(q, perc): return _d(q, False)
globals()['don3'] = don3
