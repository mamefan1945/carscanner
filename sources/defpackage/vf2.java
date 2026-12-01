package defpackage;

import androidx.core.view.q;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class vf2 extends q {
    @Override // androidx.core.view.s
    public final boolean f() {
        return (this.mWindow.getDecorView().getSystemUiVisibility() & 8192) != 0;
    }

    @Override // androidx.core.view.s
    public final void i(boolean z) {
        if (!z) {
            m(8192);
            return;
        }
        this.mWindow.clearFlags(67108864);
        this.mWindow.addFlags(Integer.MIN_VALUE);
        l(8192);
    }
}
