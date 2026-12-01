package androidx.core.view;

import android.view.View;
import android.view.Window;
import defpackage.bg0;
import defpackage.k11;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class q extends s {
    public final k11 a;
    protected final Window mWindow;

    public q(Window window, k11 k11Var) {
        this.mWindow = window;
        this.a = k11Var;
    }

    @Override // androidx.core.view.s
    public final int c() {
        Object tag = this.mWindow.getDecorView().getTag(356039078);
        if (tag != null) {
            return ((Integer) tag).intValue();
        }
        return 1;
    }

    @Override // androidx.core.view.s
    public final void d(int i) {
        for (int i2 = 1; i2 <= 512; i2 <<= 1) {
            if ((i & i2) != 0) {
                if (i2 == 1) {
                    l(4);
                } else if (i2 == 2) {
                    l(2);
                } else if (i2 == 8) {
                    ((bg0) this.a.b).c();
                }
            }
        }
    }

    @Override // androidx.core.view.s
    public final void j(int i) {
        this.mWindow.getDecorView().setTag(356039078, Integer.valueOf(i));
        if (i == 0) {
            m(6144);
            return;
        }
        if (i == 1) {
            m(4096);
            l(2048);
        } else {
            if (i != 2) {
                return;
            }
            m(2048);
            l(4096);
        }
    }

    @Override // androidx.core.view.s
    public final void k(int i) {
        for (int i2 = 1; i2 <= 512; i2 <<= 1) {
            if ((i & i2) != 0) {
                if (i2 == 1) {
                    m(4);
                    this.mWindow.clearFlags(1024);
                } else if (i2 == 2) {
                    m(2);
                } else if (i2 == 8) {
                    ((bg0) this.a.b).d();
                }
            }
        }
    }

    public final void l(int i) {
        View decorView = this.mWindow.getDecorView();
        decorView.setSystemUiVisibility(i | decorView.getSystemUiVisibility());
    }

    public final void m(int i) {
        View decorView = this.mWindow.getDecorView();
        decorView.setSystemUiVisibility((~i) & decorView.getSystemUiVisibility());
    }
}
