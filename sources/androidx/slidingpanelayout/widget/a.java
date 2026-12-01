package androidx.slidingpanelayout.widget;

import android.view.View;
import android.view.ViewGroup;
import defpackage.d72;
import defpackage.qf;
import java.util.Iterator;
import java.util.concurrent.CopyOnWriteArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a extends d72 {
    public final /* synthetic */ SlidingPaneLayout h;

    public a(SlidingPaneLayout slidingPaneLayout) {
        this.h = slidingPaneLayout;
    }

    @Override // defpackage.d72
    public final boolean A(int i, View view) {
        if (D()) {
            return ((SlidingPaneLayout.LayoutParams) view.getLayoutParams()).a;
        }
        return false;
    }

    public final boolean D() {
        SlidingPaneLayout slidingPaneLayout = this.h;
        if (slidingPaneLayout.j || slidingPaneLayout.getLockMode() == 3) {
            return false;
        }
        if (slidingPaneLayout.isOpen() && slidingPaneLayout.getLockMode() == 1) {
            return false;
        }
        return slidingPaneLayout.isOpen() || slidingPaneLayout.getLockMode() != 2;
    }

    @Override // defpackage.d72
    public final int f(int i, View view) {
        SlidingPaneLayout slidingPaneLayout = this.h;
        SlidingPaneLayout.LayoutParams layoutParams = (SlidingPaneLayout.LayoutParams) slidingPaneLayout.f.getLayoutParams();
        if (!slidingPaneLayout.b()) {
            int paddingLeft = slidingPaneLayout.getPaddingLeft() + ((ViewGroup.MarginLayoutParams) layoutParams).leftMargin;
            return Math.min(Math.max(i, paddingLeft), slidingPaneLayout.i + paddingLeft);
        }
        int width = slidingPaneLayout.getWidth() - (slidingPaneLayout.f.getWidth() + (slidingPaneLayout.getPaddingRight() + ((ViewGroup.MarginLayoutParams) layoutParams).rightMargin));
        return Math.max(Math.min(i, width), width - slidingPaneLayout.i);
    }

    @Override // defpackage.d72
    public final int g(int i, View view) {
        return view.getTop();
    }

    @Override // defpackage.d72
    public final int n(View view) {
        return this.h.i;
    }

    @Override // defpackage.d72
    public final void r(int i, int i2) {
        if (D()) {
            SlidingPaneLayout slidingPaneLayout = this.h;
            slidingPaneLayout.p.c(i2, slidingPaneLayout.f);
        }
    }

    @Override // defpackage.d72
    public final void s(int i) {
        if (D()) {
            SlidingPaneLayout slidingPaneLayout = this.h;
            slidingPaneLayout.p.c(i, slidingPaneLayout.f);
        }
    }

    @Override // defpackage.d72
    public final void t(int i, View view) {
        this.h.setAllChildrenVisible();
    }

    @Override // defpackage.d72
    public final void u(int i) {
        SlidingPaneLayout slidingPaneLayout = this.h;
        CopyOnWriteArrayList copyOnWriteArrayList = slidingPaneLayout.n;
        if (slidingPaneLayout.p.a == 0) {
            float f = slidingPaneLayout.g;
            View view = slidingPaneLayout.f;
            if (f != 1.0f) {
                Iterator it = copyOnWriteArrayList.iterator();
                while (it.hasNext()) {
                    ((SlidingPaneLayout.PanelSlideListener) it.next()).onPanelOpened(view);
                }
                slidingPaneLayout.sendAccessibilityEvent(32);
                slidingPaneLayout.q = true;
                return;
            }
            slidingPaneLayout.e(view);
            View view2 = slidingPaneLayout.f;
            Iterator it2 = copyOnWriteArrayList.iterator();
            while (it2.hasNext()) {
                ((SlidingPaneLayout.PanelSlideListener) it2.next()).onPanelClosed(view2);
            }
            slidingPaneLayout.sendAccessibilityEvent(32);
            slidingPaneLayout.q = false;
        }
    }

    @Override // defpackage.d72
    public final void v(View view, int i, int i2) {
        SlidingPaneLayout slidingPaneLayout = this.h;
        if (slidingPaneLayout.f == null) {
            slidingPaneLayout.g = qf.HUE_RED;
        } else {
            boolean zB = slidingPaneLayout.b();
            SlidingPaneLayout.LayoutParams layoutParams = (SlidingPaneLayout.LayoutParams) slidingPaneLayout.f.getLayoutParams();
            int width = slidingPaneLayout.f.getWidth();
            if (zB) {
                i = (slidingPaneLayout.getWidth() - i) - width;
            }
            float paddingRight = (i - ((zB ? slidingPaneLayout.getPaddingRight() : slidingPaneLayout.getPaddingLeft()) + (zB ? ((ViewGroup.MarginLayoutParams) layoutParams).rightMargin : ((ViewGroup.MarginLayoutParams) layoutParams).leftMargin))) / slidingPaneLayout.i;
            slidingPaneLayout.g = paddingRight;
            if (slidingPaneLayout.k != 0) {
                slidingPaneLayout.c(paddingRight);
            }
            View view2 = slidingPaneLayout.f;
            Iterator it = slidingPaneLayout.n.iterator();
            while (it.hasNext()) {
                ((SlidingPaneLayout.PanelSlideListener) it.next()).onPanelSlide(view2, slidingPaneLayout.g);
            }
        }
        slidingPaneLayout.invalidate();
    }

    @Override // defpackage.d72
    public final void w(View view, float f, float f2) {
        int paddingLeft;
        SlidingPaneLayout.LayoutParams layoutParams = (SlidingPaneLayout.LayoutParams) view.getLayoutParams();
        SlidingPaneLayout slidingPaneLayout = this.h;
        if (slidingPaneLayout.b()) {
            int paddingRight = slidingPaneLayout.getPaddingRight() + ((ViewGroup.MarginLayoutParams) layoutParams).rightMargin;
            if (f < qf.HUE_RED || (f == qf.HUE_RED && slidingPaneLayout.g > 0.5f)) {
                paddingRight += slidingPaneLayout.i;
            }
            paddingLeft = (slidingPaneLayout.getWidth() - paddingRight) - slidingPaneLayout.f.getWidth();
        } else {
            paddingLeft = ((ViewGroup.MarginLayoutParams) layoutParams).leftMargin + slidingPaneLayout.getPaddingLeft();
            if (f > qf.HUE_RED || (f == qf.HUE_RED && slidingPaneLayout.g > 0.5f)) {
                paddingLeft += slidingPaneLayout.i;
            }
        }
        slidingPaneLayout.p.r(paddingLeft, view.getTop());
        slidingPaneLayout.invalidate();
    }
}
