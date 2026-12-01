package defpackage;

import android.os.Build;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class mh {
    public static final int AD_SERVICES_EXTENSION_INT;
    public static final mh INSTANCE = new mh();
    public static final int R_EXTENSION_INT;
    public static final int S_EXTENSION_INT;
    public static final int T_EXTENSION_INT;

    static {
        int iA;
        int iA2;
        int iA3;
        int i = Build.VERSION.SDK_INT;
        int iA4 = 0;
        if (i >= 30) {
            lh.INSTANCE.getClass();
            iA = lh.a(30);
        } else {
            iA = 0;
        }
        R_EXTENSION_INT = iA;
        if (i >= 30) {
            lh.INSTANCE.getClass();
            iA2 = lh.a(31);
        } else {
            iA2 = 0;
        }
        S_EXTENSION_INT = iA2;
        if (i >= 30) {
            lh.INSTANCE.getClass();
            iA3 = lh.a(33);
        } else {
            iA3 = 0;
        }
        T_EXTENSION_INT = iA3;
        if (i >= 30) {
            lh.INSTANCE.getClass();
            iA4 = lh.a(t10.NANOS_IN_MILLIS);
        }
        AD_SERVICES_EXTENSION_INT = iA4;
    }

    public static final boolean a() {
        int i = Build.VERSION.SDK_INT;
        if (i >= 36) {
            return (i < 36 ? i * 100000 : Build.VERSION.SDK_INT_FULL) >= 3600001;
        }
        return false;
    }
}
