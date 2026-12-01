package androidx.lifecycle;

import androidx.savedstate.SavedStateRegistry;
import defpackage.rr0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class j {
    public static final j INSTANCE = new j();
    public static final String TAG_SAVED_STATE_HANDLE_CONTROLLER = "androidx.lifecycle.savedstate.vm.tag";

    public static final void a(ViewModel viewModel, SavedStateRegistry savedStateRegistry, Lifecycle lifecycle) {
        savedStateRegistry.getClass();
        lifecycle.getClass();
        w wVar = (w) viewModel.getCloseable(TAG_SAVED_STATE_HANDLE_CONTROLLER);
        if (wVar == null || wVar.c) {
            return;
        }
        wVar.m(lifecycle, savedStateRegistry);
        INSTANCE.getClass();
        b(lifecycle, savedStateRegistry);
    }

    public static void b(Lifecycle lifecycle, SavedStateRegistry savedStateRegistry) {
        Lifecycle.State currentState = lifecycle.getCurrentState();
        if (currentState == Lifecycle.State.INITIALIZED || currentState.isAtLeast(Lifecycle.State.STARTED)) {
            savedStateRegistry.runOnNextRecreation(rr0.class);
        } else {
            lifecycle.addObserver(new i(lifecycle, savedStateRegistry));
        }
    }
}
