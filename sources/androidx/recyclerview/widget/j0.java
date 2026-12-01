package androidx.recyclerview.widget;

import defpackage.bz;
import defpackage.qf;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class j0 implements bz {
    public final /* synthetic */ RecyclerView a;

    public j0(RecyclerView recyclerView) {
        this.a = recyclerView;
    }

    @Override // defpackage.bz
    public final boolean a(float f) {
        int i;
        int i2;
        RecyclerView recyclerView = this.a;
        if (recyclerView.mLayout.canScrollVertically()) {
            i2 = (int) f;
            i = 0;
        } else if (recyclerView.mLayout.canScrollHorizontally()) {
            i = (int) f;
            i2 = 0;
        } else {
            i = 0;
            i2 = 0;
        }
        if (i == 0 && i2 == 0) {
            return false;
        }
        recyclerView.stopScroll();
        return recyclerView.flingNoThresholdCheck(i, i2);
    }

    @Override // defpackage.bz
    public final float b() {
        float f;
        RecyclerView recyclerView = this.a;
        if (recyclerView.mLayout.canScrollVertically()) {
            f = recyclerView.mScaledVerticalScrollFactor;
        } else {
            if (!recyclerView.mLayout.canScrollHorizontally()) {
                return qf.HUE_RED;
            }
            f = recyclerView.mScaledHorizontalScrollFactor;
        }
        return -f;
    }

    @Override // defpackage.bz
    public final void c() {
        this.a.stopScroll();
    }
}
