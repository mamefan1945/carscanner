package defpackage;

import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.n;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class rz0 {
    public final Lifecycle a;
    public n b;

    public rz0(Lifecycle lifecycle, n nVar) {
        this.a = lifecycle;
        this.b = nVar;
        lifecycle.addObserver(nVar);
    }
}
