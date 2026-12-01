package defpackage;

import android.view.View;
import com.google.android.material.bottomsheet.BottomSheetBehavior;
import java.lang.ref.WeakReference;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class og extends d72 {
    public long h;
    public final /* synthetic */ BottomSheetBehavior i;

    public og(BottomSheetBehavior bottomSheetBehavior) {
        this.i = bottomSheetBehavior;
    }

    @Override // defpackage.d72
    public final boolean A(int i, View view) {
        BottomSheetBehavior bottomSheetBehavior = this.i;
        int i2 = bottomSheetBehavior.M;
        if (i2 == 1 || bottomSheetBehavior.d0) {
            return false;
        }
        if (i2 == 3 && bottomSheetBehavior.b0 == i) {
            WeakReference weakReference = bottomSheetBehavior.X;
            View view2 = weakReference != null ? (View) weakReference.get() : null;
            if (view2 != null && view2.canScrollVertically(-1)) {
                return false;
            }
        }
        this.h = System.currentTimeMillis();
        WeakReference weakReference2 = bottomSheetBehavior.W;
        return weakReference2 != null && weakReference2.get() == view;
    }

    @Override // defpackage.d72
    public final int g(int i, View view) {
        return y23.i(i, this.i.getExpandedOffset(), o());
    }

    @Override // defpackage.d72
    public final int o() {
        int i = BottomSheetBehavior.STATE_DRAGGING;
        BottomSheetBehavior bottomSheetBehavior = this.i;
        return (bottomSheetBehavior.isHideable() && bottomSheetBehavior.isHideableWhenDragging()) ? bottomSheetBehavior.V : bottomSheetBehavior.H;
    }

    @Override // defpackage.d72
    public final void u(int i) {
        if (i == 1) {
            BottomSheetBehavior bottomSheetBehavior = this.i;
            if (bottomSheetBehavior.L) {
                bottomSheetBehavior.j(1);
            }
        }
    }

    @Override // defpackage.d72
    public final void v(View view, int i, int i2) {
        this.i.e(i2);
    }

    /* JADX WARN: Code duplicated, block: B:25:0x0063  */
    /* JADX WARN: Code duplicated, block: B:39:0x009b  */
    /* JADX WARN: Code duplicated, block: B:6:0x000e  */
    @Override // defpackage.d72
    public final void w(View view, float f, float f2) {
        int i = 6;
        BottomSheetBehavior bottomSheetBehavior = this.i;
        if (f2 < qf.HUE_RED) {
            if (bottomSheetBehavior.b) {
                i = 3;
            } else {
                int top = view.getTop();
                long jCurrentTimeMillis = System.currentTimeMillis() - this.h;
                if (bottomSheetBehavior.shouldSkipHalfExpandedStateWhenDragging()) {
                    if (!bottomSheetBehavior.shouldExpandOnUpwardDrag(jCurrentTimeMillis, (top * 100.0f) / bottomSheetBehavior.V)) {
                        i = 4;
                    }
                } else if (top <= bottomSheetBehavior.F) {
                }
                i = 3;
            }
        } else if (bottomSheetBehavior.J && bottomSheetBehavior.k(view, f2)) {
            if (Math.abs(f) >= Math.abs(f2) || f2 <= bottomSheetBehavior.e) {
                if (view.getTop() > (bottomSheetBehavior.getExpandedOffset() + bottomSheetBehavior.V) / 2) {
                    i = 5;
                } else if (bottomSheetBehavior.b || Math.abs(view.getTop() - bottomSheetBehavior.getExpandedOffset()) < Math.abs(view.getTop() - bottomSheetBehavior.F)) {
                    i = 3;
                }
            } else {
                i = 5;
            }
        } else if (f2 == qf.HUE_RED || Math.abs(f) > Math.abs(f2)) {
            int top2 = view.getTop();
            if (!bottomSheetBehavior.b) {
                int i2 = bottomSheetBehavior.F;
                if (top2 < i2) {
                    if (top2 < Math.abs(top2 - bottomSheetBehavior.H)) {
                        i = 3;
                    } else if (bottomSheetBehavior.shouldSkipHalfExpandedStateWhenDragging()) {
                        i = 4;
                    }
                } else if (Math.abs(top2 - i2) >= Math.abs(top2 - bottomSheetBehavior.H) || bottomSheetBehavior.shouldSkipHalfExpandedStateWhenDragging()) {
                    i = 4;
                }
            } else if (Math.abs(top2 - bottomSheetBehavior.E) < Math.abs(top2 - bottomSheetBehavior.H)) {
                i = 3;
            } else {
                i = 4;
            }
        } else if (bottomSheetBehavior.b) {
            i = 4;
        } else {
            int top3 = view.getTop();
            if (Math.abs(top3 - bottomSheetBehavior.F) >= Math.abs(top3 - bottomSheetBehavior.H) || bottomSheetBehavior.shouldSkipHalfExpandedStateWhenDragging()) {
                i = 4;
            }
        }
        bottomSheetBehavior.l(view, i, bottomSheetBehavior.shouldSkipSmoothAnimation());
    }
}
