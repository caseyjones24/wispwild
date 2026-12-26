// The game thinks in the browser version's coordinates: x east, y up, z south, a yaw of 0 facing south. Unity's z runs the other way,
// so a thing is turned round only when it is placed. Shapes were mirrored by the exporter.
#if !WISP_GAME // the small first version; the full game does this another way
using UnityEngine;

namespace Wisp {
  public static class Space3 {
    public static Vector3 U(Vector3 p) => new Vector3(p.x, p.y, -p.z);
    public static Quaternion Yaw(float a) => Quaternion.Euler(0, -a * Mathf.Rad2Deg, 0);
    // Turns about x, then y, then z, as the browser game writes them.
    public static Quaternion Eul(float x, float y, float z) { float a = x / 2, b = y / 2, c = z / 2; return U(new Quaternion(Mathf.Sin(a), 0, 0, Mathf.Cos(a)) * new Quaternion(0, Mathf.Sin(b), 0, Mathf.Cos(b)) * new Quaternion(0, 0, Mathf.Sin(c), Mathf.Cos(c))); }
    public static Quaternion EulYXZ(float x, float y, float z) { float a = x / 2, b = y / 2, c = z / 2; return U(new Quaternion(0, Mathf.Sin(b), 0, Mathf.Cos(b)) * new Quaternion(Mathf.Sin(a), 0, 0, Mathf.Cos(a)) * new Quaternion(0, 0, Mathf.Sin(c), Mathf.Cos(c))); }
    public static Quaternion U(Quaternion q) => new Quaternion(-q.x, -q.y, q.z, q.w);
  }
}
#endif
