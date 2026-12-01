package androidx.constraintlayout.helper.widget;

import android.content.Context;
import android.content.res.TypedArray;
import android.util.AttributeSet;
import android.view.View;
import androidx.constraintlayout.core.widgets.ConstraintWidget;
import androidx.constraintlayout.widget.ConstraintHelper;
import androidx.constraintlayout.widget.ConstraintLayout;
import defpackage.gi1;
import defpackage.qf;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class Layer extends ConstraintHelper {
    public float b;
    public float c;
    public float d;
    public ConstraintLayout e;
    public float f;
    public float g;
    public final boolean h;
    public View[] i;
    public float j;
    public float k;
    public boolean l;
    public boolean m;
    protected float mComputedCenterX;
    protected float mComputedCenterY;
    protected float mComputedMaxX;
    protected float mComputedMaxY;
    protected float mComputedMinX;
    protected float mComputedMinY;

    public Layer(Context context) {
        super(context);
        this.b = Float.NaN;
        this.c = Float.NaN;
        this.d = Float.NaN;
        this.f = 1.0f;
        this.g = 1.0f;
        this.mComputedCenterX = Float.NaN;
        this.mComputedCenterY = Float.NaN;
        this.mComputedMaxX = Float.NaN;
        this.mComputedMaxY = Float.NaN;
        this.mComputedMinX = Float.NaN;
        this.mComputedMinY = Float.NaN;
        this.h = true;
        this.i = null;
        this.j = qf.HUE_RED;
        this.k = qf.HUE_RED;
    }

    @Override // androidx.constraintlayout.widget.ConstraintHelper
    public final void applyLayoutFeaturesInConstraintSet(ConstraintLayout constraintLayout) {
        applyLayoutFeatures(constraintLayout);
    }

    public void calcCenters() {
        if (this.e == null) {
            return;
        }
        if (this.h || Float.isNaN(this.mComputedCenterX) || Float.isNaN(this.mComputedCenterY)) {
            if (!Float.isNaN(this.b) && !Float.isNaN(this.c)) {
                this.mComputedCenterY = this.c;
                this.mComputedCenterX = this.b;
                return;
            }
            View[] views = getViews(this.e);
            int left = views[0].getLeft();
            int top = views[0].getTop();
            int right = views[0].getRight();
            int bottom = views[0].getBottom();
            for (int i = 0; i < this.mCount; i++) {
                View view = views[i];
                left = Math.min(left, view.getLeft());
                top = Math.min(top, view.getTop());
                right = Math.max(right, view.getRight());
                bottom = Math.max(bottom, view.getBottom());
            }
            this.mComputedMaxX = right;
            this.mComputedMaxY = bottom;
            this.mComputedMinX = left;
            this.mComputedMinY = top;
            if (Float.isNaN(this.b)) {
                this.mComputedCenterX = (left + right) / 2;
            } else {
                this.mComputedCenterX = this.b;
            }
            if (Float.isNaN(this.c)) {
                this.mComputedCenterY = (top + bottom) / 2;
            } else {
                this.mComputedCenterY = this.c;
            }
        }
    }

    public final void f() {
        int i;
        if (this.e == null || (i = this.mCount) == 0) {
            return;
        }
        View[] viewArr = this.i;
        if (viewArr == null || viewArr.length != i) {
            this.i = new View[i];
        }
        for (int i2 = 0; i2 < this.mCount; i2++) {
            this.i[i2] = this.e.getViewById(this.mIds[i2]);
        }
    }

    public final void g() {
        if (this.e == null) {
            return;
        }
        if (this.i == null) {
            f();
        }
        calcCenters();
        double radians = Float.isNaN(this.d) ? 0.0d : Math.toRadians(this.d);
        float fSin = (float) Math.sin(radians);
        float fCos = (float) Math.cos(radians);
        float f = this.f;
        float f2 = f * fCos;
        float f3 = this.g;
        float f4 = (-f3) * fSin;
        float f5 = f * fSin;
        float f6 = f3 * fCos;
        for (int i = 0; i < this.mCount; i++) {
            View view = this.i[i];
            int right = (view.getRight() + view.getLeft()) / 2;
            int bottom = (view.getBottom() + view.getTop()) / 2;
            float f7 = right - this.mComputedCenterX;
            float f8 = bottom - this.mComputedCenterY;
            float f9 = (((f4 * f8) + (f2 * f7)) - f7) + this.j;
            float f10 = (((f6 * f8) + (f7 * f5)) - f8) + this.k;
            view.setTranslationX(f9);
            view.setTranslationY(f10);
            view.setScaleY(this.g);
            view.setScaleX(this.f);
            if (!Float.isNaN(this.d)) {
                view.setRotation(this.d);
            }
        }
    }

    @Override // androidx.constraintlayout.widget.ConstraintHelper
    public final void init(AttributeSet attributeSet) {
        super.init(attributeSet);
        this.mUseViewMeasure = false;
        if (attributeSet != null) {
            TypedArray typedArrayObtainStyledAttributes = getContext().obtainStyledAttributes(attributeSet, gi1.ConstraintLayout_Layout);
            int indexCount = typedArrayObtainStyledAttributes.getIndexCount();
            for (int i = 0; i < indexCount; i++) {
                int index = typedArrayObtainStyledAttributes.getIndex(i);
                if (index == gi1.ConstraintLayout_Layout_android_visibility) {
                    this.l = true;
                } else if (index == gi1.ConstraintLayout_Layout_android_elevation) {
                    this.m = true;
                }
            }
            typedArrayObtainStyledAttributes.recycle();
        }
    }

    @Override // androidx.constraintlayout.widget.ConstraintHelper, android.view.View
    public final void onAttachedToWindow() {
        super.onAttachedToWindow();
        this.e = (ConstraintLayout) getParent();
        if (this.l || this.m) {
            int visibility = getVisibility();
            float elevation = getElevation();
            for (int i = 0; i < this.mCount; i++) {
                View viewById = this.e.getViewById(this.mIds[i]);
                if (viewById != null) {
                    if (this.l) {
                        viewById.setVisibility(visibility);
                    }
                    if (this.m && elevation > qf.HUE_RED) {
                        viewById.setTranslationZ(viewById.getTranslationZ() + elevation);
                    }
                }
            }
        }
    }

    @Override // android.view.View
    public void setElevation(float f) {
        super.setElevation(f);
        applyLayoutFeatures();
    }

    @Override // android.view.View
    public void setPivotX(float f) {
        this.b = f;
        g();
    }

    @Override // android.view.View
    public void setPivotY(float f) {
        this.c = f;
        g();
    }

    @Override // android.view.View
    public void setRotation(float f) {
        this.d = f;
        g();
    }

    @Override // android.view.View
    public void setScaleX(float f) {
        this.f = f;
        g();
    }

    @Override // android.view.View
    public void setScaleY(float f) {
        this.g = f;
        g();
    }

    @Override // android.view.View
    public void setTranslationX(float f) {
        this.j = f;
        g();
    }

    @Override // android.view.View
    public void setTranslationY(float f) {
        this.k = f;
        g();
    }

    @Override // android.view.View
    public void setVisibility(int i) {
        super.setVisibility(i);
        applyLayoutFeatures();
    }

    @Override // androidx.constraintlayout.widget.ConstraintHelper
    public final void updatePostLayout(ConstraintLayout constraintLayout) {
        f();
        this.mComputedCenterX = Float.NaN;
        this.mComputedCenterY = Float.NaN;
        ConstraintWidget constraintWidget = ((ConstraintLayout.LayoutParams) getLayoutParams()).getConstraintWidget();
        constraintWidget.setWidth(0);
        constraintWidget.setHeight(0);
        calcCenters();
        layout(((int) this.mComputedMinX) - getPaddingLeft(), ((int) this.mComputedMinY) - getPaddingTop(), getPaddingRight() + ((int) this.mComputedMaxX), getPaddingBottom() + ((int) this.mComputedMaxY));
        g();
    }

    @Override // androidx.constraintlayout.widget.ConstraintHelper
    public final void updatePreDraw(ConstraintLayout constraintLayout) {
        this.e = constraintLayout;
        float rotation = getRotation();
        if (rotation != qf.HUE_RED) {
            this.d = rotation;
        } else {
            if (Float.isNaN(this.d)) {
                return;
            }
            this.d = rotation;
        }
    }

    public Layer(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        this.b = Float.NaN;
        this.c = Float.NaN;
        this.d = Float.NaN;
        this.f = 1.0f;
        this.g = 1.0f;
        this.mComputedCenterX = Float.NaN;
        this.mComputedCenterY = Float.NaN;
        this.mComputedMaxX = Float.NaN;
        this.mComputedMaxY = Float.NaN;
        this.mComputedMinX = Float.NaN;
        this.mComputedMinY = Float.NaN;
        this.h = true;
        this.i = null;
        this.j = qf.HUE_RED;
        this.k = qf.HUE_RED;
    }

    public Layer(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        this.b = Float.NaN;
        this.c = Float.NaN;
        this.d = Float.NaN;
        this.f = 1.0f;
        this.g = 1.0f;
        this.mComputedCenterX = Float.NaN;
        this.mComputedCenterY = Float.NaN;
        this.mComputedMaxX = Float.NaN;
        this.mComputedMaxY = Float.NaN;
        this.mComputedMinX = Float.NaN;
        this.mComputedMinY = Float.NaN;
        this.h = true;
        this.i = null;
        this.j = qf.HUE_RED;
        this.k = qf.HUE_RED;
    }
}
