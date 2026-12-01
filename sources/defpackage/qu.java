package defpackage;

import android.os.Bundle;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class qu implements Runnable {
    public final /* synthetic */ int a;
    public final /* synthetic */ int b;
    public final /* synthetic */ Bundle c;
    public final /* synthetic */ su d;

    public qu(su suVar, int i, int i2, Bundle bundle) {
        this.d = suVar;
        this.a = i;
        this.b = i2;
        this.c = bundle;
    }

    @Override // java.lang.Runnable
    public final void run() {
        this.d.b.onActivityResized(this.a, this.b, this.c);
    }
}
