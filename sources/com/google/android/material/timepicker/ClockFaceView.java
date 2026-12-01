package com.google.android.material.timepicker;

import android.R;
import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.Resources;
import android.content.res.TypedArray;
import android.graphics.RadialGradient;
import android.graphics.Rect;
import android.graphics.RectF;
import android.graphics.Shader;
import android.util.AttributeSet;
import android.util.DisplayMetrics;
import android.util.SparseArray;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.view.accessibility.AccessibilityNodeInfo;
import android.widget.TextView;
import androidx.appcompat.content.res.AppCompatResources;
import androidx.constraintlayout.core.widgets.analyzer.BasicMeasure;
import androidx.core.view.ViewCompat;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import defpackage.ag1;
import defpackage.di1;
import defpackage.hh1;
import defpackage.nf1;
import defpackage.nx0;
import defpackage.oi1;
import defpackage.pg1;
import defpackage.qf;
import defpackage.uf1;
import defpackage.uh1;
import defpackage.zn;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
class ClockFaceView extends oi1 implements zn {
    public final int[] A;
    public final float[] B;
    public final int C;
    public final int D;
    public final int E;
    public final int F;
    public String[] G;
    public float H;
    public final ColorStateList I;
    public final ClockHandView u;
    public final Rect v;
    public final RectF w;
    public final Rect x;
    public final SparseArray y;
    public final c z;

