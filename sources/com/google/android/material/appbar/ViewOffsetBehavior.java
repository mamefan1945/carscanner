package com.google.android.material.appbar;

import android.content.Context;
import android.util.AttributeSet;
import android.view.View;
import androidx.coordinatorlayout.widget.CoordinatorLayout;
import defpackage.jc2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
class ViewOffsetBehavior<V extends View> extends CoordinatorLayout.Behavior<V> {
    public jc2 a;
    public int b;
    public int c;

    public ViewOffsetBehavior() {
        this.b = 0;
        this.c = 0;
    }

    public int a() {
        return getTopAndBottomOffset();
    }

    public int getLeftAndRightOffset() {
        jc2 jc2Var = this.a;
        if (jc2Var != null) {
            return jc2Var.e;
        }
        return 0;
    }

    public int getTopAndBottomOffset() {
        jc2 jc2Var = this.a;
        if (jc2Var != null) {
            return jc2Var.d;
        }
        return 0;
    }

    public boolean isHorizontalOffsetEnabled() {
        jc2 jc2Var = this.a;
        return jc2Var != null && jc2Var.g;
    }

    public boolean isVerticalOffsetEnabled() {
        jc2 jc2Var = this.a;
        return jc2Var != null && jc2Var.f;
    }

    public void layoutChild(CoordinatorLayout coordinatorLayout, V v, int i) {
        coordinatorLayout.onLayoutChild(v, i);
    }

    @Override // androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
    public boolean onLayoutChild(CoordinatorLayout coordinatorLayout, V v, int i) {
        layoutChild(coordinatorLayout, v, i);
        jc2 jc2Var = this.a;
        if (jc2Var == null) {
            jc2Var = new jc2(v);
            this.a = jc2Var;
        }
        View view = jc2Var.a;
        jc2Var.b = view.getTop();
        jc2Var.c = view.getLeft();
        this.a.a();
        int i2 = this.b;
        if (i2 != 0) {
            this.a.b(i2);
            this.b = 0;
        }
        int i3 = this.c;
        if (i3 == 0) {
            return true;
        }
        jc2 jc2Var2 = this.a;
        if (jc2Var2.g && jc2Var2.e != i3) {
            jc2Var2.e = i3;
            jc2Var2.a();
        }
        this.c = 0;
        return true;
    }

    public void setHorizontalOffsetEnabled(boolean z) {
        jc2 jc2Var = this.a;
        if (jc2Var != null) {
            jc2Var.g = z;
        }
    }

    public boolean setLeftAndRightOffset(int i) {
        jc2 jc2Var = this.a;
        if (jc2Var == null) {
            this.c = i;
            return false;
        }
        if (!jc2Var.g || jc2Var.e == i) {
            return false;
        }
        jc2Var.e = i;
        jc2Var.a();
        return true;
    }

    public boolean setTopAndBottomOffset(int i) {
        jc2 jc2Var = this.a;
        if (jc2Var != null) {
            return jc2Var.b(i);
        }
        this.b = i;
        return false;
    }

    public void setVerticalOffsetEnabled(boolean z) {
        jc2 jc2Var = this.a;
        if (jc2Var != null) {
            jc2Var.f = z;
        }
    }

    public ViewOffsetBehavior(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        this.b = 0;
        this.c = 0;
    }
}
