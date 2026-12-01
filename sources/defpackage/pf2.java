package defpackage;

import android.view.WindowInsets;
import androidx.core.graphics.Insets;
import androidx.core.view.WindowInsetsCompat;
import androidx.core.view.k;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class pf2 extends k {
    public Insets s;

    public pf2(WindowInsetsCompat windowInsetsCompat, pf2 pf2Var) {
        super(windowInsetsCompat, pf2Var);
        this.s = null;
        this.s = pf2Var.s;
    }

    @Override // androidx.core.view.n
    public void C(Insets insets) {
        this.s = insets;
    }

    @Override // androidx.core.view.n
    public WindowInsetsCompat b() {
        return WindowInsetsCompat.toWindowInsetsCompat(this.c.consumeStableInsets());
    }

    @Override // androidx.core.view.n
    public WindowInsetsCompat c() {
        return WindowInsetsCompat.toWindowInsetsCompat(this.c.consumeSystemWindowInsets());
    }

    @Override // androidx.core.view.n
    public final Insets o() {
        Insets insets = this.s;
        if (insets != null) {
            return insets;
        }
        WindowInsets windowInsets = this.c;
        Insets insetsOf = Insets.of(windowInsets.getStableInsetLeft(), windowInsets.getStableInsetTop(), windowInsets.getStableInsetRight(), windowInsets.getStableInsetBottom());
        this.s = insetsOf;
        return insetsOf;
    }

    @Override // androidx.core.view.n
    public boolean v() {
        return this.c.isConsumed();
    }

    public pf2(WindowInsetsCompat windowInsetsCompat, WindowInsets windowInsets) {
        super(windowInsetsCompat, windowInsets);
        this.s = null;
    }
}
