package defpackage;

import androidx.core.widget.NestedScrollView;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c61 implements bz {
    public final /* synthetic */ NestedScrollView a;

    public c61(NestedScrollView nestedScrollView) {
        this.a = nestedScrollView;
    }

    @Override // defpackage.bz
    public final boolean a(float f) {
        if (f == qf.HUE_RED) {
            return false;
        }
        c();
        this.a.fling((int) f);
        return true;
    }

    @Override // defpackage.bz
    public final float b() {
        return -this.a.getVerticalScrollFactorCompat();
    }

    @Override // defpackage.bz
    public final void c() {
        this.a.mScroller.abortAnimation();
    }
}
