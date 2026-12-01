package defpackage;

import android.os.Build;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bg2 {
    public static final /* synthetic */ bg2 a = new bg2();

    public static cg2 a() {
        int i = Build.VERSION.SDK_INT;
        if (i >= 34) {
            return eg2.INSTANCE;
        }
        return i >= 30 ? dg2.INSTANCE : fg2.INSTANCE;
    }
}
