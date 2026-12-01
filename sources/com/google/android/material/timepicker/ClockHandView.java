package com.google.android.material.timepicker;

import android.animation.TimeInterpolator;
import android.animation.ValueAnimator;
import android.content.Context;
import android.content.res.Resources;
import android.content.res.TypedArray;
import android.graphics.Canvas;
import android.graphics.Paint;
import android.graphics.RectF;
import android.util.AttributeSet;
import android.util.Pair;
import android.view.MotionEvent;
import android.view.View;
import android.view.ViewConfiguration;
import android.view.accessibility.AccessibilityManager;
import androidx.core.content.ContextCompat;
import androidx.core.view.ViewCompat;
import defpackage.ag1;
import defpackage.b43;
import defpackage.bw0;
import defpackage.di1;
import defpackage.j22;
import defpackage.k7;
import defpackage.nf1;
import defpackage.qf;
import defpackage.tx0;
import defpackage.uh1;
import defpackage.vd2;
import defpackage.xn;
import defpackage.yn;
import defpackage.zn;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
class ClockHandView extends View {
    public final int a;
    public final TimeInterpolator b;
    public final ValueAnimator c;
    public boolean d;
    public float e;
    public float f;
    public boolean g;
    public final int h;
    public boolean i;
    public final ArrayList j;
    public final int k;
    public final float l;
    public final Paint m;
    public final RectF n;
    public final int o;
    public float p;
    public boolean q;
    public yn r;
    public double s;
    public int t;
    public int u;

