package defpackage;

import android.view.WindowInsets;
import androidx.core.graphics.Insets;
import androidx.core.view.WindowInsetsCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class rf2 extends qf2 {
    public Insets t;
    public Insets u;
    public Insets v;

    public rf2(WindowInsetsCompat windowInsetsCompat, WindowInsets windowInsets) {
        super(windowInsetsCompat, windowInsets);
        this.t = null;
        this.u = null;
        this.v = null;
    }

    @Override // androidx.core.view.n
    public Insets l() {
        Insets insets = this.u;
        if (insets != null) {
            return insets;
        }
        Insets compatInsets = Insets.toCompatInsets(this.c.getMandatorySystemGestureInsets());
        this.u = compatInsets;
        return compatInsets;
    }

    @Override // androidx.core.view.n
    public Insets p() {
        Insets insets = this.t;
        if (insets != null) {
            return insets;
        }
        Insets compatInsets = Insets.toCompatInsets(this.c.getSystemGestureInsets());
        this.t = compatInsets;
        return compatInsets;
    }

    @Override // androidx.core.view.n
    public Insets r() {
        Insets insets = this.v;
        if (insets != null) {
            return insets;
        }
        Insets compatInsets = Insets.toCompatInsets(this.c.getTappableElementInsets());
        this.v = compatInsets;
        return compatInsets;
    }

    @Override // androidx.core.view.k, androidx.core.view.n
    public WindowInsetsCompat u(int i, int i2, int i3, int i4) {
        return WindowInsetsCompat.toWindowInsetsCompat(this.c.inset(i, i2, i3, i4));
    }

    public rf2(WindowInsetsCompat windowInsetsCompat, rf2 rf2Var) {
        super(windowInsetsCompat, rf2Var);
        this.t = null;
        this.u = null;
        this.v = null;
    }

    @Override // defpackage.pf2, androidx.core.view.n
    public void C(Insets insets) {
    }
}
