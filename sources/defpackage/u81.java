package defpackage;

import androidx.activity.OnBackPressedCallback;
import androidx.lifecycle.LifecycleOwner;
import androidx.navigationevent.NavigationEventInfo;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class u81 extends NavigationEventInfo {
    public final OnBackPressedCallback a;
    public final LifecycleOwner b;

    public u81(LifecycleOwner lifecycleOwner, OnBackPressedCallback onBackPressedCallback) {
        this.a = onBackPressedCallback;
        this.b = lifecycleOwner;
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof u81)) {
            return false;
        }
        u81 u81Var = (u81) obj;
        return im0.c(this.a, u81Var.a) && im0.c(this.b, u81Var.b);
    }

    public final int hashCode() {
        int iHashCode = this.a.hashCode() * 31;
        LifecycleOwner lifecycleOwner = this.b;
        return iHashCode + (lifecycleOwner == null ? 0 : lifecycleOwner.hashCode());
    }

    public final String toString() {
        return "OnBackPressedCallbackInfo(callback=" + this.a + ", owner=" + this.b + ')';
    }
}
