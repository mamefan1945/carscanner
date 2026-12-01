package androidx.lifecycle;

import androidx.savedstate.SavedStateRegistry;
import defpackage.my1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class w implements n, AutoCloseable {
    public final String a;
    public final SavedStateHandle b;
    public boolean c;

    public w(String str, SavedStateHandle savedStateHandle) {
        this.a = str;
        this.b = savedStateHandle;
    }

    @Override // androidx.lifecycle.n
    public final void i(LifecycleOwner lifecycleOwner, Lifecycle.Event event) {
        if (event == Lifecycle.Event.ON_DESTROY) {
            this.c = false;
            lifecycleOwner.getLifecycle().removeObserver(this);
        }
    }

    public final void m(Lifecycle lifecycle, SavedStateRegistry savedStateRegistry) {
        savedStateRegistry.getClass();
        lifecycle.getClass();
        if (this.c) {
            my1.k("Already attached to lifecycleOwner");
            return;
        }
        this.c = true;
        lifecycle.addObserver(this);
        savedStateRegistry.registerSavedStateProvider(this.a, this.b.savedStateProvider());
    }

    @Override // java.lang.AutoCloseable
    public final void close() {
    }
}
