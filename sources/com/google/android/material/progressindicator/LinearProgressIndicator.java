package com.google.android.material.progressindicator;

import android.content.Context;
import android.content.res.TypedArray;
import android.util.AttributeSet;
import androidx.core.view.ViewCompat;
import defpackage.bs0;
import defpackage.cs0;
import defpackage.di1;
import defpackage.ds0;
import defpackage.gs0;
import defpackage.ly;
import defpackage.my1;
import defpackage.nf1;
import defpackage.uh1;
import defpackage.ve;
import defpackage.y12;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class LinearProgressIndicator extends BaseProgressIndicator<gs0> {
    public static final int DEF_STYLE_RES = uh1.Widget_MaterialComponents_LinearProgressIndicator;
    public static final int INDETERMINATE_ANIMATION_TYPE_CONTIGUOUS = 0;
    public static final int INDETERMINATE_ANIMATION_TYPE_DISJOINT = 1;
    public static final int INDICATOR_DIRECTION_END_TO_START = 3;
    public static final int INDICATOR_DIRECTION_LEFT_TO_RIGHT = 0;
    public static final int INDICATOR_DIRECTION_RIGHT_TO_LEFT = 1;
    public static final int INDICATOR_DIRECTION_START_TO_END = 2;

    public LinearProgressIndicator(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i, DEF_STYLE_RES);
        bs0 bs0Var = new bs0((gs0) this.spec);
        bs0Var.b = 300.0f;
        Context context2 = getContext();
        gs0 gs0Var = (gs0) this.spec;
        setIndeterminateDrawable(new d(context2, gs0Var, bs0Var, gs0Var.indeterminateAnimationType == 0 ? new cs0(gs0Var) : new ds0(context2, gs0Var)));
        setProgressDrawable(new ly(getContext(), (gs0) this.spec, bs0Var));
    }

    @Override // com.google.android.material.progressindicator.BaseProgressIndicator
    public final ve createSpec(Context context, AttributeSet attributeSet) {
        int i = nf1.linearProgressIndicatorStyle;
        int i2 = DEF_STYLE_RES;
        gs0 gs0Var = new gs0(context, attributeSet, i, i2);
        int[] iArr = di1.LinearProgressIndicator;
        y12.a(context, attributeSet, i, i2);
        y12.b(context, attributeSet, iArr, i, i2, new int[0]);
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, iArr, i, i2);
        gs0Var.indeterminateAnimationType = typedArrayObtainStyledAttributes.getInt(di1.LinearProgressIndicator_indeterminateAnimationType, 1);
        gs0Var.indicatorDirection = typedArrayObtainStyledAttributes.getInt(di1.LinearProgressIndicator_indicatorDirectionLinear, 0);
        gs0Var.trackStopIndicatorSize = Math.min(typedArrayObtainStyledAttributes.getDimensionPixelSize(di1.LinearProgressIndicator_trackStopIndicatorSize, 0), gs0Var.trackThickness);
        typedArrayObtainStyledAttributes.recycle();
        gs0Var.a();
        gs0Var.a = gs0Var.indicatorDirection == 1;
        return gs0Var;
    }

    public int getIndeterminateAnimationType() {
        return ((gs0) this.spec).indeterminateAnimationType;
    }

    public int getIndicatorDirection() {
        return ((gs0) this.spec).indicatorDirection;
    }

    public int getTrackStopIndicatorSize() {
        return ((gs0) this.spec).trackStopIndicatorSize;
    }

    @Override // android.view.View
    public final void onLayout(boolean z, int i, int i2, int i3, int i4) {
        super.onLayout(z, i, i2, i3, i4);
        S s = this.spec;
        gs0 gs0Var = (gs0) s;
        boolean z2 = true;
        if (((gs0) s).indicatorDirection != 1 && ((ViewCompat.getLayoutDirection(this) != 1 || ((gs0) this.spec).indicatorDirection != 2) && (ViewCompat.getLayoutDirection(this) != 0 || ((gs0) this.spec).indicatorDirection != 3))) {
            z2 = false;
        }
        gs0Var.a = z2;
    }

    @Override // android.widget.ProgressBar, android.view.View
    public final void onSizeChanged(int i, int i2, int i3, int i4) {
        int paddingRight = i - (getPaddingRight() + getPaddingLeft());
        int paddingBottom = i2 - (getPaddingBottom() + getPaddingTop());
        d indeterminateDrawable = getIndeterminateDrawable();
        if (indeterminateDrawable != null) {
            indeterminateDrawable.setBounds(0, 0, paddingRight, paddingBottom);
        }
        ly progressDrawable = getProgressDrawable();
        if (progressDrawable != null) {
            progressDrawable.setBounds(0, 0, paddingRight, paddingBottom);
        }
    }

    public void setIndeterminateAnimationType(int i) {
        if (((gs0) this.spec).indeterminateAnimationType == i) {
            return;
        }
        if (visibleToUser() && isIndeterminate()) {
            my1.k("Cannot change indeterminate animation type while the progress indicator is show in indeterminate mode.");
            return;
        }
        S s = this.spec;
        ((gs0) s).indeterminateAnimationType = i;
        ((gs0) s).a();
        if (i == 0) {
            d indeterminateDrawable = getIndeterminateDrawable();
            cs0 cs0Var = new cs0((gs0) this.spec);
            indeterminateDrawable.m = cs0Var;
            cs0Var.drawable = indeterminateDrawable;
        } else {
            d indeterminateDrawable2 = getIndeterminateDrawable();
            ds0 ds0Var = new ds0(getContext(), (gs0) this.spec);
            indeterminateDrawable2.m = ds0Var;
            ds0Var.drawable = indeterminateDrawable2;
        }
        invalidate();
    }

    @Override // com.google.android.material.progressindicator.BaseProgressIndicator
    public void setIndicatorColor(int... iArr) {
        super.setIndicatorColor(iArr);
        ((gs0) this.spec).a();
    }

    public void setIndicatorDirection(int i) {
        S s = this.spec;
        ((gs0) s).indicatorDirection = i;
        gs0 gs0Var = (gs0) s;
        boolean z = true;
        if (i != 1 && ((ViewCompat.getLayoutDirection(this) != 1 || ((gs0) this.spec).indicatorDirection != 2) && (ViewCompat.getLayoutDirection(this) != 0 || i != 3))) {
            z = false;
        }
        gs0Var.a = z;
        invalidate();
    }

    @Override // com.google.android.material.progressindicator.BaseProgressIndicator
    public void setProgressCompat(int i, boolean z) {
        S s = this.spec;
        if (s != 0 && ((gs0) s).indeterminateAnimationType == 0 && isIndeterminate()) {
            return;
        }
        super.setProgressCompat(i, z);
    }

    @Override // com.google.android.material.progressindicator.BaseProgressIndicator
    public void setTrackCornerRadius(int i) {
        super.setTrackCornerRadius(i);
        ((gs0) this.spec).a();
        invalidate();
    }

    public void setTrackStopIndicatorSize(int i) {
        S s = this.spec;
        if (((gs0) s).trackStopIndicatorSize != i) {
            ((gs0) s).trackStopIndicatorSize = Math.min(i, ((gs0) s).trackThickness);
            ((gs0) this.spec).a();
            invalidate();
        }
    }

    public LinearProgressIndicator(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, nf1.linearProgressIndicatorStyle);
    }

    public LinearProgressIndicator(Context context) {
        this(context, null);
    }
}
