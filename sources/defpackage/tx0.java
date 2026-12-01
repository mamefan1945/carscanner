package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class tx0 {
    public static final float DEFAULT_EPSILON = 1.0E-4f;

    public static float a(float f, float f2, float f3, float f4) {
        return (float) Math.hypot(f3 - f, f4 - f2);
    }

    public static float b(float f, float f2, float f3, float f4) {
        float fA = a(f, f2, qf.HUE_RED, qf.HUE_RED);
        float fA2 = a(f, f2, f3, qf.HUE_RED);
        float fA3 = a(f, f2, f3, f4);
        float fA4 = a(f, f2, qf.HUE_RED, f4);
        if (fA > fA2 && fA > fA3 && fA > fA4) {
            return fA;
        }
        if (fA2 <= fA3 || fA2 <= fA4) {
            return fA3 > fA4 ? fA3 : fA4;
        }
        return fA2;
    }

    public static float c(float f, float f2, float f3) {
        return (f3 * f2) + ((1.0f - f3) * f);
    }
}
