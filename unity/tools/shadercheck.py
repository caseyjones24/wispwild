#!/usr/bin/env python3
"""Checks every shader's HLSL, each keyword combination by itself, so a slip shows up here and not in a build on the PC.
   python3 unity/tools/shadercheck.py [-v] [name ...]     only the named shaders; -v lists every combination with its size
Needs glslang (glslangValidator); with spirv-tools (spirv-dis) it also looks for what the console's Direct3D level (10.1) cannot do.
D3D=<a vkd3d-compiler of version 2 or later> makes it write real shader model 4.1 code too, the surest check there is.
A folder given as an argument is searched for includes after the stand-in below (older calls passed one)."""
import re, sys, glob, subprocess, os, tempfile, shutil, itertools
from concurrent.futures import ThreadPoolExecutor
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../Assets/Resources/Shaders')
STANDIN = '''// what Unity itself brings along, as far as our shaders use it
cbuffer UnityPerDraw { float4x4 unity_ObjectToWorld; float4x4 unity_WorldToObject; };
cbuffer UnityPerFrame { float4x4 unity_MatrixVP; float4x4 unity_MatrixV; float4x4 unity_MatrixP; float4 _ProjectionParams; float4 _ScreenParams; };
#define UNITY_MATRIX_VP unity_MatrixVP
#define UNITY_MATRIX_V unity_MatrixV
#define UNITY_MATRIX_P unity_MatrixP
#define UNITY_DECLARE_SHADOWMAP(t) Texture2D t; SamplerComparisonState sampler##t
#define UNITY_SAMPLE_SHADOW(t,c) t.SampleCmpLevelZero(sampler##t, (c).xy, (c).z)
#define UNITY_INSTANCING_BUFFER_START(n) cbuffer n {
#define UNITY_DEFINE_INSTANCED_PROP(t,v) t v;
#define UNITY_INSTANCING_BUFFER_END(n) };
#define UNITY_ACCESS_INSTANCED_PROP(n,v) v
#define UNITY_VERTEX_INPUT_INSTANCE_ID uint instanceID : SV_InstanceID;
#define UNITY_SETUP_INSTANCE_ID(a)
float3 UnityObjectToWorldNormal(float3 n) { return normalize(mul(n, (float3x3)unity_WorldToObject)); }
float4 UnityObjectToClipPos(float3 p) { return mul(unity_MatrixVP, mul(unity_ObjectToWorld, float4(p, 1.0))); }
'''
# Words that need a newer Direct3D than the console gives us, whatever a checker says.
NOT10 = r'\b(StructuredBuffer|RWStructuredBuffer|ByteAddressBuffer|RWByteAddressBuffer|RWTexture\w+|RWBuffer|AppendStructuredBuffer|ConsumeStructuredBuffer|Gather\w*|numthreads|Interlocked\w+|ddx_fine|ddy_fine|ddx_coarse|ddy_coarse|EvaluateAttribute\w+|SV_Coverage|SV_InsideTessFactor|SV_TessFactor|SV_DepthGreaterEqual|SV_DepthLessEqual|double[234]?|f16tof32|f32tof16|countbits|reversebits|firstbit\w+)\b'
CAPS = {'Shader', 'Matrix', 'Sampled1D', 'SampledBuffer', 'ImageQuery', 'DerivativeControl'}

def combos(body):
    """Every combination Unity would build: one word from each multi_compile line ("_" is none)."""
    lines = [l.split() for l in re.findall(r'#pragma multi_compile_local(?:_\w+)? (.*)', body)]
    return [[k for k in c if k != '_'] for c in itertools.product(*lines)] or [[]]
def programs(path):
    s = open(path).read(); head = ''.join(re.findall(r'HLSLINCLUDE(.*?)ENDHLSL', s, re.S)); rest = re.sub(r'HLSLINCLUDE.*?ENDHLSL', '', s, flags=re.S)
    for n, body in enumerate(re.findall(r'HLSLPROGRAM(.*?)ENDHLSL', rest, re.S)):
        yield n, head + body, re.search(r'#pragma vertex (\w+)', body)[1], re.search(r'#pragma fragment (\w+)', body)[1]
