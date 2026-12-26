// The small painted sky that people's gold and cloth mirror: warm sun, blue above, meadow below. The browser blurs a picture of it once for every
// roughness; here each of five roughnesses is a curve over the height plus a round glow about the sun, fitted to that picture (within about 0.01 of it on average).
static const float3 SKY_AT[35] = {
  float3(0.5654, 0.5653, 0.5784), float3(0.5307, 0.6439, 0.9959), float3(-0.8220, -0.6049, -0.2628), float3(-1.0259, -1.0308, -1.2290), float3(0.4994, 0.3770, 0.1906), float3(0.6257, 0.6082, 0.6858), float3(4.1204, 3.0931, 1.8600),
  float3(0.5415, 0.5478, 0.5712), float3(0.4169, 0.5214, 0.8333), float3(-0.6528, -0.4792, -0.2058), float3(-0.6711, -0.6711, -0.7952), float3(0.3763, 0.2838, 0.1457), float3(0.3990, 0.3768, 0.4051), float3(2.3133, 1.7367, 1.0448),
  float3(0.5181, 0.5306, 0.5636), float3(0.3269, 0.4255, 0.7073), float3(-0.5039, -0.3684, -0.1532), float3(-0.4084, -0.4118, -0.4939), float3(0.2558, 0.1925, 0.0978), float3(0.2208, 0.2054, 0.2147), float3(1.4367, 1.0782, 0.6477),
  float3(0.4816, 0.5038, 0.5518), float3(0.2269, 0.3121, 0.5456), float3(-0.3043, -0.2215, -0.0894), float3(-0.1654, -0.1667, -0.1991), float3(0.1101, 0.0832, 0.0440), float3(0.0729, 0.0634, 0.0572), float3(0.8260, 0.6227, 0.3812),
  float3(0.4669, 0.4933, 0.5480), float3(0.2000, 0.2785, 0.4926), float3(-0.2353, -0.1703, -0.0659), float3(-0.1128, -0.1111, -0.1286), float3(0.0701, 0.0526, 0.0276), float3(0.0461, 0.0370, 0.0276), float3(0.6634, 0.4982, 0.3002) };
static const float SKY_TIGHT[5] = { 21.568, 12.827, 8.012, 4.405, 3.586 }; // how small the glow is
float3 skyLevel(float3 d, float s, int i) { int k = i * 7; float y = d.y; return ((((SKY_AT[k + 5] * y + SKY_AT[k + 4]) * y + SKY_AT[k + 3]) * y + SKY_AT[k + 2]) * y + SKY_AT[k + 1]) * y + SKY_AT[k] + SKY_AT[k + 6] * exp(SKY_TIGHT[i] * (s - 1.0)); }
float3 skyEnv(float3 d, float rough) { float s = dot(d, float3(0.569803, 0.683763, 0.455842)), t = clamp(rough < 0.6 ? (rough - 0.4) * 10.0 : 2.0 + (rough - 0.6) * 5.0, 0.0, 4.0); int i = min((int)t, 3); return max(lerp(skyLevel(d, s, i), skyLevel(d, s, i + 1), t - i), 0.0); }
