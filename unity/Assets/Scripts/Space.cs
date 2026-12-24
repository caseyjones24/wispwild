// The game thinks in the browser version's coordinates: x east, y up, z south, a yaw of 0 facing south. Unity's z runs the other way,
// so a thing is turned round only when it is placed. Shapes were mirrored by the exporter.
using UnityEngine;

namespace Wisp {
  public static class Space3 {
    public static Vector3 U(Vector3 p) => new Vector3(p.x, p.y, -p.z);
    public static Quaternion Yaw(float a) => Quaternion.Euler(0, -a * Mathf.Rad2Deg, 0);
    public static Quaternion U(Quaternion q) => new Quaternion(-q.x, -q.y, q.z, q.w);
  }
}
