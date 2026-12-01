package defpackage;

import androidx.activity.OnBackPressedDispatcher;
import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.LifecycleOwner;
import androidx.lifecycle.n;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class y81 implements n {
    public final /* synthetic */ t81 a;
    public final /* synthetic */ OnBackPressedDispatcher b;
    public final /* synthetic */ Lifecycle c;

    public y81(t81 t81Var, OnBackPressedDispatcher onBackPressedDispatcher, Lifecycle lifecycle) {
        this.a = t81Var;
        this.b = onBackPressedDispatcher;
        this.c = lifecycle;
    }

    @Override // androidx.lifecycle.n
    public final void i(LifecycleOwner lifecycleOwner, Lifecycle.Event event) {
        int i = x81.$EnumSwitchMapping$0[event.ordinal()];
        t81 t81Var = this.a;
        if (i == 1) {
            if (u2.isOnBackPressedLifecycleOrderMaintained) {
                t81Var.b(true);
                return;
            } else {
                this.b.a().d.addHandler(t81Var, 1);
                return;
            }
        }
        if (i != 2) {
            if (i != 3) {
                return;
            }
            t81Var.remove();
            this.c.removeObserver(this);
            return;
        }
        if (u2.isOnBackPressedLifecycleOrderMaintained) {
            t81Var.b(false);
        } else {
            t81Var.remove();
        }
    }
}
