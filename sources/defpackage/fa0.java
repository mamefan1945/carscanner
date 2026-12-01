package defpackage;

import android.R;
import android.animation.Animator;
import android.animation.AnimatorSet;
import android.animation.FloatEvaluator;
import android.animation.ObjectAnimator;
import android.animation.TimeInterpolator;
import android.animation.ValueAnimator;
import android.graphics.Matrix;
import android.graphics.Rect;
import android.graphics.RectF;
import android.graphics.drawable.Drawable;
import android.graphics.drawable.InsetDrawable;
import android.graphics.drawable.RippleDrawable;
import android.os.Build;
import android.util.Property;
import android.view.View;
import com.google.android.material.bottomappbar.BottomAppBar;
import com.google.android.material.floatingactionbutton.FloatingActionButton;
import com.google.android.material.shape.MaterialShapeDrawable;
import com.google.android.material.shape.ShapeAppearanceModel;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class fa0 {
    public static final TimeInterpolator A = k7.FAST_OUT_LINEAR_IN_INTERPOLATOR;
    public static final int B = nf1.motionDurationLong2;
    public static final int C = nf1.motionEasingEmphasizedInterpolator;
    public static final int D = nf1.motionDurationMedium1;
    public static final int E = nf1.motionEasingEmphasizedAccelerateInterpolator;
    public static final int[] F = {R.attr.state_pressed, R.attr.state_enabled};
    public static final int[] G = {R.attr.state_hovered, R.attr.state_focused, R.attr.state_enabled};
    public static final int[] H = {R.attr.state_focused, R.attr.state_enabled};
    public static final int[] I = {R.attr.state_hovered, R.attr.state_enabled};
    public static final int[] J = {R.attr.state_enabled};
    public static final int[] K = new int[0];
    public ShapeAppearanceModel a;
    public ga0 b;
    public RippleDrawable c;
    public dg d;
    public RippleDrawable e;
    public boolean f;
    public float h;
    public float i;
    public float j;
    public int k;
    public Animator l;
    public x11 m;
    public x11 n;
    public int p;
    public ArrayList r;
    public ArrayList s;
    public ArrayList t;
    public final FloatingActionButton u;
    public final gv0 v;
    public boolean g = true;
    public float o = 1.0f;
    public byte q = 0;
    public final Rect w = new Rect();
    public final RectF x = new RectF();
    public final RectF y = new RectF();
    public final Matrix z = new Matrix();

    public fa0(FloatingActionButton floatingActionButton, gv0 gv0Var) {
        byte b = 0;
        this.u = floatingActionButton;
        this.v = gv0Var;
        zx1 zx1Var = new zx1();
        ha0 ha0Var = (ha0) this;
        zx1Var.a(d(new da0(ha0Var, (byte) 1)));
        zx1Var.a(d(new da0(ha0Var, b)));
        zx1Var.a(d(new da0(ha0Var, b)));
        zx1Var.a(d(new da0(ha0Var, b)));
        zx1Var.a(d(new da0(ha0Var, (byte) 2)));
        zx1Var.a(d(new ca0(ha0Var)));
        floatingActionButton.getRotation();
    }

    public static ValueAnimator d(ea0 ea0Var) {
        ValueAnimator valueAnimator = new ValueAnimator();
        valueAnimator.setInterpolator(A);
        valueAnimator.setDuration(100L);
        valueAnimator.addListener(ea0Var);
        valueAnimator.addUpdateListener(ea0Var);
        valueAnimator.setFloatValues(qf.HUE_RED, 1.0f);
        return valueAnimator;
    }

    public final void a(float f, Matrix matrix) {
        matrix.reset();
        Drawable drawable = this.u.getDrawable();
        if (drawable == null || this.p == 0) {
            return;
        }
        float intrinsicWidth = drawable.getIntrinsicWidth();
        float intrinsicHeight = drawable.getIntrinsicHeight();
        RectF rectF = this.x;
        rectF.set(qf.HUE_RED, qf.HUE_RED, intrinsicWidth, intrinsicHeight);
        float f2 = this.p;
        RectF rectF2 = this.y;
        rectF2.set(qf.HUE_RED, qf.HUE_RED, f2, f2);
        matrix.setRectToRect(rectF, rectF2, Matrix.ScaleToFit.CENTER);
        float f3 = this.p / 2.0f;
        matrix.postScale(f, f, f3, f3);
    }

    public final AnimatorSet b(x11 x11Var, float f, float f2, float f3) {
        ArrayList arrayList = new ArrayList();
        Property property = View.ALPHA;
        float[] fArr = {f};
        FloatingActionButton floatingActionButton = this.u;
        ObjectAnimator objectAnimatorOfFloat = ObjectAnimator.ofFloat(floatingActionButton, (Property<FloatingActionButton, Float>) property, fArr);
        x11Var.f("opacity").a(objectAnimatorOfFloat);
        arrayList.add(objectAnimatorOfFloat);
        ObjectAnimator objectAnimatorOfFloat2 = ObjectAnimator.ofFloat(floatingActionButton, (Property<FloatingActionButton, Float>) View.SCALE_X, f2);
        x11Var.f("scale").a(objectAnimatorOfFloat2);
        int i = Build.VERSION.SDK_INT;
        byte b = 2;
        if (i == 26) {
            l7 l7Var = new l7(b);
            l7Var.b = new FloatEvaluator();
            objectAnimatorOfFloat2.setEvaluator(l7Var);
        }
        arrayList.add(objectAnimatorOfFloat2);
        ObjectAnimator objectAnimatorOfFloat3 = ObjectAnimator.ofFloat(floatingActionButton, (Property<FloatingActionButton, Float>) View.SCALE_Y, f2);
        x11Var.f("scale").a(objectAnimatorOfFloat3);
        if (i == 26) {
            l7 l7Var2 = new l7(b);
            l7Var2.b = new FloatEvaluator();
            objectAnimatorOfFloat3.setEvaluator(l7Var2);
        }
        arrayList.add(objectAnimatorOfFloat3);
        Matrix matrix = this.z;
        a(f3, matrix);
        ObjectAnimator objectAnimatorOfObject = ObjectAnimator.ofObject(floatingActionButton, new zj0(), new aa0(this), new Matrix(matrix));
        x11Var.f("iconScale").a(objectAnimatorOfObject);
        arrayList.add(objectAnimatorOfObject);
        AnimatorSet animatorSet = new AnimatorSet();
        m7.a(animatorSet, arrayList);
        return animatorSet;
    }

    public final AnimatorSet c(float f, int i, int i2, float f2, float f3) {
        AnimatorSet animatorSet = new AnimatorSet();
        ArrayList arrayList = new ArrayList();
        ValueAnimator valueAnimatorOfFloat = ValueAnimator.ofFloat(qf.HUE_RED, 1.0f);
        FloatingActionButton floatingActionButton = this.u;
        valueAnimatorOfFloat.addUpdateListener(new ba0(this, floatingActionButton.getAlpha(), f, floatingActionButton.getScaleX(), f2, floatingActionButton.getScaleY(), this.o, f3, new Matrix(this.z)));
        arrayList.add(valueAnimatorOfFloat);
        m7.a(animatorSet, arrayList);
        animatorSet.setDuration(bw0.c(floatingActionButton.getContext(), i, floatingActionButton.getContext().getResources().getInteger(ch1.material_motion_duration_long_1)));
        animatorSet.setInterpolator(b43.v(floatingActionButton.getContext(), i2, k7.FAST_OUT_SLOW_IN_INTERPOLATOR));
        return animatorSet;
    }

    public abstract void e(float f, float f2, float f3);

    public final void f() {
        ArrayList arrayList = this.t;
        if (arrayList != null) {
            int size = arrayList.size();
            int i = 0;
            while (i < size) {
                Object obj = arrayList.get(i);
                i++;
                y90 y90Var = (y90) obj;
                gg ggVar = y90Var.a;
                FloatingActionButton floatingActionButton = y90Var.b;
                ggVar.getClass();
                BottomAppBar bottomAppBar = ggVar.a;
                bottomAppBar.V.setInterpolation((floatingActionButton.getVisibility() == 0 && bottomAppBar.d0 == 1) ? floatingActionButton.getScaleY() : qf.HUE_RED);
            }
        }
    }

    public final void g() {
        ArrayList arrayList = this.t;
        if (arrayList != null) {
            int size = arrayList.size();
            int i = 0;
            while (i < size) {
                Object obj = arrayList.get(i);
                i++;
                y90 y90Var = (y90) obj;
                gg ggVar = y90Var.a;
                FloatingActionButton floatingActionButton = y90Var.b;
                ggVar.getClass();
                BottomAppBar bottomAppBar = ggVar.a;
                int i2 = bottomAppBar.d0;
                MaterialShapeDrawable materialShapeDrawable = bottomAppBar.V;
                if (i2 == 1) {
                    float translationX = floatingActionButton.getTranslationX();
                    if (bottomAppBar.getTopEdgeTreatment().e != translationX) {
                        bottomAppBar.getTopEdgeTreatment().e = translationX;
                        materialShapeDrawable.invalidateSelf();
                    }
                    float f = -floatingActionButton.getTranslationY();
                    float scaleY = qf.HUE_RED;
                    float fMax = Math.max(qf.HUE_RED, f);
                    if (bottomAppBar.getTopEdgeTreatment().d != fMax) {
                        bottomAppBar.getTopEdgeTreatment().b(fMax);
                        materialShapeDrawable.invalidateSelf();
                    }
                    if (floatingActionButton.getVisibility() == 0) {
                        scaleY = floatingActionButton.getScaleY();
                    }
                    materialShapeDrawable.setInterpolation(scaleY);
                }
            }
        }
    }

    public final void h(ShapeAppearanceModel shapeAppearanceModel) {
        this.a = shapeAppearanceModel;
        ga0 ga0Var = this.b;
        if (ga0Var != null) {
            ga0Var.setShapeAppearanceModel(shapeAppearanceModel);
        }
        Drawable.Callback callback = this.c;
        if (callback instanceof au1) {
            ((au1) callback).setShapeAppearanceModel(shapeAppearanceModel);
        }
        dg dgVar = this.d;
        if (dgVar != null) {
            dgVar.o = shapeAppearanceModel;
            dgVar.invalidateSelf();
        }
    }

    /* JADX WARN: Code duplicated, block: B:16:0x0061  */
    public final void i() {
        ha0 ha0Var = (ha0) this;
        gv0 gv0Var = ha0Var.v;
        boolean z = ((FloatingActionButton) gv0Var.b).k;
        boolean z2 = ha0Var.f;
        Rect rect = this.w;
        FloatingActionButton floatingActionButton = ha0Var.u;
        if (z) {
            int iMax = z2 ? Math.max((ha0Var.k - floatingActionButton.getSizeDimension()) / 2, 0) : 0;
            float elevation = ha0Var.g ? floatingActionButton.getElevation() + ha0Var.j : qf.HUE_RED;
            int iMax2 = Math.max(iMax, (int) Math.ceil(elevation));
            int iMax3 = Math.max(iMax, (int) Math.ceil(elevation * 1.5f));
            rect.set(iMax2, iMax3, iMax2, iMax3);
        } else if (z2) {
            int sizeDimension = floatingActionButton.getSizeDimension();
            int i = ha0Var.k;
            if (sizeDimension >= i) {
                rect.set(0, 0, 0, 0);
            } else {
                int sizeDimension2 = (i - floatingActionButton.getSizeDimension()) / 2;
                rect.set(sizeDimension2, sizeDimension2, sizeDimension2, sizeDimension2);
            }
        } else {
            rect.set(0, 0, 0, 0);
        }
        nc1.f(this.e, "Didn't initialize content background");
        boolean z3 = ((FloatingActionButton) gv0Var.b).k;
        gv0 gv0Var2 = this.v;
        if (z3 || (ha0Var.f && floatingActionButton.getSizeDimension() < ha0Var.k)) {
            super/*android.widget.ImageButton*/.setBackgroundDrawable(new InsetDrawable((Drawable) this.e, rect.left, rect.top, rect.right, rect.bottom));
        } else {
            RippleDrawable rippleDrawable = this.e;
            if (rippleDrawable != null) {
                super/*android.widget.ImageButton*/.setBackgroundDrawable(rippleDrawable);
            } else {
                gv0Var2.getClass();
            }
        }
        int i2 = rect.left;
        int i3 = rect.top;
        int i4 = rect.right;
        int i5 = rect.bottom;
        FloatingActionButton floatingActionButton2 = (FloatingActionButton) gv0Var2.b;
        floatingActionButton2.l.set(i2, i3, i4, i5);
        int i6 = floatingActionButton2.i;
        floatingActionButton2.setPadding(i2 + i6, i3 + i6, i4 + i6, i5 + i6);
    }
}