    public ClockFaceView(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        this.v = new Rect();
        this.w = new RectF();
        this.x = new Rect();
        this.y = new SparseArray();
        this.B = new float[]{qf.HUE_RED, 0.9f, 1.0f};
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, di1.ClockFaceView, i, uh1.Widget_MaterialComponents_TimePicker_Clock);
        Resources resources = getResources();
        ColorStateList colorStateListB = nx0.b(context, typedArrayObtainStyledAttributes, di1.ClockFaceView_clockNumberTextColor);
        this.I = colorStateListB;
        LayoutInflater.from(context).inflate(hh1.material_clockface_view, (ViewGroup) this, true);
        ClockHandView clockHandView = (ClockHandView) findViewById(pg1.material_clock_hand);
        this.u = clockHandView;
        this.C = resources.getDimensionPixelSize(ag1.material_clock_hand_padding);
        int colorForState = colorStateListB.getColorForState(new int[]{R.attr.state_selected}, colorStateListB.getDefaultColor());
        this.A = new int[]{colorForState, colorForState, colorStateListB.getDefaultColor()};
        clockHandView.j.add(this);
        int defaultColor = AppCompatResources.getColorStateList(context, uf1.material_timepicker_clockface).getDefaultColor();
        ColorStateList colorStateListB2 = nx0.b(context, typedArrayObtainStyledAttributes, di1.ClockFaceView_clockFaceBackgroundColor);
        setBackgroundColor(colorStateListB2 != null ? colorStateListB2.getDefaultColor() : defaultColor);
        getViewTreeObserver().addOnPreDrawListener(new b(this));
        setFocusable(true);
        typedArrayObtainStyledAttributes.recycle();
        this.z = new c(this);
        String[] strArr = new String[12];
        Arrays.fill(strArr, "");
        setValues(strArr, 0);
        this.D = resources.getDimensionPixelSize(ag1.material_time_picker_minimum_screen_height);
        this.E = resources.getDimensionPixelSize(ag1.material_time_picker_minimum_screen_width);
        this.F = resources.getDimensionPixelSize(ag1.material_clock_size);
    }

    @Override // defpackage.zn
    public final void a(float f, boolean z) {
        if (Math.abs(this.H - f) > 0.001f) {
            this.H = f;
            d();
        }
    }

    @Override // defpackage.oi1
    public final void c() {
        super.c();
        int i = 0;
        while (true) {
            SparseArray sparseArray = this.y;
            if (i >= sparseArray.size()) {
                return;
            }
            ((TextView) sparseArray.get(i)).setVisibility(0);
            i++;
        }
    }

    public final void d() {
        SparseArray sparseArray;
        Rect rect;
        RectF rectF;
        RectF rectF2 = this.u.n;
        float f = Float.MAX_VALUE;
        TextView textView = null;
        int i = 0;
        while (true) {
            sparseArray = this.y;
            int size = sparseArray.size();
            rect = this.v;
            rectF = this.w;
            if (i >= size) {
                break;
            }
            TextView textView2 = (TextView) sparseArray.get(i);
            if (textView2 != null) {
                textView2.getHitRect(rect);
                rectF.set(rect);
                rectF.union(rectF2);
                float fHeight = rectF.height() * rectF.width();
                if (fHeight < f) {
                    textView = textView2;
                    f = fHeight;
                }
            }
            i++;
        }
        for (int i2 = 0; i2 < sparseArray.size(); i2++) {
            TextView textView3 = (TextView) sparseArray.get(i2);
            if (textView3 != null) {
                textView3.setSelected(textView3 == textView);
                textView3.getHitRect(rect);
                rectF.set(rect);
                Rect rect2 = this.x;
                textView3.getLineBounds(0, rect2);
                rectF.inset(rect2.left, rect2.top);
                textView3.getPaint().setShader(RectF.intersects(rectF2, rectF) ? new RadialGradient(rectF2.centerX() - rectF.left, rectF2.centerY() - rectF.top, 0.5f * rectF2.width(), this.A, this.B, Shader.TileMode.CLAMP) : null);
                textView3.invalidate();
            }
        }
    }

    @Override // android.view.View
    public final void onInitializeAccessibilityNodeInfo(AccessibilityNodeInfo accessibilityNodeInfo) {
        super.onInitializeAccessibilityNodeInfo(accessibilityNodeInfo);
        AccessibilityNodeInfoCompat.wrap(accessibilityNodeInfo).setCollectionInfo(AccessibilityNodeInfoCompat.CollectionInfoCompat.obtain(1, this.G.length, false, 1));
    }

    @Override // androidx.constraintlayout.widget.ConstraintLayout, android.view.ViewGroup, android.view.View
    public final void onLayout(boolean z, int i, int i2, int i3, int i4) {
        super.onLayout(z, i, i2, i3, i4);
        d();
    }

    @Override // androidx.constraintlayout.widget.ConstraintLayout, android.view.View
    public final void onMeasure(int i, int i2) {
        DisplayMetrics displayMetrics = getResources().getDisplayMetrics();
        int iMax = (int) (this.F / Math.max(Math.max(this.D / displayMetrics.heightPixels, this.E / displayMetrics.widthPixels), 1.0f));
        int iMakeMeasureSpec = View.MeasureSpec.makeMeasureSpec(iMax, BasicMeasure.EXACTLY);
        setMeasuredDimension(iMax, iMax);
        super.onMeasure(iMakeMeasureSpec, iMakeMeasureSpec);
    }

    public void setCurrentLevel(int i) {
        this.u.setCurrentLevel(i);
    }

    public void setHandRotation(float f) {
        this.u.setHandRotation(f);
        d();
    }

    @Override // defpackage.oi1
    public void setRadius(int i) {
        if (i != this.s) {
            super.setRadius(i);
            this.u.setCircleRadius(this.s);
        }
    }

    public void setValues(String[] strArr, int i) {
        this.G = strArr;
        LayoutInflater layoutInflaterFrom = LayoutInflater.from(getContext());
        SparseArray sparseArray = this.y;
        int size = sparseArray.size();
        boolean z = false;
        for (int i2 = 0; i2 < Math.max(this.G.length, size); i2++) {
            TextView textView = (TextView) sparseArray.get(i2);
            if (i2 >= this.G.length) {
                removeView(textView);
                sparseArray.remove(i2);
            } else {
                if (textView == null) {
                    textView = (TextView) layoutInflaterFrom.inflate(hh1.material_clockface_textview, (ViewGroup) this, false);
                    sparseArray.put(i2, textView);
                    addView(textView);
                }
                textView.setText(this.G[i2]);
                textView.setTag(pg1.material_value_index, Integer.valueOf(i2));
                int i3 = (i2 / 12) + 1;
                textView.setTag(pg1.material_clock_level, Integer.valueOf(i3));
                if (i3 > 1) {
                    z = true;
                }
                ViewCompat.setAccessibilityDelegate(textView, this.z);
                textView.setTextColor(this.I);
                if (i != 0) {
                    textView.setContentDescription(getResources().getString(i, this.G[i2]));
                }
            }
        }
        this.u.setMultiLevel(z);
    }

    public ClockFaceView(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, nf1.materialClockStyle);
    }

    public ClockFaceView(Context context) {
        this(context, null);
    }
}
