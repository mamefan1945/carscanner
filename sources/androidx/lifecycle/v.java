package androidx.lifecycle;

import defpackage.nq1;
import defpackage.oc1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class v implements n {
    public final nq1 a;

    public v(nq1 nq1Var) {
        this.a = nq1Var;
    }

    @Override // androidx.lifecycle.n
    public final void i(LifecycleOwner lifecycleOwner, Lifecycle.Event event) {
        if (event != Lifecycle.Event.ON_CREATE) {
            oc1.a(event, "Next event must be ON_CREATE, it was ");
        } else {
            lifecycleOwner.getLifecycle().removeObserver(this);
            this.a.a();
        }
    }
}
