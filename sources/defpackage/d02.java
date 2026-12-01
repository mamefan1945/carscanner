package defpackage;

import android.view.View;
import android.view.ViewParent;
import androidx.core.view.ViewCompat;
import com.google.android.material.behavior.SwipeDismissBehavior;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d02 extends d72 {
    public int h;
    public int i = -1;
    public final /* synthetic */ SwipeDismissBehavior j;

    public d02(SwipeDismissBehavior swipeDismissBehavior) {
        this.j = swipeDismissBehavior;
    }

    @Override // defpackage.d72
    public final boolean A(int i, View view) {
        int i2 = this.i;
        return (i2 == -1 || i2 == i) && this.j.a(view);
    }

    @Override // defpackage.d72
    public final int f(int i, View view) {
        int width;
        int width2;
        boolean z = ViewCompat.getLayoutDirection(view) == 1;
        byte b = this.j.d;
        if (b == 0) {
            width = this.h;
            if (z) {
                width -= view.getWidth();
                width2 = this.h;
            } else {
                width2 = view.getWidth() + width;
            }
        } else {
            int i2 = this.h;
            if (b != 1) {
                width = i2 - view.getWidth();
                width2 = this.h + view.getWidth();
            } else if (z) {
                width2 = view.getWidth() + i2;
                width = i2;
            } else {
                width = i2 - view.getWidth();
                width2 = this.h;
            }
        }
        return Math.min(Math.max(width, i), width2);
    }

    @Override // defpackage.d72
    public final int g(int i, View view) {
        return view.getTop();
    }

    @Override // defpackage.d72
    public final int n(View view) {
        return view.getWidth();
    }

    @Override // defpackage.d72
    public final void t(int i, View view) {
        this.i = i;
        this.h = view.getLeft();
        ViewParent parent = view.getParent();
        if (parent != null) {
            SwipeDismissBehavior swipeDismissBehavior = this.j;
            swipeDismissBehavior.c = true;
            parent.requestDisallowInterceptTouchEvent(true);
            swipeDismissBehavior.c = false;
        }
    }

    @Override // defpackage.d72
    public final void v(View view, int i, int i2) {
        float width = view.getWidth();
        SwipeDismissBehavior swipeDismissBehavior = this.j;
        float f = width * swipeDismissBehavior.f;
        float width2 = view.getWidth() * swipeDismissBehavior.g;
        float fAbs = Math.abs(i - this.h);
        if (fAbs <= f) {
            view.setAlpha(1.0f);
        } else if (fAbs >= width2) {
            view.setAlpha(qf.HUE_RED);
        } else {
            view.setAlpha(Math.min(Math.max(qf.HUE_RED, 1.0f - ((fAbs - f) / (width2 - f))), 1.0f));
        }
    }

    /* JADX WARN: Code duplicated, block: B:27:0x0050  */
    /* JADX WARN: Code duplicated, block: B:29:0x0054  */
    /* JADX WARN: Code duplicated, block: B:32:0x005d  */
    /* JADX WARN: Code duplicated, block: B:33:0x005f  */
    /* JADX WARN: Code duplicated, block: B:35:0x0065  */
    @Override // defpackage.d72
    public final void w(View view, float f, float f2) {
        int i;
        int left;
        int i2;
        this.i = -1;
        int width = view.getWidth();
        boolean z = false;
        SwipeDismissBehavior swipeDismissBehavior = this.j;
        if (f != qf.HUE_RED) {
            boolean z2 = ViewCompat.getLayoutDirection(view) == 1;
            byte b = swipeDismissBehavior.d;
            if (b != 2 && (b != 0 ? b != 1 || (!z2 ? f < qf.HUE_RED : f > qf.HUE_RED) : !z2 ? f > qf.HUE_RED : f < qf.HUE_RED)) {
                i = this.h;
            } else {
                if (f >= qf.HUE_RED) {
                    left = view.getLeft();
                    i2 = this.h;
                    if (left < i2) {
                        i = this.h - width;
                    } else {
                        i = i2 + width;
                    }
                } else {
                    i = this.h - width;
                }
                z = true;
            }
        } else {
            if (Math.abs(view.getLeft() - this.h) >= Math.round(view.getWidth() * swipeDismissBehavior.e)) {
                if (f >= qf.HUE_RED) {
                    left = view.getLeft();
                    i2 = this.h;
                    if (left < i2) {
                        i = this.h - width;
                    } else {
                        i = i2 + width;
                    }
                } else {
                    i = this.h - width;
                }
                z = true;
            } else {
                i = this.h;
            }
        }
        if (swipeDismissBehavior.a.r(i, view.getTop())) {
            ViewCompat.postOnAnimation(view, new w23(swipeDismissBehavior, view, z));
        }
    }
}
