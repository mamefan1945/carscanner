package defpackage;

import android.window.BackEvent;
import android.window.OnBackAnimationCallback;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class s81 implements OnBackAnimationCallback {
    public final /* synthetic */ r81 a;

    public s81(r81 r81Var) {
        this.a = r81Var;
    }

    public final void onBackCancelled() {
        this.a.dispatchOnBackCancelled();
    }

    public final void onBackInvoked() {
        this.a.dispatchOnBackCompleted();
    }

    public final void onBackProgressed(BackEvent backEvent) {
        backEvent.getClass();
        this.a.dispatchOnBackProgressed(gw.t(backEvent));
    }

    public final void onBackStarted(BackEvent backEvent) {
        backEvent.getClass();
        this.a.dispatchOnBackStarted(gw.t(backEvent));
    }
}
