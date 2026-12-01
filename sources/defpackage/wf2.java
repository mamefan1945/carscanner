package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class wf2 extends vf2 {
    @Override // androidx.core.view.s
    public final boolean e() {
        return (this.mWindow.getDecorView().getSystemUiVisibility() & 16) != 0;
    }

    @Override // androidx.core.view.s
    public final void h(boolean z) {
        if (!z) {
            m(16);
            return;
        }
        this.mWindow.clearFlags(134217728);
        this.mWindow.addFlags(Integer.MIN_VALUE);
        l(16);
    }
}
