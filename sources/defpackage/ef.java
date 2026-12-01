package defpackage;

import android.R;
import android.animation.TimeInterpolator;
import android.animation.ValueAnimator;
import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.Resources;
import android.content.res.TypedArray;
import android.graphics.Canvas;
import android.graphics.Paint;
import android.graphics.Path;
import android.graphics.PorterDuff;
import android.graphics.PorterDuffXfermode;
import android.graphics.Rect;
import android.graphics.RectF;
import android.graphics.Region;
import android.graphics.drawable.Drawable;
import android.graphics.drawable.RippleDrawable;
import android.os.Build;
import android.os.Parcelable;
import android.text.TextUtils;
import android.util.AttributeSet;
import android.util.Log;
import android.view.KeyEvent;
import android.view.MotionEvent;
import android.view.View;
import android.view.ViewConfiguration;
import android.view.ViewGroup;
import android.view.ViewOverlay;
import android.view.ViewParent;
import android.view.ViewTreeObserver;
import android.view.accessibility.AccessibilityManager;
import android.widget.SeekBar;
import androidx.appcompat.content.res.AppCompatResources;
import androidx.constraintlayout.core.widgets.analyzer.BasicMeasure;
import androidx.core.graphics.ColorUtils;
import androidx.core.graphics.drawable.DrawableCompat;
import androidx.core.view.ViewCompat;
import com.google.android.material.shape.MaterialShapeDrawable;
import com.google.android.material.shape.ShapeAppearanceModel;
import com.google.android.material.slider.LabelFormatter;
import java.math.BigDecimal;
import java.math.MathContext;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ef extends View {
    public static final int v0 = uh1.Widget_MaterialComponents_Slider;
    public static final int w0 = nf1.motionDurationMedium4;
    public static final int x0 = nf1.motionDurationShort3;
    public static final int y0 = nf1.motionEasingEmphasizedInterpolator;
    public static final int z0 = nf1.motionEasingEmphasizedAccelerateInterpolator;
    public int A;
    public int B;
    public int C;
    public int D;
    public int E;
    public int F;
    public int G;
    public int H;
    public int I;
    public int J;
    public int K;
    public int L;
    public final int M;
    public float N;
    public MotionEvent O;
    public LabelFormatter P;
    public boolean Q;
    public float R;
    public float S;
    public ArrayList T;
    public int U;
    public int V;
    public float W;
    public final Paint a;
    public float[] a0;
    public final Paint b;
    public boolean b0;
    public final Paint c;
    public int c0;
    public final Paint d;
    public int d0;
    public final Paint e;
    public int e0;
    public final Paint f;
    public boolean f0;
    public final Paint g;
    public boolean g0;
    public final bf h;
    public ColorStateList h0;
    public final AccessibilityManager i;
    public ColorStateList i0;
    public af j;
    public ColorStateList j0;
    public final int k;
    public ColorStateList k0;
    public final ArrayList l;
    public ColorStateList l0;
    public final ArrayList m;
    public final Path m0;
    public final ArrayList n;
    public final RectF n0;
    public boolean o;
    public final RectF o0;
    public ValueAnimator p;
    public final MaterialShapeDrawable p0;
    public ValueAnimator q;
    public Drawable q0;
    public final int r;
    public List r0;
    public final int s;
    public float s0;
    public final int t;
    public int t0;
    public final int u;
    public final ze u0;
    public final int v;
    public final int w;
    public final int x;
    public final int y;
    public final int z;

    /* JADX WARN: Illegal instructions before constructor call */
    /* JADX WARN: Type inference failed for: r0v5, types: [ze] */
    public ef(Context context, AttributeSet attributeSet, int i) {
        int i2 = v0;
        super(rx0.a(context, attributeSet, i, i2), attributeSet, i);
        this.l = new ArrayList();
        this.m = new ArrayList();
        this.n = new ArrayList();
        this.o = false;
        this.I = -1;
        this.J = -1;
        this.Q = false;
        this.T = new ArrayList();
        this.U = -1;
        this.V = -1;
        this.W = qf.HUE_RED;
        this.b0 = true;
        this.f0 = false;
        this.m0 = new Path();
        this.n0 = new RectF();
        this.o0 = new RectF();
        MaterialShapeDrawable materialShapeDrawable = new MaterialShapeDrawable();
        this.p0 = materialShapeDrawable;
        this.r0 = Collections.EMPTY_LIST;
        this.t0 = 0;
        this.u0 = new ViewTreeObserver.OnScrollChangedListener() { // from class: ze
            @Override // android.view.ViewTreeObserver.OnScrollChangedListener
            public final void onScrollChanged() {
                int i3 = ef.v0;
                this.a.v();
            }
        };
        Context context2 = getContext();
        this.a = new Paint();
        this.b = new Paint();
        Paint paint = new Paint(1);
        this.c = paint;
        Paint.Style style = Paint.Style.FILL;
        paint.setStyle(style);
        paint.setXfermode(new PorterDuffXfermode(PorterDuff.Mode.CLEAR));
        Paint paint2 = new Paint(1);
        this.d = paint2;
        paint2.setStyle(style);
        Paint paint3 = new Paint();
        this.e = paint3;
        Paint.Style style2 = Paint.Style.STROKE;
        paint3.setStyle(style2);
        Paint.Cap cap = Paint.Cap.ROUND;
        paint3.setStrokeCap(cap);
        Paint paint4 = new Paint();
        this.f = paint4;
        paint4.setStyle(style2);
        paint4.setStrokeCap(cap);
        Paint paint5 = new Paint();
        this.g = paint5;
        paint5.setStyle(style);
        paint5.setStrokeCap(cap);
        Resources resources = context2.getResources();
        this.z = resources.getDimensionPixelSize(ag1.mtrl_slider_widget_height);
        int dimensionPixelOffset = resources.getDimensionPixelOffset(ag1.mtrl_slider_track_side_padding);
        this.s = dimensionPixelOffset;
        this.D = dimensionPixelOffset;
        this.t = resources.getDimensionPixelSize(ag1.mtrl_slider_thumb_radius);
        this.u = resources.getDimensionPixelSize(ag1.mtrl_slider_track_height);
        int i3 = ag1.mtrl_slider_tick_radius;
        this.v = resources.getDimensionPixelSize(i3);
        this.w = resources.getDimensionPixelSize(i3);
        this.x = resources.getDimensionPixelSize(ag1.mtrl_slider_tick_min_spacing);
        this.M = resources.getDimensionPixelSize(ag1.mtrl_slider_label_padding);
        int[] iArr = di1.Slider;
        y12.a(context2, attributeSet, i, i2);
        y12.b(context2, attributeSet, iArr, i, i2, new int[0]);
        TypedArray typedArrayObtainStyledAttributes = context2.obtainStyledAttributes(attributeSet, iArr, i, i2);
        this.k = typedArrayObtainStyledAttributes.getResourceId(di1.Slider_labelStyle, uh1.Widget_MaterialComponents_Tooltip);
        this.R = typedArrayObtainStyledAttributes.getFloat(di1.Slider_android_valueFrom, qf.HUE_RED);
        this.S = typedArrayObtainStyledAttributes.getFloat(di1.Slider_android_valueTo, 1.0f);
        setValues(Float.valueOf(this.R));
        this.W = typedArrayObtainStyledAttributes.getFloat(di1.Slider_android_stepSize, qf.HUE_RED);
        this.y = (int) Math.ceil(typedArrayObtainStyledAttributes.getDimension(di1.Slider_minTouchTargetSize, (float) Math.ceil(vd2.c(getContext(), 48))));
        int i4 = di1.Slider_trackColor;
        boolean zHasValue = typedArrayObtainStyledAttributes.hasValue(i4);
        int i5 = zHasValue ? i4 : di1.Slider_trackColorInactive;
        i4 = zHasValue ? i4 : di1.Slider_trackColorActive;
        ColorStateList colorStateListB = nx0.b(context2, typedArrayObtainStyledAttributes, i5);
        setTrackInactiveTintList(colorStateListB == null ? AppCompatResources.getColorStateList(context2, uf1.material_slider_inactive_track_color) : colorStateListB);
        ColorStateList colorStateListB2 = nx0.b(context2, typedArrayObtainStyledAttributes, i4);
        setTrackActiveTintList(colorStateListB2 == null ? AppCompatResources.getColorStateList(context2, uf1.material_slider_active_track_color) : colorStateListB2);
        materialShapeDrawable.setFillColor(nx0.b(context2, typedArrayObtainStyledAttributes, di1.Slider_thumbColor));
        int i6 = di1.Slider_thumbStrokeColor;
        if (typedArrayObtainStyledAttributes.hasValue(i6)) {
            setThumbStrokeColor(nx0.b(context2, typedArrayObtainStyledAttributes, i6));
        }
        setThumbStrokeWidth(typedArrayObtainStyledAttributes.getDimension(di1.Slider_thumbStrokeWidth, qf.HUE_RED));
        ColorStateList colorStateListB3 = nx0.b(context2, typedArrayObtainStyledAttributes, di1.Slider_haloColor);
        setHaloTintList(colorStateListB3 == null ? AppCompatResources.getColorStateList(context2, uf1.material_slider_halo_color) : colorStateListB3);
        this.b0 = typedArrayObtainStyledAttributes.getBoolean(di1.Slider_tickVisible, true);
        int i7 = di1.Slider_tickColor;
        boolean zHasValue2 = typedArrayObtainStyledAttributes.hasValue(i7);
        int i8 = zHasValue2 ? i7 : di1.Slider_tickColorInactive;
        i7 = zHasValue2 ? i7 : di1.Slider_tickColorActive;
        ColorStateList colorStateListB4 = nx0.b(context2, typedArrayObtainStyledAttributes, i8);
        setTickInactiveTintList(colorStateListB4 == null ? AppCompatResources.getColorStateList(context2, uf1.material_slider_inactive_tick_marks_color) : colorStateListB4);
        ColorStateList colorStateListB5 = nx0.b(context2, typedArrayObtainStyledAttributes, i7);
        setTickActiveTintList(colorStateListB5 == null ? AppCompatResources.getColorStateList(context2, uf1.material_slider_active_tick_marks_color) : colorStateListB5);
        setThumbTrackGapSize(typedArrayObtainStyledAttributes.getDimensionPixelSize(di1.Slider_thumbTrackGapSize, 0));
        setTrackStopIndicatorSize(typedArrayObtainStyledAttributes.getDimensionPixelSize(di1.Slider_trackStopIndicatorSize, 0));
        setTrackInsideCornerSize(typedArrayObtainStyledAttributes.getDimensionPixelSize(di1.Slider_trackInsideCornerSize, 0));
        int dimensionPixelSize = typedArrayObtainStyledAttributes.getDimensionPixelSize(di1.Slider_thumbRadius, 0) * 2;
        int dimensionPixelSize2 = typedArrayObtainStyledAttributes.getDimensionPixelSize(di1.Slider_thumbWidth, dimensionPixelSize);
        int dimensionPixelSize3 = typedArrayObtainStyledAttributes.getDimensionPixelSize(di1.Slider_thumbHeight, dimensionPixelSize);
        setThumbWidth(dimensionPixelSize2);
        setThumbHeight(dimensionPixelSize3);
        setHaloRadius(typedArrayObtainStyledAttributes.getDimensionPixelSize(di1.Slider_haloRadius, 0));
        setThumbElevation(typedArrayObtainStyledAttributes.getDimension(di1.Slider_thumbElevation, qf.HUE_RED));
        setTrackHeight(typedArrayObtainStyledAttributes.getDimensionPixelSize(di1.Slider_trackHeight, 0));
        setTickActiveRadius(typedArrayObtainStyledAttributes.getDimensionPixelSize(di1.Slider_tickRadiusActive, this.K / 2));
        setTickInactiveRadius(typedArrayObtainStyledAttributes.getDimensionPixelSize(di1.Slider_tickRadiusInactive, this.K / 2));
        setLabelBehavior(typedArrayObtainStyledAttributes.getInt(di1.Slider_labelBehavior, 0));
        if (!typedArrayObtainStyledAttributes.getBoolean(di1.Slider_android_enabled, true)) {
            setEnabled(false);
        }
        typedArrayObtainStyledAttributes.recycle();
        setFocusable(true);
        setClickable(true);
        materialShapeDrawable.setShadowCompatibilityMode(2);
        this.r = ViewConfiguration.get(context2).getScaledTouchSlop();
        bf bfVar = new bf(this);
        this.h = bfVar;
        ViewCompat.setAccessibilityDelegate(this, bfVar);
        this.i = (AccessibilityManager) getContext().getSystemService("accessibility");
    }

    private void setValueForLabel(y32 y32Var, float f) {
        String strG = g(f);
        if (!TextUtils.equals(y32Var.y, strG)) {
            y32Var.y = strG;
            y32Var.B.e = true;
            y32Var.invalidateSelf();
        }
        int iP = (this.D + ((int) (p(f) * this.e0))) - (y32Var.getIntrinsicWidth() / 2);
        int iB = b() - ((this.F / 2) + this.M);
        y32Var.setBounds(iP, iB - y32Var.getIntrinsicHeight(), y32Var.getIntrinsicWidth() + iP, iB);
        Rect rect = new Rect(y32Var.getBounds());
        iy.c(vd2.d(this), this, rect);
        y32Var.setBounds(rect);
        ViewGroup viewGroupD = vd2.d(this);
        ((ViewOverlay) (viewGroupD == null ? null : new k11(viewGroupD)).b).add(y32Var);
    }

    private void setValuesInternal(ArrayList<Float> arrayList) {
        ViewGroup viewGroupD;
        int resourceId;
        if (arrayList.isEmpty()) {
            jj1.h("At least one value must be set");
            return;
        }
        Collections.sort(arrayList);
        if (this.T.size() == arrayList.size() && this.T.equals(arrayList)) {
            return;
        }
        this.T = arrayList;
        this.g0 = true;
        int i = 0;
        this.V = 0;
        u();
        ArrayList arrayList2 = this.l;
        if (arrayList2.size() > this.T.size()) {
            List<y32> listSubList = arrayList2.subList(this.T.size(), arrayList2.size());
            for (y32 y32Var : listSubList) {
                if (ViewCompat.isAttachedToWindow(this)) {
                    ViewGroup viewGroupD2 = vd2.d(this);
                    k11 k11Var = viewGroupD2 == null ? null : new k11(viewGroupD2);
                    if (k11Var != null) {
                        ((ViewOverlay) k11Var.b).remove(y32Var);
                        ViewGroup viewGroupD3 = vd2.d(this);
                        if (viewGroupD3 == null) {
                            y32Var.getClass();
                        } else {
                            viewGroupD3.removeOnLayoutChangeListener(y32Var.C);
                        }
                    }
                }
            }
            listSubList.clear();
        }
        while (arrayList2.size() < this.T.size()) {
            Context context = getContext();
            int i2 = this.k;
            y32 y32Var2 = new y32(context, i2);
            TypedArray typedArrayD = y12.d(y32Var2.z, null, di1.Tooltip, 0, i2, new int[0]);
            Context context2 = y32Var2.z;
            y32Var2.J = context2.getResources().getDimensionPixelSize(ag1.mtrl_tooltip_arrowSize);
            boolean z = typedArrayD.getBoolean(di1.Tooltip_showMarker, true);
            y32Var2.I = z;
            if (z) {
                y32Var2.setShapeAppearanceModel(y32Var2.getShapeAppearanceModel().toBuilder().setBottomEdge(y32Var2.i()).build());
            } else {
                y32Var2.J = 0;
            }
            CharSequence text = typedArrayD.getText(di1.Tooltip_android_text);
            boolean zEquals = TextUtils.equals(y32Var2.y, text);
            s12 s12Var = y32Var2.B;
            if (!zEquals) {
                y32Var2.y = text;
                s12Var.e = true;
                y32Var2.invalidateSelf();
            }
            int i3 = di1.Tooltip_android_textAppearance;
            k12 k12Var = (!typedArrayD.hasValue(i3) || (resourceId = typedArrayD.getResourceId(i3, 0)) == 0) ? null : new k12(context2, resourceId);
            if (k12Var != null) {
                int i4 = di1.Tooltip_android_textColor;
                if (typedArrayD.hasValue(i4)) {
                    k12Var.a = nx0.b(context2, typedArrayD, i4);
                }
            }
            s12Var.c(k12Var, context2);
            y32Var2.setFillColor(ColorStateList.valueOf(typedArrayD.getColor(di1.Tooltip_backgroundTint, ColorUtils.compositeColors(ColorUtils.setAlphaComponent(ix0.d(context2, nf1.colorOnBackground, y32.class.getCanonicalName()), 153), ColorUtils.setAlphaComponent(ix0.d(context2, R.attr.colorBackground, y32.class.getCanonicalName()), 229)))));
            y32Var2.setStrokeColor(ColorStateList.valueOf(ix0.d(context2, nf1.colorSurface, y32.class.getCanonicalName())));
            y32Var2.E = typedArrayD.getDimensionPixelSize(di1.Tooltip_android_padding, 0);
            y32Var2.F = typedArrayD.getDimensionPixelSize(di1.Tooltip_android_minWidth, 0);
            y32Var2.G = typedArrayD.getDimensionPixelSize(di1.Tooltip_android_minHeight, 0);
            y32Var2.H = typedArrayD.getDimensionPixelSize(di1.Tooltip_android_layout_margin, 0);
            typedArrayD.recycle();
            arrayList2.add(y32Var2);
            if (ViewCompat.isAttachedToWindow(this) && (viewGroupD = vd2.d(this)) != null) {
                int[] iArr = new int[2];
                viewGroupD.getLocationOnScreen(iArr);
                y32Var2.K = iArr[0];
                viewGroupD.getWindowVisibleDisplayFrame(y32Var2.D);
                viewGroupD.addOnLayoutChangeListener(y32Var2.C);
            }
        }
        int i5 = arrayList2.size() == 1 ? 0 : 1;
        int size = arrayList2.size();
        int i6 = 0;
        while (i6 < size) {
            Object obj = arrayList2.get(i6);
            i6++;
            ((y32) obj).setStrokeWidth(i5);
        }
        ArrayList arrayList3 = this.m;
        int size2 = arrayList3.size();
        while (i < size2) {
            Object obj2 = arrayList3.get(i);
            i++;
            if (obj2 != null) {
                ui2.a();
                return;
            }
            Iterator it = this.T.iterator();
            if (it.hasNext()) {
                ((Float) it.next()).getClass();
                throw null;
            }
        }
        postInvalidate();
    }

    public final float A(float f) {
        return (p(f) * this.e0) + this.D;
    }

    public final void a(Drawable drawable) {
        int intrinsicWidth = drawable.getIntrinsicWidth();
        int intrinsicHeight = drawable.getIntrinsicHeight();
        if (intrinsicWidth == -1 && intrinsicHeight == -1) {
            drawable.setBounds(0, 0, this.E, this.F);
        } else {
            float fMax = Math.max(this.E, this.F) / Math.max(intrinsicWidth, intrinsicHeight);
            drawable.setBounds(0, 0, (int) (intrinsicWidth * fMax), (int) (intrinsicHeight * fMax));
        }
    }

    public final int b() {
        int i = this.A / 2;
        int i2 = this.B;
        return i + ((i2 == 1 || i2 == 3) ? ((y32) this.l.get(0)).getIntrinsicHeight() : 0);
    }

    public final ValueAnimator c(boolean z) {
        int iC;
        TimeInterpolator timeInterpolatorV;
        float fFloatValue = z ? 0.0f : 1.0f;
        ValueAnimator valueAnimator = z ? this.q : this.p;
        if (valueAnimator != null && valueAnimator.isRunning()) {
            fFloatValue = ((Float) valueAnimator.getAnimatedValue()).floatValue();
            valueAnimator.cancel();
        }
        ValueAnimator valueAnimatorOfFloat = ValueAnimator.ofFloat(fFloatValue, z ? 1.0f : 0.0f);
        if (z) {
            iC = bw0.c(getContext(), w0, 83);
            timeInterpolatorV = b43.v(getContext(), y0, k7.DECELERATE_INTERPOLATOR);
        } else {
            iC = bw0.c(getContext(), x0, 117);
            timeInterpolatorV = b43.v(getContext(), z0, k7.FAST_OUT_LINEAR_IN_INTERPOLATOR);
        }
        valueAnimatorOfFloat.setDuration(iC);
        valueAnimatorOfFloat.setInterpolator(timeInterpolatorV);
        valueAnimatorOfFloat.addUpdateListener(new xe(this, (byte) 0));
        return valueAnimatorOfFloat;
    }

    public final void d(Canvas canvas, int i, int i2, float f, Drawable drawable) {
        canvas.save();
        canvas.translate((this.D + ((int) (p(f) * i))) - (drawable.getBounds().width() / 2.0f), i2 - (drawable.getBounds().height() / 2.0f));
        drawable.draw(canvas);
        canvas.restore();
    }

    @Override // android.view.View
    public boolean dispatchHoverEvent(MotionEvent motionEvent) {
        return this.h.d(motionEvent) || super.dispatchHoverEvent(motionEvent);
    }

    @Override // android.view.View
    public final void drawableStateChanged() {
        super.drawableStateChanged();
        this.a.setColor(i(this.l0));
        this.b.setColor(i(this.k0));
        this.e.setColor(i(this.j0));
        this.f.setColor(i(this.i0));
        this.g.setColor(i(this.k0));
        ArrayList arrayList = this.l;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            y32 y32Var = (y32) obj;
            if (y32Var.isStateful()) {
                y32Var.setState(getDrawableState());
            }
        }
        MaterialShapeDrawable materialShapeDrawable = this.p0;
        if (materialShapeDrawable.isStateful()) {
            materialShapeDrawable.setState(getDrawableState());
        }
        int i2 = i(this.h0);
        Paint paint = this.d;
        paint.setColor(i2);
        paint.setAlpha(63);
    }

    public final void e() {
        if (!this.o) {
            this.o = true;
            ValueAnimator valueAnimatorC = c(true);
            this.p = valueAnimatorC;
            this.q = null;
            valueAnimatorC.start();
        }
        ArrayList arrayList = this.l;
        Iterator it = arrayList.iterator();
        for (int i = 0; i < this.T.size() && it.hasNext(); i++) {
            if (i != this.V) {
                setValueForLabel((y32) it.next(), ((Float) this.T.get(i)).floatValue());
            }
        }
        if (!it.hasNext()) {
            throw new IllegalStateException(String.format("Not enough labels(%d) to display all the values(%d)", Integer.valueOf(arrayList.size()), Integer.valueOf(this.T.size())));
        }
        setValueForLabel((y32) it.next(), ((Float) this.T.get(this.V)).floatValue());
    }

    public final void f() {
        if (this.o) {
            this.o = false;
            ValueAnimator valueAnimatorC = c(false);
            this.q = valueAnimatorC;
            this.p = null;
            valueAnimatorC.addListener(new kw0(this, (byte) 2));
            this.q.start();
        }
    }

    public final String g(float f) {
        if (hasLabelFormatter()) {
            return this.P.getFormattedValue(f);
        }
        return String.format(((float) ((int) f)) == f ? "%.0f" : "%.2f", Float.valueOf(f));
    }

    @Override // android.view.View
    public CharSequence getAccessibilityClassName() {
        return SeekBar.class.getName();
    }

    public final int getAccessibilityFocusedVirtualViewId() {
        return this.h.h;
    }

    public float getMinSeparation() {
        return qf.HUE_RED;
    }

    public int getThumbRadius() {
        return this.E / 2;
    }

    public float getValueFrom() {
        return this.R;
    }

    public float getValueTo() {
        return this.S;
    }

    public List<Float> getValues() {
        return new ArrayList(this.T);
    }

    public final float[] h() {
        float fFloatValue = ((Float) this.T.get(0)).floatValue();
        ArrayList arrayList = this.T;
        float fFloatValue2 = ((Float) arrayList.get(arrayList.size() - 1)).floatValue();
        if (this.T.size() == 1) {
            fFloatValue = this.R;
        }
        float fP = p(fFloatValue);
        float fP2 = p(fFloatValue2);
        return l() ? new float[]{fP2, fP} : new float[]{fP, fP2};
    }

    public boolean hasLabelFormatter() {
        return this.P != null;
    }

    public final int i(ColorStateList colorStateList) {
        return colorStateList.getColorForState(getDrawableState(), colorStateList.getDefaultColor());
    }

    public final boolean j(double d) {
        double dDoubleValue = new BigDecimal(Double.toString(d)).divide(new BigDecimal(Float.toString(this.W)), MathContext.DECIMAL64).doubleValue();
        return Math.abs(((double) Math.round(dDoubleValue)) - dDoubleValue) < 1.0E-4d;
    }

    public final boolean k(MotionEvent motionEvent) {
        if (motionEvent.getToolType(0) != 3) {
            for (ViewParent parent = getParent(); parent instanceof ViewGroup; parent = parent.getParent()) {
                ViewGroup viewGroup = (ViewGroup) parent;
                if ((viewGroup.canScrollVertically(1) || viewGroup.canScrollVertically(-1)) && viewGroup.shouldDelayChildPressedState()) {
                    return true;
                }
            }
        }
        return false;
    }

    public final boolean l() {
        return ViewCompat.getLayoutDirection(this) == 1;
    }

    public final void m() {
        if (this.W <= qf.HUE_RED) {
            return;
        }
        y();
        int iMin = Math.min((int) (((this.S - this.R) / this.W) + 1.0f), (this.e0 / this.x) + 1);
        float[] fArr = this.a0;
        if (fArr == null || fArr.length != iMin * 2) {
            this.a0 = new float[iMin * 2];
        }
        float f = this.e0 / (iMin - 1);
        for (int i = 0; i < iMin * 2; i += 2) {
            float[] fArr2 = this.a0;
            fArr2[i] = ((i / 2.0f) * f) + this.D;
            fArr2[i + 1] = b();
        }
    }

    public final boolean n(int i) {
        int i2 = this.V;
        long j = ((long) i2) + ((long) i);
        long size = this.T.size() - 1;
        if (j < 0) {
            j = 0;
        } else if (j > size) {
            j = size;
        }
        int i3 = (int) j;
        this.V = i3;
        if (i3 == i2) {
            return false;
        }
        if (this.U != -1) {
            this.U = i3;
        }
        u();
        postInvalidate();
        return true;
    }

    public final void o(int i) {
        if (l()) {
            i = i == Integer.MIN_VALUE ? Integer.MAX_VALUE : -i;
        }
        n(i);
    }

    @Override // android.view.View
    public final void onAttachedToWindow() {
        super.onAttachedToWindow();
        getViewTreeObserver().addOnScrollChangedListener(this.u0);
        ArrayList arrayList = this.l;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            y32 y32Var = (y32) obj;
            ViewGroup viewGroupD = vd2.d(this);
            if (viewGroupD == null) {
                y32Var.getClass();
            } else {
                y32Var.getClass();
                int[] iArr = new int[2];
                viewGroupD.getLocationOnScreen(iArr);
                y32Var.K = iArr[0];
                viewGroupD.getWindowVisibleDisplayFrame(y32Var.D);
                viewGroupD.addOnLayoutChangeListener(y32Var.C);
            }
        }
    }

    @Override // android.view.View
    public final void onDetachedFromWindow() {
        af afVar = this.j;
        if (afVar != null) {
            removeCallbacks(afVar);
        }
        int i = 0;
        this.o = false;
        ArrayList arrayList = this.l;
        int size = arrayList.size();
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            y32 y32Var = (y32) obj;
            ViewGroup viewGroupD = vd2.d(this);
            k11 k11Var = viewGroupD == null ? null : new k11(viewGroupD);
            if (k11Var != null) {
                ((ViewOverlay) k11Var.b).remove(y32Var);
                ViewGroup viewGroupD2 = vd2.d(this);
                if (viewGroupD2 == null) {
                    y32Var.getClass();
                } else {
                    viewGroupD2.removeOnLayoutChangeListener(y32Var.C);
                }
            }
        }
        getViewTreeObserver().removeOnScrollChangedListener(this.u0);
        super.onDetachedFromWindow();
    }

    /* JADX WARN: Code duplicated, block: B:117:0x0189 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:59:0x017a  */
    @Override // android.view.View
    public final void onDraw(Canvas canvas) {
        int i;
        float f;
        ef efVar = this;
        Canvas canvas2 = canvas;
        if (efVar.g0) {
            efVar.y();
            efVar.m();
        }
        super.onDraw(canvas);
        int iB = efVar.b();
        int i2 = 0;
        float fFloatValue = ((Float) efVar.T.get(0)).floatValue();
        ArrayList arrayList = efVar.T;
        float fFloatValue2 = ((Float) arrayList.get(arrayList.size() - 1)).floatValue();
        float f2 = efVar.S;
        RectF rectF = efVar.n0;
        float f3 = 2.0f;
        if (fFloatValue2 < f2 || (efVar.T.size() > 1 && fFloatValue > efVar.R)) {
            int i3 = efVar.e0;
            float[] fArrH = efVar.h();
            int i4 = efVar.D;
            float f4 = i3;
            float f5 = (fArrH[1] * f4) + i4;
            float f6 = i4 + i3;
            Paint paint = efVar.a;
            if (f5 < f6) {
                int i5 = efVar.H;
                if (i5 > 0) {
                    float f7 = f5 + i5;
                    float f8 = iB;
                    float f9 = efVar.C / 2.0f;
                    rectF.set(f7, f8 - f9, i4 + i3 + f9, f9 + f8);
                    efVar.w(canvas2, paint, rectF, cf.RIGHT);
                } else {
                    paint.setStyle(Paint.Style.STROKE);
                    paint.setStrokeCap(Paint.Cap.ROUND);
                    float f10 = iB;
                    canvas2.drawLine(f5, f10, efVar.D + i3, f10, paint);
                }
            }
            int i6 = efVar.D;
            float f11 = i6;
            float f12 = (fArrH[0] * f4) + f11;
            if (f12 > f11) {
                int i7 = efVar.H;
                if (i7 > 0) {
                    float f13 = efVar.C / f3;
                    float f14 = iB;
                    rectF.set(i6 - f13, f14 - f13, f12 - i7, f13 + f14);
                    efVar.w(canvas2, paint, rectF, cf.LEFT);
                } else {
                    paint.setStyle(Paint.Style.STROKE);
                    paint.setStrokeCap(Paint.Cap.ROUND);
                    float f15 = iB;
                    canvas2.drawLine(efVar.D, f15, f12, f15, paint);
                }
            }
        } else {
            f3 = 2.0f;
        }
        if (fFloatValue2 > efVar.R) {
            int i8 = efVar.e0;
            float[] fArrH2 = efVar.h();
            float f16 = efVar.D;
            float f17 = i8;
            float fA = (fArrH2[1] * f17) + f16;
            float fA2 = (fArrH2[0] * f17) + f16;
            int i9 = efVar.H;
            Paint paint2 = efVar.b;
            if (i9 > 0) {
                cf cfVar = cf.NONE;
                if (efVar.T.size() == 1) {
                    cfVar = efVar.l() ? cf.RIGHT : cf.LEFT;
                }
                for (int i10 = 0; i10 < efVar.T.size(); i10++) {
                    if (efVar.T.size() > 1) {
                        if (i10 > 0) {
                            fA2 = efVar.A(((Float) efVar.T.get(i10 - 1)).floatValue());
                        }
                        fA = efVar.A(((Float) efVar.T.get(i10)).floatValue());
                        if (efVar.l()) {
                            fA = fA2;
                            fA2 = fA;
                        }
                    }
                    int i11 = ye.a[cfVar.ordinal()];
                    if (i11 != 1) {
                        if (i11 == 2) {
                            fA2 -= efVar.C / f3;
                            f = efVar.H;
                        } else if (i11 == 3) {
                            fA2 += efVar.H;
                            fA = (efVar.C / f3) + fA;
                        }
                        if (fA2 >= fA) {
                            float f18 = iB;
                            float f19 = efVar.C / f3;
                            rectF.set(fA2, f18 - f19, fA, f19 + f18);
                            efVar.w(canvas2, paint2, rectF, cfVar);
                        }
                    } else {
                        f = efVar.H;
                        fA2 += f;
                    }
                    fA -= f;
                    if (fA2 >= fA) {
                        float f110 = iB;
                        float f111 = efVar.C / f3;
                        rectF.set(fA2, f110 - f111, fA, f111 + f110);
                        efVar.w(canvas2, paint2, rectF, cfVar);
                    }
                }
            } else {
                paint2.setStyle(Paint.Style.STROKE);
                paint2.setStrokeCap(Paint.Cap.ROUND);
                float f20 = iB;
                canvas2.drawLine(fA2, f20, fA, f20, paint2);
            }
        }
        if (efVar.b0 && efVar.W > qf.HUE_RED) {
            float[] fArrH3 = efVar.h();
            int iCeil = (int) Math.ceil(((efVar.a0.length / f3) - 1.0f) * fArrH3[0]);
            int iFloor = (int) Math.floor(((efVar.a0.length / f3) - 1.0f) * fArrH3[1]);
            Paint paint3 = efVar.e;
            if (iCeil > 0) {
                canvas2.drawPoints(efVar.a0, 0, iCeil * 2, paint3);
            }
            if (iCeil <= iFloor) {
                canvas2.drawPoints(efVar.a0, iCeil * 2, ((iFloor - iCeil) + 1) * 2, efVar.f);
            }
            int i12 = (iFloor + 1) * 2;
            float[] fArr = efVar.a0;
            if (i12 < fArr.length) {
                canvas2.drawPoints(fArr, i12, fArr.length - i12, paint3);
            }
        }
        if (efVar.K > 0) {
            int size = efVar.T.size();
            Paint paint4 = efVar.g;
            if (size >= 1) {
                ArrayList arrayList2 = efVar.T;
                float fFloatValue3 = ((Float) arrayList2.get(arrayList2.size() - 1)).floatValue();
                float f21 = efVar.S;
                if (fFloatValue3 < f21) {
                    canvas2.drawPoint(efVar.A(f21), iB, paint4);
                }
            }
            if (efVar.T.size() > 1) {
                float fFloatValue4 = ((Float) efVar.T.get(0)).floatValue();
                float f22 = efVar.R;
                if (fFloatValue4 > f22) {
                    canvas2.drawPoint(efVar.A(f22), iB, paint4);
                }
            }
        }
        if ((efVar.Q || efVar.isFocused()) && efVar.isEnabled()) {
            int i13 = efVar.e0;
            if (!(efVar.getBackground() instanceof RippleDrawable)) {
                int iP = (int) ((efVar.p(((Float) efVar.T.get(efVar.V)).floatValue()) * i13) + efVar.D);
                if (Build.VERSION.SDK_INT < 28) {
                    int i14 = efVar.G;
                    canvas2.clipRect(iP - i14, iB - i14, iP + i14, i14 + iB, Region.Op.UNION);
                }
                canvas2.drawCircle(iP, iB, efVar.G, efVar.d);
            }
        }
        efVar.v();
        int i15 = efVar.e0;
        while (i2 < efVar.T.size()) {
            float fFloatValue5 = ((Float) efVar.T.get(i2)).floatValue();
            Drawable drawable = efVar.q0;
            if (drawable != null) {
                i = iB;
                efVar.d(canvas2, i15, i, fFloatValue5, drawable);
            } else {
                i = iB;
                if (i2 < efVar.r0.size()) {
                    efVar.d(canvas, i15, i, fFloatValue5, (Drawable) efVar.r0.get(i2));
                } else {
                    if (!efVar.isEnabled()) {
                        canvas.drawCircle((efVar.p(fFloatValue5) * i15) + efVar.D, i, efVar.getThumbRadius(), efVar.c);
                    }
                    efVar.d(canvas, i15, i, fFloatValue5, efVar.p0);
                }
            }
            i2++;
            efVar = this;
            canvas2 = canvas;
            iB = i;
        }
    }

    @Override // android.view.View
    public final void onFocusChanged(boolean z, int i, Rect rect) {
        super.onFocusChanged(z, i, rect);
        bf bfVar = this.h;
        if (!z) {
            this.U = -1;
            bfVar.a(this.V);
            return;
        }
        if (i == 1) {
            n(Integer.MAX_VALUE);
        } else if (i == 2) {
            n(Integer.MIN_VALUE);
        } else if (i == 17) {
            o(Integer.MAX_VALUE);
        } else if (i == 66) {
            o(Integer.MIN_VALUE);
        }
        bfVar.n(this.V);
    }

    /* JADX WARN: Code duplicated, block: B:21:0x0047  */
    /* JADX WARN: Code duplicated, block: B:22:0x004d  */
    @Override // android.view.View, android.view.KeyEvent.Callback
    public boolean onKeyDown(int i, KeyEvent keyEvent) {
        if (!isEnabled()) {
            return super.onKeyDown(i, keyEvent);
        }
        if (this.T.size() == 1) {
            this.U = 0;
        }
        Float fValueOf = null;
        Boolean boolValueOf = null;
        if (this.U == -1) {
            if (i != 61) {
                if (i == 66) {
                    this.U = this.V;
                    postInvalidate();
                    boolValueOf = Boolean.TRUE;
                } else if (i == 81) {
                    n(1);
                    boolValueOf = Boolean.TRUE;
                } else if (i == 69) {
                    n(-1);
                    boolValueOf = Boolean.TRUE;
                } else if (i != 70) {
                    switch (i) {
                        case 21:
                            o(-1);
                            boolValueOf = Boolean.TRUE;
                            break;
                        case 22:
                            o(1);
                            boolValueOf = Boolean.TRUE;
                            break;
                        case 23:
                            this.U = this.V;
                            postInvalidate();
                            boolValueOf = Boolean.TRUE;
                            break;
                    }
                } else {
                    n(1);
                    boolValueOf = Boolean.TRUE;
                }
            } else if (keyEvent.hasNoModifiers()) {
                boolValueOf = Boolean.valueOf(n(1));
            } else {
                boolValueOf = keyEvent.isShiftPressed() ? Boolean.valueOf(n(-1)) : Boolean.FALSE;
            }
            return boolValueOf != null ? boolValueOf.booleanValue() : super.onKeyDown(i, keyEvent);
        }
        boolean zIsLongPress = this.f0 | keyEvent.isLongPress();
        this.f0 = zIsLongPress;
        float fRound = this.W;
        if (zIsLongPress) {
            if (fRound == qf.HUE_RED) {
                fRound = 1.0f;
            }
            float f = (this.S - this.R) / fRound;
            if (f > 20.0f) {
                fRound *= Math.round(f / 20.0f);
            }
        } else if (fRound == qf.HUE_RED) {
            fRound = 1.0f;
        }
        if (i == 21) {
            if (!l()) {
                fRound = -fRound;
            }
            fValueOf = Float.valueOf(fRound);
        } else if (i == 22) {
            if (l()) {
                fRound = -fRound;
            }
            fValueOf = Float.valueOf(fRound);
        } else if (i == 69) {
            fValueOf = Float.valueOf(-fRound);
        } else if (i == 70 || i == 81) {
            fValueOf = Float.valueOf(fRound);
        }
        if (fValueOf != null) {
            if (r(this.U, fValueOf.floatValue() + ((Float) this.T.get(this.U)).floatValue())) {
                u();
                postInvalidate();
            }
            return true;
        }
        if (i != 23) {
            if (i == 61) {
                if (keyEvent.hasNoModifiers()) {
                    return n(1);
                }
                if (keyEvent.isShiftPressed()) {
                    return n(-1);
                }
                return false;
            }
            if (i != 66) {
                return super.onKeyDown(i, keyEvent);
            }
        }
        this.U = -1;
        postInvalidate();
        return true;
    }

    @Override // android.view.View, android.view.KeyEvent.Callback
    public boolean onKeyUp(int i, KeyEvent keyEvent) {
        this.f0 = false;
        return super.onKeyUp(i, keyEvent);
    }

    @Override // android.view.View
    public final void onMeasure(int i, int i2) {
        int i3 = this.A;
        int i4 = this.B;
        super.onMeasure(i, View.MeasureSpec.makeMeasureSpec(i3 + ((i4 == 1 || i4 == 3) ? ((y32) this.l.get(0)).getIntrinsicHeight() : 0), BasicMeasure.EXACTLY));
    }

    @Override // android.view.View
    public final void onRestoreInstanceState(Parcelable parcelable) {
        df dfVar = (df) parcelable;
        super.onRestoreInstanceState(dfVar.getSuperState());
        this.R = dfVar.a;
        this.S = dfVar.b;
        setValuesInternal(dfVar.c);
        this.W = dfVar.d;
        if (dfVar.e) {
            requestFocus();
        }
    }

    @Override // android.view.View
    public final Parcelable onSaveInstanceState() {
        df dfVar = new df(super.onSaveInstanceState());
        dfVar.a = this.R;
        dfVar.b = this.S;
        dfVar.c = new ArrayList(this.T);
        dfVar.d = this.W;
        dfVar.e = hasFocus();
        return dfVar;
    }

    @Override // android.view.View
    public final void onSizeChanged(int i, int i2, int i3, int i4) {
        this.e0 = Math.max(i - (this.D * 2), 0);
        m();
        u();
    }

    /* JADX WARN: Code duplicated, block: B:25:0x006f  */
    /* JADX WARN: Code duplicated, block: B:38:0x00b0  */
    /* JADX WARN: Code duplicated, block: B:48:0x00d9  */
    @Override // android.view.View
    public boolean onTouchEvent(MotionEvent motionEvent) {
        MotionEvent motionEvent2;
        Iterator it;
        int i;
        float f;
        if (isEnabled()) {
            float x = motionEvent.getX();
            float f2 = (x - this.D) / this.e0;
            this.s0 = f2;
            float fMax = Math.max(qf.HUE_RED, f2);
            this.s0 = fMax;
            this.s0 = Math.min(1.0f, fMax);
            int actionMasked = motionEvent.getActionMasked();
            if (actionMasked != 0) {
                int i2 = this.r;
                if (actionMasked == 1) {
                    this.Q = false;
                    motionEvent2 = this.O;
                    if (motionEvent2 != null && motionEvent2.getActionMasked() == 0) {
                        f = i2;
                        if (Math.abs(this.O.getX() - motionEvent.getX()) <= f && Math.abs(this.O.getY() - motionEvent.getY()) <= f && pickActiveThumb()) {
                            q();
                        }
                    }
                    if (this.U != -1) {
                        s();
                        u();
                        if (this.H > 0 && (i = this.I) != -1 && this.J != -1) {
                            setThumbWidth(i);
                            setThumbTrackGapSize(this.J);
                        }
                        this.U = -1;
                        it = this.n.iterator();
                        if (it.hasNext()) {
                            it.next().getClass();
                            ui2.a();
                            return false;
                        }
                    }
                    invalidate();
                } else if (actionMasked == 2) {
                    if (!this.Q) {
                        if (!k(motionEvent) || Math.abs(x - this.N) >= i2) {
                            getParent().requestDisallowInterceptTouchEvent(true);
                            q();
                        }
                    }
                    if (pickActiveThumb()) {
                        this.Q = true;
                        s();
                        u();
                        invalidate();
                    }
                } else if (actionMasked == 3) {
                    this.Q = false;
                    motionEvent2 = this.O;
                    if (motionEvent2 != null) {
                        f = i2;
                        if (Math.abs(this.O.getX() - motionEvent.getX()) <= f) {
                            q();
                        }
                    }
                    if (this.U != -1) {
                        s();
                        u();
                        if (this.H > 0) {
                            setThumbWidth(i);
                            setThumbTrackGapSize(this.J);
                        }
                        this.U = -1;
                        it = this.n.iterator();
                        if (it.hasNext()) {
                            it.next().getClass();
                            ui2.a();
                            return false;
                        }
                    }
                    invalidate();
                }
            } else {
                this.N = x;
                if (!k(motionEvent)) {
                    getParent().requestDisallowInterceptTouchEvent(true);
                    if (pickActiveThumb()) {
                        requestFocus();
                        this.Q = true;
                        s();
                        u();
                        int i3 = this.H;
                        if (i3 > 0) {
                            int i4 = this.E;
                            this.I = i4;
                            this.J = i3;
                            int iRound = Math.round(i4 * 0.5f);
                            int i5 = this.E - iRound;
                            setThumbWidth(iRound);
                            setThumbTrackGapSize(this.H - (i5 / 2));
                        }
                        invalidate();
                        q();
                    }
                }
            }
            setPressed(this.Q);
            this.O = MotionEvent.obtain(motionEvent);
            return true;
        }
        return false;
    }

    @Override // android.view.View
    public final void onVisibilityChanged(View view, int i) {
        super.onVisibilityChanged(view, i);
        if (i != 0) {
            ViewGroup viewGroupD = vd2.d(this);
            k11 k11Var = viewGroupD == null ? null : new k11(viewGroupD);
            if (k11Var == null) {
                return;
            }
            ArrayList arrayList = this.l;
            int size = arrayList.size();
            int i2 = 0;
            while (i2 < size) {
                Object obj = arrayList.get(i2);
                i2++;
                ((ViewOverlay) k11Var.b).remove((y32) obj);
            }
        }
    }

    public final float p(float f) {
        float f2 = this.R;
        float f3 = (f - f2) / (this.S - f2);
        return l() ? 1.0f - f3 : f3;
    }

    public boolean pickActiveThumb() {
        if (this.U != -1) {
            return true;
        }
        float f = this.s0;
        if (l()) {
            f = 1.0f - f;
        }
        float f2 = this.S;
        float f3 = this.R;
        float fG = b2.g(f2, f3, f, f3);
        float fA = A(fG);
        this.U = 0;
        float fAbs = Math.abs(((Float) this.T.get(0)).floatValue() - fG);
        for (int i = 1; i < this.T.size(); i++) {
            float fAbs2 = Math.abs(((Float) this.T.get(i)).floatValue() - fG);
            float fA2 = A(((Float) this.T.get(i)).floatValue());
            if (Float.compare(fAbs2, fAbs) > 0) {
                break;
            }
            boolean z = !l() ? fA2 - fA >= qf.HUE_RED : fA2 - fA <= qf.HUE_RED;
            if (Float.compare(fAbs2, fAbs) < 0) {
                this.U = i;
            } else {
                if (Float.compare(fAbs2, fAbs) != 0) {
                    continue;
                } else {
                    if (Math.abs(fA2 - fA) < this.r) {
                        this.U = -1;
                        return false;
                    }
                    if (z) {
                        this.U = i;
                    }
                }
            }
            fAbs = fAbs2;
        }
        return this.U != -1;
    }

    public final void q() {
        Iterator it = this.n.iterator();
        if (it.hasNext()) {
            it.next().getClass();
            ui2.a();
        }
    }

    public final boolean r(int i, float f) {
        this.V = i;
        if (Math.abs(f - ((Float) this.T.get(i)).floatValue()) < 1.0E-4d) {
            return false;
        }
        float minSeparation = getMinSeparation();
        if (this.t0 == 0) {
            if (minSeparation == qf.HUE_RED) {
                minSeparation = 0.0f;
            } else {
                float f2 = (minSeparation - this.D) / this.e0;
                float f3 = this.R;
                minSeparation = b2.g(f3, this.S, f2, f3);
            }
        }
        if (l()) {
            minSeparation = -minSeparation;
        }
        int i2 = i + 1;
        int i3 = i - 1;
        this.T.set(i, Float.valueOf(y23.h(f, i3 < 0 ? this.R : minSeparation + ((Float) this.T.get(i3)).floatValue(), i2 >= this.T.size() ? this.S : ((Float) this.T.get(i2)).floatValue() - minSeparation)));
        Iterator it = this.m.iterator();
        if (it.hasNext()) {
            if (it.next() != null) {
                ui2.a();
                return false;
            }
            ((Float) this.T.get(i)).getClass();
            throw null;
        }
        AccessibilityManager accessibilityManager = this.i;
        if (accessibilityManager != null && accessibilityManager.isEnabled()) {
            Runnable runnable = this.j;
            if (runnable == null) {
                this.j = new af(this);
            } else {
                removeCallbacks(runnable);
            }
            af afVar = this.j;
            afVar.b = i;
            postDelayed(afVar, 200L);
        }
        return true;
    }

    public final void s() {
        double dRound;
        float f = this.s0;
        float f2 = this.W;
        if (f2 > qf.HUE_RED) {
            int i = (int) ((this.S - this.R) / f2);
            dRound = ((double) Math.round(f * i)) / ((double) i);
        } else {
            dRound = f;
        }
        if (l()) {
            dRound = 1.0d - dRound;
        }
        float f3 = this.S;
        float f4 = this.R;
        r(this.U, (float) ((dRound * ((double) (f3 - f4))) + ((double) f4)));
    }

    public void setActiveThumbIndex(int i) {
        this.U = i;
    }

    public void setCustomThumbDrawable(Drawable drawable) {
        Drawable drawableNewDrawable = drawable.mutate().getConstantState().newDrawable();
        a(drawableNewDrawable);
        this.q0 = drawableNewDrawable;
        this.r0.clear();
        postInvalidate();
    }

    public void setCustomThumbDrawablesForValues(Drawable... drawableArr) {
        this.q0 = null;
        this.r0 = new ArrayList();
        for (Drawable drawable : drawableArr) {
            List list = this.r0;
            Drawable drawableNewDrawable = drawable.mutate().getConstantState().newDrawable();
            a(drawableNewDrawable);
            list.add(drawableNewDrawable);
        }
        postInvalidate();
    }

    @Override // android.view.View
    public void setEnabled(boolean z) {
        super.setEnabled(z);
        setLayerType(z ? 0 : 2, null);
    }

    public void setFocusedThumbIndex(int i) {
        if (i < 0 || i >= this.T.size()) {
            jj1.h("index out of range");
            return;
        }
        this.V = i;
        this.h.n(i);
        postInvalidate();
    }

    public void setHaloRadius(int i) {
        if (i == this.G) {
            return;
        }
        this.G = i;
        Drawable background = getBackground();
        if ((getBackground() instanceof RippleDrawable) && (background instanceof RippleDrawable)) {
            ((RippleDrawable) background).setRadius(this.G);
        } else {
            postInvalidate();
        }
    }

    public void setHaloRadiusResource(int i) {
        setHaloRadius(getResources().getDimensionPixelSize(i));
    }

    public void setHaloTintList(ColorStateList colorStateList) {
        if (colorStateList.equals(this.h0)) {
            return;
        }
        this.h0 = colorStateList;
        Drawable background = getBackground();
        if ((getBackground() instanceof RippleDrawable) && (background instanceof RippleDrawable)) {
            ((RippleDrawable) background).setColor(colorStateList);
            return;
        }
        int i = i(colorStateList);
        Paint paint = this.d;
        paint.setColor(i);
        paint.setAlpha(63);
        invalidate();
    }

    public void setLabelBehavior(int i) {
        if (this.B != i) {
            this.B = i;
            requestLayout();
        }
    }

    public void setLabelFormatter(LabelFormatter labelFormatter) {
        this.P = labelFormatter;
    }

    public void setSeparationUnit(int i) {
        this.t0 = i;
        this.g0 = true;
        postInvalidate();
    }

    public void setStepSize(float f) {
        if (f >= qf.HUE_RED) {
            if (this.W != f) {
                this.W = f;
                this.g0 = true;
                postInvalidate();
                return;
            }
            return;
        }
        throw new IllegalArgumentException("The stepSize(" + f + ") must be 0, or a factor of the valueFrom(" + this.R + ")-valueTo(" + this.S + ") range");
    }

    public void setThumbElevation(float f) {
        this.p0.setElevation(f);
    }

    public void setThumbElevationResource(int i) {
        setThumbElevation(getResources().getDimension(i));
    }

    public void setThumbHeight(int i) {
        if (i == this.F) {
            return;
        }
        this.F = i;
        this.p0.setBounds(0, 0, this.E, i);
        Drawable drawable = this.q0;
        if (drawable != null) {
            a(drawable);
        }
        Iterator it = this.r0.iterator();
        while (it.hasNext()) {
            a((Drawable) it.next());
        }
        x();
    }

    public void setThumbHeightResource(int i) {
        setThumbHeight(getResources().getDimensionPixelSize(i));
    }

    public void setThumbRadius(int i) {
        int i2 = i * 2;
        setThumbWidth(i2);
        setThumbHeight(i2);
    }

    public void setThumbRadiusResource(int i) {
        setThumbRadius(getResources().getDimensionPixelSize(i));
    }

    public void setThumbStrokeColor(ColorStateList colorStateList) {
        this.p0.setStrokeColor(colorStateList);
        postInvalidate();
    }

    public void setThumbStrokeColorResource(int i) {
        if (i != 0) {
            setThumbStrokeColor(AppCompatResources.getColorStateList(getContext(), i));
        }
    }

    public void setThumbStrokeWidth(float f) {
        this.p0.setStrokeWidth(f);
        postInvalidate();
    }

    public void setThumbStrokeWidthResource(int i) {
        if (i != 0) {
            setThumbStrokeWidth(getResources().getDimension(i));
        }
    }

    public void setThumbTintList(ColorStateList colorStateList) {
        MaterialShapeDrawable materialShapeDrawable = this.p0;
        if (colorStateList.equals(materialShapeDrawable.getFillColor())) {
            return;
        }
        materialShapeDrawable.setFillColor(colorStateList);
        invalidate();
    }

    public void setThumbTrackGapSize(int i) {
        if (this.H == i) {
            return;
        }
        this.H = i;
        invalidate();
    }

    public void setThumbWidth(int i) {
        if (i == this.E) {
            return;
        }
        this.E = i;
        ShapeAppearanceModel shapeAppearanceModelBuild = ShapeAppearanceModel.builder().setAllCorners(0, this.E / 2.0f).build();
        MaterialShapeDrawable materialShapeDrawable = this.p0;
        materialShapeDrawable.setShapeAppearanceModel(shapeAppearanceModelBuild);
        materialShapeDrawable.setBounds(0, 0, this.E, this.F);
        Drawable drawable = this.q0;
        if (drawable != null) {
            a(drawable);
        }
        Iterator it = this.r0.iterator();
        while (it.hasNext()) {
            a((Drawable) it.next());
        }
        x();
    }

    public void setThumbWidthResource(int i) {
        setThumbWidth(getResources().getDimensionPixelSize(i));
    }

    public void setTickActiveRadius(int i) {
        if (this.c0 != i) {
            this.c0 = i;
            this.f.setStrokeWidth(i * 2);
            x();
        }
    }

    public void setTickActiveTintList(ColorStateList colorStateList) {
        if (colorStateList.equals(this.i0)) {
            return;
        }
        this.i0 = colorStateList;
        this.f.setColor(i(colorStateList));
        invalidate();
    }

    public void setTickInactiveRadius(int i) {
        if (this.d0 != i) {
            this.d0 = i;
            this.e.setStrokeWidth(i * 2);
            x();
        }
    }

    public void setTickInactiveTintList(ColorStateList colorStateList) {
        if (colorStateList.equals(this.j0)) {
            return;
        }
        this.j0 = colorStateList;
        this.e.setColor(i(colorStateList));
        invalidate();
    }

    public void setTickTintList(ColorStateList colorStateList) {
        setTickInactiveTintList(colorStateList);
        setTickActiveTintList(colorStateList);
    }

    public void setTickVisible(boolean z) {
        if (this.b0 != z) {
            this.b0 = z;
            postInvalidate();
        }
    }

    public void setTrackActiveTintList(ColorStateList colorStateList) {
        if (colorStateList.equals(this.k0)) {
            return;
        }
        this.k0 = colorStateList;
        this.b.setColor(i(colorStateList));
        this.g.setColor(i(this.k0));
        invalidate();
    }

    public void setTrackHeight(int i) {
        if (this.C != i) {
            this.C = i;
            this.a.setStrokeWidth(i);
            this.b.setStrokeWidth(this.C);
            x();
        }
    }

    public void setTrackInactiveTintList(ColorStateList colorStateList) {
        if (colorStateList.equals(this.l0)) {
            return;
        }
        this.l0 = colorStateList;
        this.a.setColor(i(colorStateList));
        invalidate();
    }

    public void setTrackInsideCornerSize(int i) {
        if (this.L == i) {
            return;
        }
        this.L = i;
        invalidate();
    }

    public void setTrackStopIndicatorSize(int i) {
        if (this.K == i) {
            return;
        }
        this.K = i;
        this.g.setStrokeWidth(i);
        invalidate();
    }

    public void setTrackTintList(ColorStateList colorStateList) {
        setTrackInactiveTintList(colorStateList);
        setTrackActiveTintList(colorStateList);
    }

    public void setValueFrom(float f) {
        this.R = f;
        this.g0 = true;
        postInvalidate();
    }

    public void setValueTo(float f) {
        this.S = f;
        this.g0 = true;
        postInvalidate();
    }

    public void setValues(Float... fArr) {
        ArrayList<Float> arrayList = new ArrayList<>();
        Collections.addAll(arrayList, fArr);
        setValuesInternal(arrayList);
    }

    public final void t(int i, Rect rect) {
        int iP = this.D + ((int) (p(getValues().get(i).floatValue()) * this.e0));
        int iB = b();
        int iMax = Math.max(this.E / 2, this.y / 2);
        int iMax2 = Math.max(this.F / 2, this.y / 2);
        rect.set(iP - iMax, iB - iMax2, iP + iMax, iB + iMax2);
    }

    public final void u() {
        if (!(getBackground() instanceof RippleDrawable) || getMeasuredWidth() <= 0) {
            return;
        }
        Drawable background = getBackground();
        if (background instanceof RippleDrawable) {
            int iP = (int) ((p(((Float) this.T.get(this.V)).floatValue()) * this.e0) + this.D);
            int iB = b();
            int i = this.G;
            DrawableCompat.setHotspotBounds(background, iP - i, iB - i, iP + i, iB + i);
        }
    }

    public final void v() {
        int i = this.B;
        if (i == 0 || i == 1) {
            if (this.U == -1 || !isEnabled()) {
                f();
                return;
            } else {
                e();
                return;
            }
        }
        if (i == 2) {
            f();
            return;
        }
        if (i != 3) {
            kq0.h(this.B, "Unexpected labelBehavior: ");
            return;
        }
        if (isEnabled()) {
            Rect rect = new Rect();
            vd2.d(this).getHitRect(rect);
            if (getLocalVisibleRect(rect)) {
                e();
                return;
            }
        }
        f();
    }

    /* JADX WARN: Code duplicated, block: B:13:0x0042  */
    /* JADX WARN: Code duplicated, block: B:15:0x0064  */
    /* JADX WARN: Code duplicated, block: B:17:0x0081 A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:18:0x0083  */
    /* JADX WARN: Code duplicated, block: B:19:0x0095  */
    /* JADX WARN: Code duplicated, block: B:20:0x00a2  */
    public final void w(Canvas canvas, Paint paint, RectF rectF, cf cfVar) {
        int i;
        Path path;
        float fMax;
        int i2;
        RectF rectF2;
        int i3 = this.C;
        float f = i3 / 2.0f;
        float f2 = i3 / 2.0f;
        int[] iArr = ye.a;
        int i4 = iArr[cfVar.ordinal()];
        if (i4 != 1) {
            if (i4 == 2) {
                i = this.L;
            } else if (i4 == 3) {
                f = this.L;
            }
            paint.setStyle(Paint.Style.FILL);
            paint.setStrokeCap(Paint.Cap.BUTT);
            paint.setAntiAlias(true);
            path = this.m0;
            path.reset();
            if (rectF.width() >= f + f2) {
                path.addRoundRect(rectF, new float[]{f, f, f2, f2, f2, f2, f, f}, Path.Direction.CW);
                canvas.drawPath(path, paint);
                return;
            }
            float fMin = Math.min(f, f2);
            fMax = Math.max(f, f2);
            canvas.save();
            path.addRoundRect(rectF, fMin, fMin, Path.Direction.CW);
            canvas.clipPath(path);
            i2 = iArr[cfVar.ordinal()];
            rectF2 = this.o0;
            if (i2 != 2) {
                float f3 = rectF.left;
                rectF2.set(f3, rectF.top, (2.0f * fMax) + f3, rectF.bottom);
            } else if (i2 != 3) {
                rectF2.set(rectF.centerX() - fMax, rectF.top, rectF.centerX() + fMax, rectF.bottom);
            } else {
                float f4 = rectF.right;
                rectF2.set(f4 - (2.0f * fMax), rectF.top, f4, rectF.bottom);
            }
            canvas.drawRoundRect(rectF2, fMax, fMax, paint);
            canvas.restore();
        }
        i = this.L;
        f = i;
        f2 = i;
        paint.setStyle(Paint.Style.FILL);
        paint.setStrokeCap(Paint.Cap.BUTT);
        paint.setAntiAlias(true);
        path = this.m0;
        path.reset();
        if (rectF.width() >= f + f2) {
            path.addRoundRect(rectF, new float[]{f, f, f2, f2, f2, f2, f, f}, Path.Direction.CW);
            canvas.drawPath(path, paint);
            return;
        }
        float fMin2 = Math.min(f, f2);
        fMax = Math.max(f, f2);
        canvas.save();
        path.addRoundRect(rectF, fMin2, fMin2, Path.Direction.CW);
        canvas.clipPath(path);
        i2 = iArr[cfVar.ordinal()];
        rectF2 = this.o0;
        if (i2 != 2) {
            float f5 = rectF.left;
            rectF2.set(f5, rectF.top, (2.0f * fMax) + f5, rectF.bottom);
        } else if (i2 != 3) {
            rectF2.set(rectF.centerX() - fMax, rectF.top, rectF.centerX() + fMax, rectF.bottom);
        } else {
            float f6 = rectF.right;
            rectF2.set(f6 - (2.0f * fMax), rectF.top, f6, rectF.bottom);
        }
        canvas.drawRoundRect(rectF2, fMax, fMax, paint);
        canvas.restore();
    }

    public final void x() {
        boolean z;
        int iMax = Math.max(this.z, Math.max(this.C + getPaddingBottom() + getPaddingTop(), getPaddingBottom() + getPaddingTop() + this.F));
        boolean z2 = true;
        if (iMax == this.A) {
            z = false;
        } else {
            this.A = iMax;
            z = true;
        }
        int iMax2 = Math.max(Math.max(Math.max((this.E / 2) - this.t, 0), Math.max((this.C - this.u) / 2, 0)), Math.max(Math.max(this.c0 - this.v, 0), Math.max(this.d0 - this.w, 0))) + this.s;
        if (this.D == iMax2) {
            z2 = false;
        } else {
            this.D = iMax2;
            if (ViewCompat.isLaidOut(this)) {
                this.e0 = Math.max(getWidth() - (this.D * 2), 0);
                m();
            }
        }
        if (z) {
            requestLayout();
        } else if (z2) {
            postInvalidate();
        }
    }

    public final void y() {
        if (this.g0) {
            float f = this.R;
            float f2 = this.S;
            if (f >= f2) {
                p5.k("valueFrom(", f, ") must be smaller than valueTo(", f2);
                return;
            }
            if (f2 <= f) {
                p5.k("valueTo(", f2, ") must be greater than valueFrom(", f);
                return;
            }
            if (this.W > qf.HUE_RED && !z(f2)) {
                throw new IllegalStateException("The stepSize(" + this.W + ") must be 0, or a factor of the valueFrom(" + this.R + ")-valueTo(" + this.S + ") range");
            }
            ArrayList arrayList = this.T;
            int size = arrayList.size();
            int i = 0;
            while (i < size) {
                Object obj = arrayList.get(i);
                i++;
                Float f3 = (Float) obj;
                if (f3.floatValue() < this.R || f3.floatValue() > this.S) {
                    throw new IllegalStateException("Slider value(" + f3 + ") must be greater or equal to valueFrom(" + this.R + "), and lower or equal to valueTo(" + this.S + ")");
                }
                if (this.W > qf.HUE_RED && !z(f3.floatValue())) {
                    float f4 = this.R;
                    float f5 = this.W;
                    throw new IllegalStateException("Value(" + f3 + ") must be equal to valueFrom(" + f4 + ") plus a multiple of stepSize(" + f5 + ") when using stepSize(" + f5 + ")");
                }
            }
            float minSeparation = getMinSeparation();
            if (minSeparation < qf.HUE_RED) {
                throw new IllegalStateException("minSeparation(" + minSeparation + ") must be greater or equal to 0");
            }
            float f6 = this.W;
            if (f6 > qf.HUE_RED && minSeparation > qf.HUE_RED) {
                if (this.t0 != 1) {
                    p5.k("minSeparation(", minSeparation, ") cannot be set as a dimension when using stepSize(", f6);
                    return;
                }
                if (minSeparation < f6 || !j(minSeparation)) {
                    float f7 = this.W;
                    throw new IllegalStateException("minSeparation(" + minSeparation + ") must be greater or equal and a multiple of stepSize(" + f7 + ") when using stepSize(" + f7 + ")");
                }
            }
            float f8 = this.W;
            if (f8 != qf.HUE_RED) {
                if (((int) f8) != f8) {
                    Log.w("ef", "Floating point value used for stepSize(" + f8 + "). Using floats can have rounding errors which may result in incorrect values. Instead, consider using integers with a custom LabelFormatter to display the value correctly.");
                }
                float f9 = this.R;
                if (((int) f9) != f9) {
                    Log.w("ef", "Floating point value used for valueFrom(" + f9 + "). Using floats can have rounding errors which may result in incorrect values. Instead, consider using integers with a custom LabelFormatter to display the value correctly.");
                }
                float f10 = this.S;
                if (((int) f10) != f10) {
                    Log.w("ef", "Floating point value used for valueTo(" + f10 + "). Using floats can have rounding errors which may result in incorrect values. Instead, consider using integers with a custom LabelFormatter to display the value correctly.");
                }
            }
            this.g0 = false;
        }
    }

    public final boolean z(float f) {
        return j(new BigDecimal(Float.toString(f)).subtract(new BigDecimal(Float.toString(this.R)), MathContext.DECIMAL64).doubleValue());
    }

    public void setValues(List<Float> list) {
        setValuesInternal(new ArrayList<>(list));
    }

    public void setCustomThumbDrawable(int i) {
        setCustomThumbDrawable(getResources().getDrawable(i));
    }

    public void setCustomThumbDrawablesForValues(int... iArr) {
        Drawable[] drawableArr = new Drawable[iArr.length];
        for (int i = 0; i < iArr.length; i++) {
            drawableArr[i] = getResources().getDrawable(iArr[i]);
        }
        setCustomThumbDrawablesForValues(drawableArr);
    }

    public ef(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, nf1.sliderStyle);
    }
}
