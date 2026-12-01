package androidx.activity;

import android.window.OnBackInvokedDispatcher;
import androidx.core.util.Consumer;
import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.LifecycleOwner;
import androidx.navigationevent.NavigationEvent;
import defpackage.j02;
import defpackage.ob;
import defpackage.qw;
import defpackage.r81;
import defpackage.t10;
import defpackage.t81;
import defpackage.u2;
import defpackage.u81;
import defpackage.w81;
import defpackage.y81;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class OnBackPressedDispatcher {
    public final Runnable a;
    public final Consumer b;
    public boolean c;
    public final j02 d;

    public OnBackPressedDispatcher(Runnable runnable, Consumer<Boolean> consumer) {
        this.a = runnable;
        this.b = consumer;
        this.d = new j02(new ob(this, (byte) 10));
    }

    public final w81 a() {
        return (w81) this.d.getValue();
    }

    public final void addCallback(LifecycleOwner lifecycleOwner, OnBackPressedCallback onBackPressedCallback) {
        lifecycleOwner.getClass();
        onBackPressedCallback.getClass();
        final Lifecycle lifecycle = lifecycleOwner.getLifecycle();
        if (lifecycle.getCurrentState() == Lifecycle.State.DESTROYED) {
            return;
        }
        t81 t81VarCreateNavigationEventHandler$activity = onBackPressedCallback.createNavigationEventHandler$activity(new u81(lifecycleOwner, onBackPressedCallback));
        if (u2.isOnBackPressedLifecycleOrderMaintained) {
            t81VarCreateNavigationEventHandler$activity.b(false);
            a().d.addHandler(t81VarCreateNavigationEventHandler$activity, 1);
        }
        final y81 y81Var = new y81(t81VarCreateNavigationEventHandler$activity, this, lifecycle);
        lifecycle.addObserver(y81Var);
        onBackPressedCallback.addCloseable$activity(new AutoCloseable() { // from class: v81
            @Override // java.lang.AutoCloseable
            public final void close() {
                lifecycle.removeObserver(y81Var);
            }
        });
    }

    public final void dispatchOnBackCancelled() {
        a().dispatchOnBackCancelled();
    }

    public final void dispatchOnBackProgressed(BackEventCompat backEventCompat) {
        backEventCompat.getClass();
        w81 w81VarA = a();
        NavigationEvent navigationEvent = backEventCompat.toNavigationEvent();
        w81VarA.getClass();
        navigationEvent.getClass();
        w81VarA.dispatchOnBackProgressed(navigationEvent);
    }

    public final void dispatchOnBackStarted(BackEventCompat backEventCompat) {
        backEventCompat.getClass();
        w81 w81VarA = a();
        NavigationEvent navigationEvent = backEventCompat.toNavigationEvent();
        w81VarA.getClass();
        navigationEvent.getClass();
        w81VarA.dispatchOnBackStarted(navigationEvent);
    }

    public final boolean hasEnabledCallbacks() {
        return this.c;
    }

    public final void onBackPressed() {
        a().dispatchOnBackCompleted();
    }

    public final void setOnBackInvokedDispatcher(OnBackInvokedDispatcher onBackInvokedDispatcher) {
        onBackInvokedDispatcher.getClass();
        a().d.addInput(new r81(onBackInvokedDispatcher, 0), 1);
        a().d.addInput(new r81(onBackInvokedDispatcher, t10.NANOS_IN_MILLIS), 0);
    }

    public OnBackPressedDispatcher() {
        this(null, 1, 0 == true ? 1 : 0);
    }

    public OnBackPressedDispatcher(Runnable runnable) {
        this(runnable, null);
    }

    public /* synthetic */ OnBackPressedDispatcher(Runnable runnable, int i, qw qwVar) {
        this((i & 1) != 0 ? null : runnable);
    }

    public final void addCallback(OnBackPressedCallback onBackPressedCallback) {
        onBackPressedCallback.getClass();
        a().d.addHandler(onBackPressedCallback.createNavigationEventHandler$activity(new u81(null, onBackPressedCallback)), 1);
    }
}
