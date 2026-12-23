import struct,json,numpy as np
class V:
    def __init__(s,f):
        b=open(f,'rb').read(); l=struct.unpack('<I',b[12:16])[0]; s.j=json.loads(b[20:20+l]); s.b=b[28+l:]
    def acc(s,i):
        a=s.j['accessors'][i]; ct={5126:'<f4',5123:'<u2',5125:'<u4',5121:'u1'}[a['componentType']]; n={'SCALAR':1,'VEC2':2,'VEC3':3,'VEC4':4,'MAT4':16}[a['type']]; o=np.zeros((a['count'],n),ct)
        if 'bufferView' in a:
            v=s.j['bufferViews'][a['bufferView']]; st=v.get('byteStride') or np.dtype(ct).itemsize*n; p=v.get('byteOffset',0)+a.get('byteOffset',0)
            o=np.ndarray((a['count'],n),ct,s.b,p,(st,np.dtype(ct).itemsize)).copy()
        return o
    def img(s,i): v=s.j['bufferViews'][s.j['images'][i]['bufferView']]; return s.b[v.get('byteOffset',0):v.get('byteOffset',0)+v['byteLength']]
