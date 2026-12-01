package defpackage;

import android.os.Build;
import android.window.OnBackInvokedCallback;
import android.window.OnBackInvokedDispatcher;
import androidx.navigationevent.NavigationEventInput;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class r81 extends NavigationEventInput {
    public final OnBackInvokedDispatcher d;
    public final int e;
    public final OnBackInvokedCallback f;
    public boolean g;

    public r81(OnBackInvokedDispatcher onBackInvokedDispatcher, int i) {
        this.d = onBackInvokedDispatcher;
        this.e = i;
        this.f = Build.VERSION.SDK_INT == 33 ? new p8(this, (byte) 2) : new s81(this);
    }

    public final void a(boolean z) {
        if (z && !this.g) {
            this.d.registerOnBackInvokedCallback(this.e, this.f);
            this.g = true;
        } else {
            if (z || !this.g) {
                return;
            }
            this.d.unregisterOnBackInvokedCallback(this.f);
            this.g = false;
        }
    }

    @Override // androidx.navigationevent.NavigationEventInput
    public final void onHasEnabledHandlersChanged(boolean z) {
        a(z);
    }

    @Override // androidx.navigationevent.NavigationEventInput
    public final void onRemoved() {
        a(false);
    }
}
