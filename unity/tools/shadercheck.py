#!/usr/bin/env python3
"""Checks every shader's HLSL with glslang, so a slip shows up here and not in a build on the PC.
   python3 unity/tools/shadercheck.py <folder with a stand-in UnityCG.cginc>"""
import re, sys, glob, subprocess, os, tempfile
inc, D, bad = sys.argv[1], os.path.join(os.path.dirname(__file__), '../Assets/Resources/Shaders'), 0
for f in sorted(glob.glob(D + '/*.shader')):
    s = open(f).read(); head = ''.join(re.findall(r'HLSLINCLUDE(.*?)ENDHLSL', s, re.S)); s2 = re.sub(r'HLSLINCLUDE.*?ENDHLSL', '', s, flags=re.S)
    for body in re.findall(r'HLSLPROGRAM(.*?)ENDHLSL', s2, re.S):
        kinds = re.findall(r'multi_compile_local (.*)', body); kinds = kinds[0].split() if kinds else ['']
        v, p = re.search(r'#pragma vertex (\w+)', body)[1], re.search(r'#pragma fragment (\w+)', body)[1]
        for k in kinds:
            for stage, entry in (('vert', v), ('frag', p)):
                src = '#extension GL_GOOGLE_include_directive : enable\n' + (f'#define {k} 1\n' if k else '') + re.sub(r'#pragma .*', '', head + body)
                with tempfile.NamedTemporaryFile('w', suffix='.hlsl', delete=False) as t: t.write(src)
                r = subprocess.run(['glslangValidator', '-D', '-V', '--auto-map-bindings', '--auto-map-locations', '-S', stage, '-e', entry, '-I' + D, '-I' + inc, '-o', '/dev/null', t.name], capture_output=True, text=True); os.unlink(t.name)
                if r.returncode: bad += 1; print(os.path.basename(f), k, entry, '\n   ', '\n    '.join([l for l in r.stdout.splitlines() if 'ERROR' in l][:4]))
print('shaders with faults:', bad); sys.exit(bad > 0)
