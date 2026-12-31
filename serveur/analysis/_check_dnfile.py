try:
    import dnfile; print('dnfile ok',dnfile.__version__)
except Exception as e: print('dnfile missing',e)
try:
    import pefile; print('pefile ok')
except Exception as e: print('pefile missing',e)
