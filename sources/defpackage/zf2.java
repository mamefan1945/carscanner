package defpackage;

import androidx.core.view.r;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zf2 extends r {
    @Override // androidx.core.view.r, androidx.core.view.s
    public final int c() {
        return this.b.getSystemBarsBehavior();
    }

    @Override // androidx.core.view.r, androidx.core.view.s
    public final boolean e() {
        return (this.b.getSystemBarsAppearance() & 16) != 0;
    }

    @Override // androidx.core.view.r, androidx.core.view.s
    public final boolean f() {
        return (this.b.getSystemBarsAppearance() & 8) != 0;
    }

    @Override // androidx.core.view.r, androidx.core.view.s
    public final void h(boolean z) {
        this.b.setSystemBarsAppearance(z ? 16 : 0, 16);
    }

    @Override // androidx.core.view.r, androidx.core.view.s
    public final void i(boolean z) {
        this.b.setSystemBarsAppearance(z ? 8 : 0, 8);
    }

    @Override // androidx.core.view.r, androidx.core.view.s
    public final void j(int i) {
        this.b.setSystemBarsBehavior(i);
    }
}
