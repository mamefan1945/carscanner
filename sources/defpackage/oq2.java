package defpackage;

import android.os.SystemClock;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class oq2 extends im0 {
    public final /* synthetic */ byte k;

    @Override // defpackage.im0
    public final long x() {
        switch (this.k) {
            case 0:
                return SystemClock.elapsedRealtimeNanos();
            default:
                return SystemClock.elapsedRealtime() * 1000000;
        }
    }
}
