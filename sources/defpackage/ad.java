package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ad {
    public short a;
    public short b;
    public float c;
    public float d;
    public long e;
    public long f;
    public long g;
    public float h;
    public int i;

    public final float a(long j) {
        long j2 = this.e;
        if (j < j2) {
            return qf.HUE_RED;
        }
        long j3 = this.g;
        if (j3 < 0 || j < j3) {
            return bd.b((j - j2) / this.a, qf.HUE_RED, 1.0f) * 0.5f;
        }
        float f = this.h;
        return (bd.b((j - j3) / this.i, qf.HUE_RED, 1.0f) * f) + (1.0f - f);
    }
}
