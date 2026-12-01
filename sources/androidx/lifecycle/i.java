package androidx.lifecycle;

import androidx.savedstate.SavedStateRegistry;
import defpackage.rr0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class i implements n {
    public final /* synthetic */ Lifecycle a;
    public final /* synthetic */ SavedStateRegistry b;

    public i(Lifecycle lifecycle, SavedStateRegistry savedStateRegistry) {
        this.a = lifecycle;
        this.b = savedStateRegistry;
    }

    @Override // androidx.lifecycle.n
    public final void i(LifecycleOwner lifecycleOwner, Lifecycle.Event event) {
        if (event == Lifecycle.Event.ON_START) {
            this.a.removeObserver(this);
            this.b.runOnNextRecreation(rr0.class);
        }
    }
}
