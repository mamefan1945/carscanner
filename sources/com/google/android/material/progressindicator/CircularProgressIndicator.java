package com.google.android.material.progressindicator;

import android.content.Context;
import android.content.res.TypedArray;
import android.util.AttributeSet;
import androidx.vectordrawable.graphics.drawable.VectorDrawableCompat;
import defpackage.ag1;
import defpackage.di1;
import defpackage.fg1;
import defpackage.ly;
import defpackage.nf1;
import defpackage.nx0;
import defpackage.tm;
import defpackage.uh1;
import defpackage.um;
import defpackage.y12;
import defpackage.zm;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class CircularProgressIndicator extends BaseProgressIndicator<zm> {
    public static final int DEF_STYLE_RES = uh1.Widget_MaterialComponents_CircularProgressIndicator;
    public static final int INDICATOR_DIRECTION_CLOCKWISE = 0;
    public static final int INDICATOR_DIRECTION_COUNTERCLOCKWISE = 1;

    public CircularProgressIndicator(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i, DEF_STYLE_RES);
        tm tmVar = new tm((zm) this.spec);
        Context context2 = getContext();
        zm zmVar = (zm) this.spec;
        d dVar = new d(context2, zmVar, tmVar, new um(zmVar));
        dVar.n = VectorDrawableCompat.create(context2.getResources(), fg1.indeterminate_static, null);
        setIndeterminateDrawable(dVar);
        setProgressDrawable(new ly(getContext(), (zm) this.spec, tmVar));
    }

    @Override // com.google.android.material.progressindicator.BaseProgressIndicator
    public zm createSpec(Context context, AttributeSet attributeSet) {
        int i = nf1.circularProgressIndicatorStyle;
        int i2 = DEF_STYLE_RES;
        zm zmVar = new zm(context, attributeSet, i, i2);
        int dimensionPixelSize = context.getResources().getDimensionPixelSize(ag1.mtrl_progress_circular_size_medium);
        int dimensionPixelSize2 = context.getResources().getDimensionPixelSize(ag1.mtrl_progress_circular_inset_medium);
        int[] iArr = di1.CircularProgressIndicator;
        y12.a(context, attributeSet, i, i2);
        y12.b(context, attributeSet, iArr, i, i2, new int[0]);
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, iArr, i, i2);
        zmVar.indicatorSize = Math.max(nx0.c(context, typedArrayObtainStyledAttributes, di1.CircularProgressIndicator_indicatorSize, dimensionPixelSize), zmVar.trackThickness * 2);
        zmVar.indicatorInset = nx0.c(context, typedArrayObtainStyledAttributes, di1.CircularProgressIndicator_indicatorInset, dimensionPixelSize2);
        zmVar.indicatorDirection = typedArrayObtainStyledAttributes.getInt(di1.CircularProgressIndicator_indicatorDirectionCircular, 0);
        typedArrayObtainStyledAttributes.recycle();
        zmVar.a();
        return zmVar;
    }

    public int getIndicatorDirection() {
        return ((zm) this.spec).indicatorDirection;
    }

    public int getIndicatorInset() {
        return ((zm) this.spec).indicatorInset;
    }

    public int getIndicatorSize() {
        return ((zm) this.spec).indicatorSize;
    }

    public void setIndicatorDirection(int i) {
        ((zm) this.spec).indicatorDirection = i;
        invalidate();
    }

    public void setIndicatorInset(int i) {
        S s = this.spec;
        if (((zm) s).indicatorInset != i) {
            ((zm) s).indicatorInset = i;
            invalidate();
        }
    }

    public void setIndicatorSize(int i) {
        int iMax = Math.max(i, getTrackThickness() * 2);
        S s = this.spec;
        if (((zm) s).indicatorSize != iMax) {
            ((zm) s).indicatorSize = iMax;
            ((zm) s).a();
            requestLayout();
            invalidate();
        }
    }

    @Override // com.google.android.material.progressindicator.BaseProgressIndicator
    public void setTrackThickness(int i) {
        super.setTrackThickness(i);
        ((zm) this.spec).a();
    }

    public CircularProgressIndicator(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, nf1.circularProgressIndicatorStyle);
    }

    public CircularProgressIndicator(Context context) {
        this(context, null);
    }
}
