package defpackage;

import android.os.Bundle;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class nu implements Runnable {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Bundle b;
    public final /* synthetic */ su c;

    public /* synthetic */ nu(su suVar, Bundle bundle, byte b) {
        this.a = b;
        this.c = suVar;
        this.b = bundle;
    }

    @Override // java.lang.Runnable
    public final void run() {
        byte b = this.a;
        Bundle bundle = this.b;
        su suVar = this.c;
        switch (b) {
            case 0:
                suVar.b.onUnminimized(bundle);
                break;
            case 1:
                suVar.b.onMessageChannelReady(bundle);
                break;
            case 2:
                suVar.b.onWarmupCompleted(bundle);
                break;
            default:
                suVar.b.onMinimized(bundle);
                break;
        }
    }
}
