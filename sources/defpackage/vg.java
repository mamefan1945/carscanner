package defpackage;

import android.os.Build;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class vg {
    public static final /* synthetic */ vg a = new vg();
    public static final String b = wg.class.getSimpleName();

    public static wg a() {
        int i = Build.VERSION.SDK_INT;
        if (i >= 30) {
            return bh.INSTANCE;
        }
        if (i >= 29) {
            return ah.INSTANCE;
        }
        if (i >= 28) {
            return zg.INSTANCE;
        }
        return i >= 24 ? yg.INSTANCE : xg.INSTANCE;
    }
}
