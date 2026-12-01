package androidx.recyclerview.widget;

import android.graphics.Rect;
import androidx.core.view.ViewCompat;
import defpackage.qf;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class r implements Runnable {
    public final /* synthetic */ ItemTouchHelper a;

    public r(ItemTouchHelper itemTouchHelper) {
        this.a = itemTouchHelper;
    }

    /* JADX WARN: Code duplicated, block: B:23:0x0079  */
    /* JADX WARN: Code duplicated, block: B:35:0x00bf  */
    @Override // java.lang.Runnable
    public final void run() {
        int iInterpolateOutOfBoundsScroll;
        int iInterpolateOutOfBoundsScroll2;
        ItemTouchHelper itemTouchHelper = this.a;
        if (itemTouchHelper.c != null) {
            long jCurrentTimeMillis = System.currentTimeMillis();
            long j = itemTouchHelper.B;
            long j2 = j == Long.MIN_VALUE ? 0L : jCurrentTimeMillis - j;
            RecyclerView.LayoutManager layoutManager = itemTouchHelper.r.getLayoutManager();
            Rect rect = itemTouchHelper.A;
            if (rect == null) {
                rect = new Rect();
                itemTouchHelper.A = rect;
            }
            layoutManager.calculateItemDecorationsForChild(itemTouchHelper.c.itemView, rect);
            if (layoutManager.canScrollHorizontally()) {
                int i = (int) (itemTouchHelper.j + itemTouchHelper.h);
                int paddingLeft = (i - itemTouchHelper.A.left) - itemTouchHelper.r.getPaddingLeft();
                float f = itemTouchHelper.h;
                if ((f >= qf.HUE_RED || paddingLeft >= 0) && (f <= qf.HUE_RED || (paddingLeft = ((itemTouchHelper.c.itemView.getWidth() + i) + itemTouchHelper.A.right) - (itemTouchHelper.r.getWidth() - itemTouchHelper.r.getPaddingRight())) <= 0)) {
                    iInterpolateOutOfBoundsScroll = 0;
                } else {
                    iInterpolateOutOfBoundsScroll = paddingLeft;
                }
            } else {
                iInterpolateOutOfBoundsScroll = 0;
            }
            if (layoutManager.canScrollVertically()) {
                int i2 = (int) (itemTouchHelper.k + itemTouchHelper.i);
                iInterpolateOutOfBoundsScroll2 = (i2 - itemTouchHelper.A.top) - itemTouchHelper.r.getPaddingTop();
                float f2 = itemTouchHelper.i;
                if ((f2 >= qf.HUE_RED || iInterpolateOutOfBoundsScroll2 >= 0) && (f2 <= qf.HUE_RED || (iInterpolateOutOfBoundsScroll2 = ((itemTouchHelper.c.itemView.getHeight() + i2) + itemTouchHelper.A.bottom) - (itemTouchHelper.r.getHeight() - itemTouchHelper.r.getPaddingBottom())) <= 0)) {
                    iInterpolateOutOfBoundsScroll2 = 0;
                }
            } else {
                iInterpolateOutOfBoundsScroll2 = 0;
            }
            if (iInterpolateOutOfBoundsScroll != 0) {
                iInterpolateOutOfBoundsScroll = itemTouchHelper.m.interpolateOutOfBoundsScroll(itemTouchHelper.r, itemTouchHelper.c.itemView.getWidth(), iInterpolateOutOfBoundsScroll, itemTouchHelper.r.getWidth(), j2);
            }
            int i3 = iInterpolateOutOfBoundsScroll;
            if (iInterpolateOutOfBoundsScroll2 != 0) {
                iInterpolateOutOfBoundsScroll2 = itemTouchHelper.m.interpolateOutOfBoundsScroll(itemTouchHelper.r, itemTouchHelper.c.itemView.getHeight(), iInterpolateOutOfBoundsScroll2, itemTouchHelper.r.getHeight(), j2);
            }
            if (i3 == 0 && iInterpolateOutOfBoundsScroll2 == 0) {
                itemTouchHelper.B = Long.MIN_VALUE;
                return;
            }
            if (itemTouchHelper.B == Long.MIN_VALUE) {
                itemTouchHelper.B = jCurrentTimeMillis;
            }
            itemTouchHelper.r.scrollBy(i3, iInterpolateOutOfBoundsScroll2);
            RecyclerView.ViewHolder viewHolder = itemTouchHelper.c;
            if (viewHolder != null) {
                itemTouchHelper.h(viewHolder);
            }
            itemTouchHelper.r.removeCallbacks(itemTouchHelper.s);
            ViewCompat.postOnAnimation(itemTouchHelper.r, this);
        }
    }
}