def source(text, keys): return ''.join(f'#define {k} 1\n' for k in keys) + re.sub(r'#pragma .*', '', text)
def run(*a): return subprocess.run(a, capture_output=True, text=True)
def flat(text, inc, seen=()):
    """Puts the includes in place."""
    def put(m):
        for d in inc:
            f = os.path.join(d, m[1])
            if os.path.exists(f): return flat(open(f).read(), inc, seen) + '\n'
        return m[0]
    return re.sub(r'^[ \t]*#include "([^"]+)".*$', put, text, flags=re.M)

def check(job):
    name, n, text, stage, entry, keys, inc, tmp = job; faults = []; what = f'{name}{"/" + str(n) if n else ""} {" ".join(keys) or "-"} {entry}'; base = os.path.join(tmp, re.sub(r'\W+', '_', what)); src = source(flat(text, inc), keys)
    with open(base + '.hlsl', 'w') as t: t.write('#extension GL_GOOGLE_include_directive : enable\n' + src)
    r = run('glslangValidator', '-D', '-V', '--auto-map-bindings', '--auto-map-locations', '-S', stage, '-e', entry, '-o', base + '.spv', base + '.hlsl')
    if r.returncode: return what, [l for l in r.stdout.splitlines() if 'ERROR' in l][:4] or [r.stdout[:300]], 0
    faults += [f'needs a newer Direct3D: {w}' for w in sorted(set(re.findall(NOT10, re.sub(r'//.*', '', src))))]
    if shutil.which('spirv-dis'):
        d = run('spirv-dis', '--no-color', base + '.spv').stdout; faults += [f'needs {c}' for c in re.findall(r'OpCapability (\w+)', d) if c not in CAPS]
        ways = {k: len(re.findall(r'OpVariable %_ptr_' + k + r'_\w+ ' + k, d)) for k in ('Input', 'Output')}
        if ways['Input'] > 16 or ways['Output'] > 16: faults.append(f'too much passed along: {ways}')
        if len(re.findall(r'OpTypeImage|OpVariable %_ptr_UniformConstant_\w*sampler', d)) > 16: faults.append('too many samplers')
        if stage == 'vert' and re.search(r'OpImageSampleImplicitLod|OpDPd[xy]|OpFwidth', d): faults.append('a slope asked for among points')
    size = 0
    if os.environ.get('D3D'):
        with open(base + '.fx', 'w') as t: t.write(src)
        r = run(*os.environ['D3D'].split(), '-x', 'hlsl', '-p', ('vs' if stage == 'vert' else 'ps') + '_4_1', '-e', entry, '-b', 'd3d-asm', base + '.fx')
        if r.returncode: faults += ['shader model 4.1: ' + l.replace(base, '') for l in (r.stderr or r.stdout).splitlines() if 'E' in l][:4]
        else: size = len([l for l in r.stdout.splitlines() if not l.startswith('dcl_')])
    return what, faults, size

if __name__ == '__main__':
    args = [a for a in sys.argv[1:] if a != '-v']; extra = [a for a in args if os.path.isdir(a)]; names = [a for a in args if a not in extra]; tmp = tempfile.mkdtemp(); open(os.path.join(tmp, 'UnityCG.cginc'), 'w').write(STANDIN)
    jobs = [(os.path.basename(f), n, text, st, e, keys, [D, tmp] + extra, tmp) for f in sorted(glob.glob(D + '/*.shader')) if not names or os.path.basename(f)[:-7] in names
            for n, text, v, p in programs(f) for keys in combos(text) for st, e in (('vert', v), ('frag', p))]
    with ThreadPoolExecutor(4) as pool: done = list(pool.map(check, jobs))
    shutil.rmtree(tmp); bad = [d for d in done if d[1]]
    for f in sorted(glob.glob(D + '/*.shader')): # Unity reads a 0 anywhere after "ColorMask [_Name]" on as a colour, and throws the whole shader away
        for l, line in enumerate(open(f), 1):
            if re.search(r'ColorMask\s*\[\w+\].*(?<![\w.])(0|[RGBA]+)\b', re.sub(r'//.*', '', line)): bad.append(f); print(f'{os.path.basename(f)} line {l}: a 0 or a colour letter after ColorMask [..]: put ColorMask last')
    for what, faults, size in done:
        if faults: print(what, '\n    ' + '\n    '.join(faults))
        elif '-v' in sys.argv: print(what, size or '')
    print(f'{len(done)} programs, with faults: {len(bad)}'); sys.exit(bool(bad))
