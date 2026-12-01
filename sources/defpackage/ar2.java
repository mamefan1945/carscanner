package defpackage;

import android.os.SystemClock;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ar2 {
    public static final im0 a;

    static {
        oq2 oq2Var;
        try {
            SystemClock.elapsedRealtimeNanos();
            oq2Var = new oq2((byte) 0);
        } catch (Throwable unused) {
            SystemClock.elapsedRealtime();
            oq2Var = new oq2((byte) 1);
        }
        a = oq2Var;
    }
}