    public ClockHandView(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        this.c = new ValueAnimator();
        this.j = new ArrayList();
        Paint paint = new Paint();
        this.m = paint;
        this.n = new RectF();
        this.u = 1;
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, di1.ClockHandView, i, uh1.Widget_MaterialComponents_TimePicker_Clock);
        this.a = bw0.c(context, nf1.motionDurationLong2, 200);
        this.b = b43.v(context, nf1.motionEasingEmphasizedInterpolator, k7.FAST_OUT_SLOW_IN_INTERPOLATOR);
        this.t = typedArrayObtainStyledAttributes.getDimensionPixelSize(di1.ClockHandView_materialCircleRadius, 0);
        this.k = typedArrayObtainStyledAttributes.getDimensionPixelSize(di1.ClockHandView_selectorSize, 0);
        Resources resources = getResources();
        this.o = resources.getDimensionPixelSize(ag1.material_clock_hand_stroke_width);
        this.l = resources.getDimensionPixelSize(ag1.material_clock_hand_center_dot_radius);
        int color = typedArrayObtainStyledAttributes.getColor(di1.ClockHandView_clockHandColor, 0);
        paint.setAntiAlias(true);
        paint.setColor(color);
        setHandRotation(qf.HUE_RED);
        this.h = ViewConfiguration.get(context).getScaledTouchSlop();
        ViewCompat.setImportantForAccessibility(this, 2);
        typedArrayObtainStyledAttributes.recycle();
    }

    /* JADX INFO: Access modifiers changed from: private */
    public void setHandRotationInternal(float f, boolean z) {
        float f2 = f % 360.0f;
        this.p = f2;
        this.s = Math.toRadians(f2 - 90.0f);
        int height = getHeight() / 2;
        int width = getWidth() / 2;
        int i = this.u;
        int iRound = this.t;
        if (i == 2) {
            iRound = Math.round(iRound * 0.66f);
        }
        float f3 = width;
        float f4 = iRound;
        float fCos = (((float) Math.cos(this.s)) * f4) + f3;
        float fSin = (f4 * ((float) Math.sin(this.s))) + height;
        float f5 = this.k;
        this.n.set(fCos - f5, fSin - f5, fCos + f5, fSin + f5);
        ArrayList arrayList = this.j;
        int size = arrayList.size();
        int i2 = 0;
        while (i2 < size) {
            Object obj = arrayList.get(i2);
            i2++;
            ((zn) obj).a(f2, z);
        }
        invalidate();
    }

    public final int b(float f, float f2) {
        int degrees = (int) Math.toDegrees(Math.atan2(f2 - (getHeight() / 2), f - (getWidth() / 2)));
        int i = degrees + 90;
        return i < 0 ? degrees + 450 : i;
    }

    @Override // android.view.View
    public final void onDraw(Canvas canvas) {
        super.onDraw(canvas);
        int height = getHeight() / 2;
        int width = getWidth() / 2;
        int i = this.u;
        int iRound = this.t;
        if (i == 2) {
            iRound = Math.round(iRound * 0.66f);
        }
        float f = width;
        float f2 = iRound;
        float fCos = (((float) Math.cos(this.s)) * f2) + f;
        float f3 = height;
        float fSin = (f2 * ((float) Math.sin(this.s))) + f3;
        Paint paint = this.m;
        paint.setStrokeWidth(qf.HUE_RED);
        int i2 = this.k;
        canvas.drawCircle(fCos, fSin, i2, paint);
        double dSin = Math.sin(this.s);
        double d = iRound - i2;
        paint.setStrokeWidth(this.o);
        canvas.drawLine(f, f3, width + ((int) (Math.cos(this.s) * d)), height + ((int) (d * dSin)), paint);
        canvas.drawCircle(f, f3, this.l, paint);
    }

    @Override // android.view.View
    public final void onLayout(boolean z, int i, int i2, int i3, int i4) {
        super.onLayout(z, i, i2, i3, i4);
        if (this.c.isRunning()) {
            return;
        }
        setHandRotation(this.p);
    }

    @Override // android.view.View
    public final boolean onTouchEvent(MotionEvent motionEvent) {
        boolean z;
        boolean z2;
        boolean z3;
        boolean z4;
        yn ynVar;
        int actionMasked = motionEvent.getActionMasked();
        float x = motionEvent.getX();
        float y = motionEvent.getY();
        if (actionMasked != 0) {
            if (actionMasked == 1 || actionMasked == 2) {
                int i = (int) (x - this.e);
                int i2 = (int) (y - this.f);
                this.g = (i2 * i2) + (i * i) > this.h;
                z3 = this.q;
                z2 = actionMasked == 1;
                if (this.i) {
                    this.u = tx0.a((float) (getWidth() / 2), (float) (getHeight() / 2), x, y) > ((float) Math.round(((float) this.t) * 0.66f)) + vd2.c(getContext(), 12) ? 1 : 2;
                }
                z = false;
            } else {
                z2 = false;
                z = false;
                z3 = false;
            }
        } else {
            this.e = x;
            this.f = y;
            this.g = true;
            this.q = false;
            z = true;
            z2 = false;
            z3 = false;
        }
        boolean z5 = this.q;
        float fB = b(x, y);
        boolean z6 = this.p != fB;
        if (z && z6) {
            z4 = true;
        } else if (z6 || z3) {
            setHandRotation(fB, z2 && this.d);
            z4 = true;
        } else {
            z4 = false;
        }
        boolean z7 = z4 | z5;
        this.q = z7;
        if (z7 && z2 && (ynVar = this.r) != null) {
            float fB2 = b(x, y);
            boolean z8 = this.g;
            e eVar = (e) ynVar;
            j22 j22Var = eVar.b;
            TimePickerView timePickerView = eVar.a;
            eVar.e = true;
            int i3 = j22Var.e;
            int i4 = j22Var.d;
            if (j22Var.f == 10) {
                timePickerView.setHandRotation(eVar.d, false);
                AccessibilityManager accessibilityManager = (AccessibilityManager) ContextCompat.getSystemService(timePickerView.getContext(), AccessibilityManager.class);
                if (accessibilityManager == null || !accessibilityManager.isTouchExplorationEnabled()) {
                    eVar.e(12, true);
                }
            } else {
                int iRound = Math.round(fB2);
                if (!z8) {
                    j22Var.d(((iRound + 15) / 30) * 5);
                    eVar.c = j22Var.e * 6;
                }
                timePickerView.setHandRotation(eVar.c, z8);
            }
            eVar.e = false;
            eVar.f();
            if (j22Var.e != i3 || j22Var.d != i4) {
                timePickerView.performHapticFeedback(4);
            }
        }
        return true;
    }

    public void setAnimateOnTouchUp(boolean z) {
        this.d = z;
    }

    public void setCircleRadius(int i) {
        this.t = i;
        invalidate();
    }

    public void setCurrentLevel(int i) {
        this.u = i;
        invalidate();
    }

    public void setHandRotation(float f, boolean z) {
        ValueAnimator valueAnimator = this.c;
        if (valueAnimator != null) {
            valueAnimator.cancel();
        }
        if (!z) {
            setHandRotationInternal(f, false);
            return;
        }
        float f2 = this.p;
        if (Math.abs(f2 - f) > 180.0f) {
            if (f2 > 180.0f && f < 180.0f) {
                f += 360.0f;
            }
            if (f2 < 180.0f && f > 180.0f) {
                f2 += 360.0f;
            }
        }
        Pair pair = new Pair(Float.valueOf(f2), Float.valueOf(f));
        valueAnimator.setFloatValues(((Float) pair.first).floatValue(), ((Float) pair.second).floatValue());
        valueAnimator.setDuration(this.a);
        valueAnimator.setInterpolator(this.b);
        valueAnimator.addUpdateListener(new ValueAnimator.AnimatorUpdateListener() { // from class: com.google.android.material.timepicker.d
            @Override // android.animation.ValueAnimator.AnimatorUpdateListener
            public final void onAnimationUpdate(ValueAnimator valueAnimator2) {
                this.a.setHandRotationInternal(((Float) valueAnimator2.getAnimatedValue()).floatValue(), true);
            }
        });
        valueAnimator.addListener(new xn());
        valueAnimator.start();
    }

    public void setMultiLevel(boolean z) {
        if (this.i && !z) {
            this.u = 1;
        }
        this.i = z;
        invalidate();
    }

    public void setOnActionUpListener(yn ynVar) {
        this.r = ynVar;
    }

    public void setHandRotation(float f) {
        setHandRotation(f, false);
    }

    public ClockHandView(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, nf1.materialClockStyle);
    }

    public ClockHandView(Context context) {
        this(context, null);
    }
}
