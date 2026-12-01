package androidx.constraintlayout.motion.widget;

import android.content.Context;
import android.graphics.Rect;
import android.util.Log;
import android.util.SparseArray;
import android.view.View;
import android.view.ViewGroup;
import android.view.animation.AccelerateDecelerateInterpolator;
import android.view.animation.AccelerateInterpolator;
import android.view.animation.AnimationUtils;
import android.view.animation.BounceInterpolator;
import android.view.animation.DecelerateInterpolator;
import android.view.animation.Interpolator;
import android.view.animation.OvershootInterpolator;
import androidx.constraintlayout.core.motion.utils.CurveFit;
import androidx.constraintlayout.core.motion.utils.Easing;
import androidx.constraintlayout.core.motion.utils.KeyCache;
import androidx.constraintlayout.core.motion.utils.SplineSet;
import androidx.constraintlayout.core.widgets.analyzer.BasicMeasure;
import androidx.constraintlayout.motion.utils.CustomSupport;
import androidx.constraintlayout.motion.utils.ViewOscillator;
import androidx.constraintlayout.motion.utils.ViewSpline;
import androidx.constraintlayout.motion.utils.ViewState;
import androidx.constraintlayout.motion.utils.ViewTimeCycle;
import androidx.constraintlayout.widget.ConstraintAttribute;
import androidx.constraintlayout.widget.ConstraintLayout;
import androidx.constraintlayout.widget.ConstraintSet;
import defpackage.b2;
import defpackage.m11;
import defpackage.o11;
import defpackage.qf;
import defpackage.w11;
import java.lang.reflect.Array;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collections;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Iterator;
import java.util.LinkedHashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class MotionController {
    public static final int DRAW_PATH_AS_CONFIGURED = 4;
    public static final int DRAW_PATH_BASIC = 1;
    public static final int DRAW_PATH_CARTESIAN = 3;
    public static final int DRAW_PATH_NONE = 0;
    public static final int DRAW_PATH_RECTANGLE = 5;
    public static final int DRAW_PATH_RELATIVE = 2;
    public static final int DRAW_PATH_SCREEN = 6;
    public static final int HORIZONTAL_PATH_X = 2;
    public static final int HORIZONTAL_PATH_Y = 3;
    public static final int PATH_PERCENT = 0;
    public static final int PATH_PERPENDICULAR = 1;
    public static final int ROTATION_LEFT = 2;
    public static final int ROTATION_RIGHT = 1;
    public static final int VERTICAL_PATH_X = 4;
    public static final int VERTICAL_PATH_Y = 5;
    public KeyTrigger[] A;
    public int B;
    public int C;
    public View D;
    public int E;
    public float F;
    public Interpolator G;
    public boolean H;
    public View b;
    public int c;
    public CurveFit[] j;
    public CurveFit k;
    public int[] o;
    public double[] p;
    public double[] q;
    public String[] r;
    public int[] s;
    public HashMap x;
    public HashMap y;
    public HashMap z;
    public final Rect a = new Rect();
    public boolean d = false;
    public int e = -1;
    public final w11 f = new w11();
    public final w11 g = new w11();
    public final m11 h = new m11();
    public final m11 i = new m11();
    public float l = Float.NaN;
    public float m = qf.HUE_RED;
    public float n = 1.0f;
    public final float[] t = new float[4];
    public final ArrayList u = new ArrayList();
    public final float[] v = new float[1];
    public final ArrayList w = new ArrayList();

    public MotionController(View view) {
        int i = Key.UNSET;
        this.B = i;
        this.C = i;
        this.D = null;
        this.E = i;
        this.F = Float.NaN;
        this.G = null;
        this.H = false;
        setView(view);
    }

    public static void h(Rect rect, Rect rect2, int i, int i2, int i3) {
        if (i == 1) {
            int i4 = rect.left + rect.right;
            rect2.left = ((rect.top + rect.bottom) - rect.width()) / 2;
            rect2.top = i3 - ((rect.height() + i4) / 2);
            rect2.right = rect.width() + rect2.left;
            rect2.bottom = rect.height() + rect2.top;
            return;
        }
        if (i == 2) {
            int i5 = rect.left + rect.right;
            rect2.left = i2 - ((rect.width() + (rect.top + rect.bottom)) / 2);
            rect2.top = (i5 - rect.height()) / 2;
            rect2.right = rect.width() + rect2.left;
            rect2.bottom = rect.height() + rect2.top;
            return;
        }
        if (i == 3) {
            int i6 = rect.left + rect.right;
            rect2.left = ((rect.height() / 2) + rect.top) - (i6 / 2);
            rect2.top = i3 - ((rect.height() + i6) / 2);
            rect2.right = rect.width() + rect2.left;
            rect2.bottom = rect.height() + rect2.top;
            return;
        }
        if (i != 4) {
            return;
        }
        int i7 = rect.left + rect.right;
        rect2.left = i2 - ((rect.width() + (rect.bottom + rect.top)) / 2);
        rect2.top = (i7 - rect.height()) / 2;
        rect2.right = rect.width() + rect2.left;
        rect2.bottom = rect.height() + rect2.top;
    }

    public final int a(int[] iArr, float[] fArr) {
        if (fArr == null) {
            return 0;
        }
        double[] timePoints = this.j[0].getTimePoints();
        if (iArr != null) {
            ArrayList arrayList = this.u;
            int size = arrayList.size();
            int i = 0;
            int i2 = 0;
            while (i2 < size) {
                Object obj = arrayList.get(i2);
                i2++;
                iArr[i] = ((w11) obj).o;
                i++;
            }
        }
        int i3 = 0;
        for (int i4 = 0; i4 < timePoints.length; i4++) {
            this.j[0].getPos(timePoints[i4], this.p);
            this.f.g(timePoints[i4], this.o, this.p, fArr, i3);
            i3 += 2;
        }
        return i3 / 2;
    }

    public void addKey(Key key) {
        this.w.add(key);
    }

    public final void b(float[] fArr, int i) {
        int i2 = i;
        float f = 1.0f;
        float f2 = 1.0f / (i2 - 1);
        HashMap map = this.y;
        SplineSet splineSet = map == null ? null : (SplineSet) map.get("translationX");
        HashMap map2 = this.y;
        SplineSet splineSet2 = map2 == null ? null : (SplineSet) map2.get("translationY");
        HashMap map3 = this.z;
        ViewOscillator viewOscillator = map3 == null ? null : (ViewOscillator) map3.get("translationX");
        HashMap map4 = this.z;
        ViewOscillator viewOscillator2 = map4 != null ? (ViewOscillator) map4.get("translationY") : null;
        int i3 = 0;
        while (i3 < i2) {
            float fMin = i3 * f2;
            float f3 = this.n;
            float f4 = qf.HUE_RED;
            if (f3 != f) {
                float f5 = this.m;
                if (fMin < f5) {
                    fMin = 0.0f;
                }
                if (fMin > f5 && fMin < 1.0d) {
                    fMin = Math.min((fMin - f5) * f3, f);
                }
            }
            double d = fMin;
            Easing easing = this.f.a;
            ArrayList arrayList = this.u;
            int size = arrayList.size();
            float f6 = Float.NaN;
            int i4 = 0;
            while (i4 < size) {
                Object obj = arrayList.get(i4);
                i4++;
                w11 w11Var = (w11) obj;
                float f7 = f2;
                Easing easing2 = w11Var.a;
                if (easing2 != null) {
                    float f8 = w11Var.c;
                    if (f8 < fMin) {
                        f4 = f8;
                        easing = easing2;
                    } else if (Float.isNaN(f6)) {
                        f6 = w11Var.c;
                    }
                }
                f2 = f7;
            }
            float f9 = f2;
            if (easing != null) {
                if (Float.isNaN(f6)) {
                    f6 = 1.0f;
                }
                float f10 = f6 - f4;
                d = (((float) easing.get((fMin - f4) / f10)) * f10) + f4;
            }
            this.j[0].getPos(d, this.p);
            CurveFit curveFit = this.k;
            if (curveFit != null) {
                double[] dArr = this.p;
                if (dArr.length > 0) {
                    curveFit.getPos(d, dArr);
                }
            }
            int i5 = i3 * 2;
            this.f.g(d, this.o, this.p, fArr, i5);
            if (viewOscillator != null) {
                fArr[i5] = viewOscillator.get(fMin) + fArr[i5];
            } else if (splineSet != null) {
                fArr[i5] = splineSet.get(fMin) + fArr[i5];
            }
            if (viewOscillator2 != null) {
                int i6 = i5 + 1;
                fArr[i6] = viewOscillator2.get(fMin) + fArr[i6];
            } else if (splineSet2 != null) {
                int i7 = i5 + 1;
                fArr[i7] = splineSet2.get(fMin) + fArr[i7];
            }
            i3++;
            i2 = i;
            f2 = f9;
            f = 1.0f;
        }
    }

    public final float c(float f, float[] fArr) {
        float f2 = qf.HUE_RED;
        if (fArr != null) {
            fArr[0] = 1.0f;
        } else {
            float f3 = this.n;
            if (f3 != 1.0d) {
                float f4 = this.m;
                if (f < f4) {
                    f = 0.0f;
                }
                if (f > f4 && f < 1.0d) {
                    f = Math.min((f - f4) * f3, 1.0f);
                }
            }
        }
        Easing easing = this.f.a;
        ArrayList arrayList = this.u;
        int size = arrayList.size();
        float f5 = Float.NaN;
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            w11 w11Var = (w11) obj;
            Easing easing2 = w11Var.a;
            if (easing2 != null) {
                float f6 = w11Var.c;
                if (f6 < f) {
                    easing = easing2;
                    f2 = f6;
                } else if (Float.isNaN(f5)) {
                    f5 = w11Var.c;
                }
            }
        }
        if (easing == null) {
            return f;
        }
        float f7 = (Float.isNaN(f5) ? 1.0f : f5) - f2;
        double d = (f - f2) / f7;
        float f8 = (((float) easing.get(d)) * f7) + f2;
        if (fArr != null) {
            fArr[0] = (float) easing.getDiff(d);
        }
        return f8;
    }

    public final void d(float f, float f2, float f3, float[] fArr) {
        double[] dArr;
        float[] fArr2 = this.v;
        float fC = c(f, fArr2);
        CurveFit[] curveFitArr = this.j;
        w11 w11Var = this.f;
        int i = 0;
        if (curveFitArr == null) {
            w11 w11Var2 = this.g;
            float f4 = w11Var2.e - w11Var.e;
            float f5 = w11Var2.f - w11Var.f;
            float f6 = w11Var2.g - w11Var.g;
            float f7 = (w11Var2.h - w11Var.h) + f5;
            fArr[0] = ((f6 + f4) * f2) + ((1.0f - f2) * f4);
            fArr[1] = (f7 * f3) + ((1.0f - f3) * f5);
            return;
        }
        double d = fC;
        curveFitArr[0].getSlope(d, this.q);
        this.j[0].getPos(d, this.p);
        float f8 = fArr2[0];
        while (true) {
            dArr = this.q;
            if (i >= dArr.length) {
                break;
            }
            dArr[i] = dArr[i] * ((double) f8);
            i++;
        }
        CurveFit curveFit = this.k;
        if (curveFit == null) {
            int[] iArr = this.o;
            double[] dArr2 = this.p;
            w11Var.getClass();
            w11.j(f2, f3, fArr, iArr, dArr, dArr2);
            return;
        }
        double[] dArr3 = this.p;
        if (dArr3.length > 0) {
            curveFit.getPos(d, dArr3);
            this.k.getSlope(d, this.q);
            int[] iArr2 = this.o;
            double[] dArr4 = this.q;
            double[] dArr5 = this.p;
            w11Var.getClass();
            w11.j(f2, f3, fArr, iArr2, dArr4, dArr5);
        }
    }

    public final float e(int i, float f, float f2) {
        w11 w11Var = this.g;
        float f3 = w11Var.e;
        w11 w11Var2 = this.f;
        float f4 = w11Var2.e;
        float f5 = f3 - f4;
        float f6 = w11Var.f;
        float f7 = w11Var2.f;
        float f8 = f6 - f7;
        float f9 = (w11Var2.g / 2.0f) + f4;
        float f10 = (w11Var2.h / 2.0f) + f7;
        float fHypot = (float) Math.hypot(f5, f8);
        if (fHypot < 1.0E-7d) {
            return Float.NaN;
        }
        float f11 = f - f9;
        float f12 = f2 - f10;
        if (((float) Math.hypot(f11, f12)) == qf.HUE_RED) {
            return qf.HUE_RED;
        }
        float f13 = (f12 * f8) + (f11 * f5);
        if (i == 0) {
            return f13 / fHypot;
        }
        if (i == 1) {
            return (float) Math.sqrt((fHypot * fHypot) - (f13 * f13));
        }
        if (i == 2) {
            return f11 / f5;
        }
        if (i == 3) {
            return f12 / f5;
        }
        if (i != 4) {
            return i != 5 ? qf.HUE_RED : f12 / f8;
        }
        return f11 / f8;
    }

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r1v11, types: [androidx.constraintlayout.motion.utils.ViewOscillator] */
    /* JADX WARN: Type inference failed for: r1v12, types: [androidx.constraintlayout.motion.utils.ViewOscillator$PathRotateSet] */
    /* JADX WARN: Type inference failed for: r1v41, types: [androidx.constraintlayout.motion.utils.ViewSpline$PathRotate] */
    /* JADX WARN: Type inference failed for: r1v68, types: [androidx.constraintlayout.motion.utils.ViewTimeCycle] */
    /* JADX WARN: Type inference failed for: r2v0, types: [android.view.View] */
    /* JADX WARN: Type inference failed for: r2v1, types: [android.view.View] */
    /* JADX WARN: Type inference failed for: r2v2 */
    /* JADX WARN: Type inference failed for: r2v3, types: [android.view.View] */
    /* JADX WARN: Type inference failed for: r2v5, types: [android.view.View] */
    /* JADX WARN: Type inference failed for: r2v6 */
    /* JADX WARN: Type inference failed for: r2v7 */
    /* JADX WARN: Type inference failed for: r2v8 */
    /* JADX WARN: Type inference failed for: r4v15, types: [androidx.constraintlayout.motion.widget.KeyTrigger[]] */
    /* JADX WARN: Type inference failed for: r4v16, types: [androidx.constraintlayout.motion.widget.KeyTrigger] */
    /* JADX WARN: Type inference failed for: r5v34, types: [androidx.constraintlayout.motion.utils.ViewSpline] */
    public final boolean f(View view, float f, long j, KeyCache keyCache) {
        ViewTimeCycle.PathRotate pathRotate;
        boolean z;
        int i;
        float f2;
        double d;
        float f3;
        float f4;
        float f5;
        float f6;
        double d2;
        float f7;
        ?? r2 = view;
        float fC = c(f, null);
        int i2 = this.E;
        if (i2 != Key.UNSET) {
            float f8 = 1.0f / i2;
            float fFloor = ((float) Math.floor(fC / f8)) * f8;
            float f9 = (fC % f8) / f8;
            if (!Float.isNaN(this.F)) {
                f9 = (f9 + this.F) % 1.0f;
            }
            Interpolator interpolator = this.G;
            fC = ((interpolator != null ? interpolator.getInterpolation(f9) : ((double) f9) > 0.5d ? 1.0f : qf.HUE_RED) * f8) + fFloor;
        }
        HashMap map = this.y;
        if (map != null) {
            Iterator it = map.values().iterator();
            while (it.hasNext()) {
                ((ViewSpline) it.next()).setProperty(r2, fC);
            }
        }
        HashMap map2 = this.x;
        if (map2 != null) {
            pathRotate = null;
            boolean property = false;
            for (?? r1 : map2.values()) {
                if (r1 instanceof ViewTimeCycle.PathRotate) {
                    pathRotate = (ViewTimeCycle.PathRotate) r1;
                } else {
                    property |= r1.setProperty(r2, fC, j, keyCache);
                }
            }
            z = property;
        } else {
            pathRotate = null;
            z = false;
        }
        CurveFit[] curveFitArr = this.j;
        w11 w11Var = this.f;
        if (curveFitArr != null) {
            double d3 = fC;
            curveFitArr[0].getPos(d3, this.p);
            this.j[0].getSlope(d3, this.q);
            CurveFit curveFit = this.k;
            if (curveFit != null) {
                double[] dArr = this.p;
                f2 = 0.5f;
                if (dArr.length > 0) {
                    curveFit.getPos(d3, dArr);
                    this.k.getSlope(d3, this.q);
                }
            } else {
                f2 = 0.5f;
            }
            if (this.H) {
                d = d3;
                f3 = 2.0f;
                f4 = qf.HUE_RED;
            } else {
                int[] iArr = this.o;
                double[] dArr2 = this.p;
                f3 = 2.0f;
                double[] dArr3 = this.q;
                f4 = qf.HUE_RED;
                boolean z2 = this.d;
                float f10 = w11Var.e;
                float f11 = w11Var.f;
                float f12 = w11Var.g;
                int i3 = 1;
                float f13 = w11Var.h;
                if (iArr.length != 0) {
                    f5 = f12;
                    if (w11Var.p.length <= iArr[iArr.length - 1]) {
                        int i4 = iArr[iArr.length - 1] + 1;
                        w11Var.p = new double[i4];
                        w11Var.q = new double[i4];
                    }
                } else {
                    f5 = f12;
                }
                Arrays.fill(w11Var.p, Double.NaN);
                for (int i5 = 0; i5 < iArr.length; i5++) {
                    double[] dArr4 = w11Var.p;
                    int i6 = iArr[i5];
                    dArr4[i6] = dArr2[i5];
                    w11Var.q[i6] = dArr3[i5];
                }
                float f14 = Float.NaN;
                float f15 = f13;
                float f16 = 0.0f;
                float f17 = 0.0f;
                float f18 = 0.0f;
                int i7 = 0;
                float f19 = f5;
                float f20 = 0.0f;
                while (true) {
                    double[] dArr5 = w11Var.p;
                    f6 = f15;
                    if (i7 >= dArr5.length) {
                        break;
                    }
                    if (Double.isNaN(dArr5[i7])) {
                        d2 = d3;
                        f7 = f16;
                    } else {
                        d2 = d3;
                        float f21 = (float) (Double.isNaN(w11Var.p[i7]) ? 0.0d : w11Var.p[i7] + 0.0d);
                        f7 = f16;
                        float f22 = (float) w11Var.q[i7];
                        if (i7 == i3) {
                            f10 = f21;
                            f16 = f22;
                            f15 = f6;
                        } else if (i7 == 2) {
                            f11 = f21;
                            f17 = f22;
                        } else if (i7 == 3) {
                            f19 = f21;
                            f20 = f22;
                        } else if (i7 == 4) {
                            f18 = f22;
                            f16 = f7;
                            f15 = f21;
                        } else if (i7 == 5) {
                            f14 = f21;
                        }
                        i7++;
                        d3 = d2;
                        i3 = 1;
                    }
                    f16 = f7;
                    f15 = f6;
                    i7++;
                    d3 = d2;
                    i3 = 1;
                }
                d = d3;
                float f23 = f16;
                MotionController motionController = w11Var.m;
                if (motionController != null) {
                    float[] fArr = new float[2];
                    float[] fArr2 = new float[2];
                    motionController.getCenter(d, fArr, fArr2);
                    float f24 = fArr[0];
                    float f25 = fArr[1];
                    float f26 = fArr2[0];
                    float f27 = fArr2[1];
                    double d4 = f10;
                    double d5 = f11;
                    float fSin = (float) (((Math.sin(d5) * d4) + ((double) f24)) - ((double) (f19 / 2.0f)));
                    float fCos = (float) ((((double) f25) - (Math.cos(d5) * d4)) - ((double) (f6 / 2.0f)));
                    double d6 = f23;
                    double dSin = (Math.sin(d5) * d6) + ((double) f26);
                    double d7 = f17;
                    float fCos2 = (float) ((Math.cos(d5) * d4 * d7) + dSin);
                    float fSin2 = (float) ((Math.sin(d5) * d4 * d7) + (((double) f27) - (Math.cos(d5) * d6)));
                    if (dArr3.length >= 2) {
                        dArr3[0] = fCos2;
                        dArr3[1] = fSin2;
                    }
                    if (!Float.isNaN(f14)) {
                        r2.setRotation((float) (Math.toDegrees(Math.atan2(fSin2, fCos2)) + ((double) f14)));
                    }
                    f10 = fSin;
                    f11 = fCos;
                } else if (!Float.isNaN(f14)) {
                    r2.setRotation(f14 + ((float) Math.toDegrees(Math.atan2((f18 / 2.0f) + f17, (f20 / 2.0f) + f23))) + qf.HUE_RED);
                }
                if (r2 instanceof FloatLayout) {
                    ((FloatLayout) r2).layout(f10, f11, f10 + f19, f11 + f6);
                } else {
                    float f28 = f10 + f2;
                    int i8 = (int) f28;
                    float f29 = f11 + f2;
                    int i9 = (int) f29;
                    int i10 = (int) (f28 + f19);
                    int i11 = (int) (f29 + f6);
                    int i12 = i10 - i8;
                    int i13 = i11 - i9;
                    if (i12 != r2.getMeasuredWidth() || i13 != r2.getMeasuredHeight() || z2) {
                        r2.measure(View.MeasureSpec.makeMeasureSpec(i12, BasicMeasure.EXACTLY), View.MeasureSpec.makeMeasureSpec(i13, BasicMeasure.EXACTLY));
                    }
                    r2.layout(i8, i9, i10, i11);
                }
                this.d = false;
            }
            if (this.C != Key.UNSET) {
                View viewFindViewById = this.D;
                if (viewFindViewById == null) {
                    viewFindViewById = ((View) r2.getParent()).findViewById(this.C);
                    this.D = viewFindViewById;
                }
                if (viewFindViewById != null) {
                    float bottom = (this.D.getBottom() + viewFindViewById.getTop()) / f3;
                    float right = (this.D.getRight() + this.D.getLeft()) / f3;
                    if (r2.getRight() - r2.getLeft() > 0 && r2.getBottom() - r2.getTop() > 0) {
                        float left = right - r2.getLeft();
                        float top = bottom - r2.getTop();
                        r2.setPivotX(left);
                        r2.setPivotY(top);
                    }
                }
            }
            HashMap map3 = this.y;
            if (map3 != null) {
                ?? r3 = r2;
                for (SplineSet splineSet : map3.values()) {
                    if (splineSet instanceof ViewSpline.PathRotate) {
                        double[] dArr6 = this.q;
                        if (dArr6.length > 1) {
                            double d8 = dArr6[0];
                            double d9 = dArr6[1];
                            fC = fC;
                            d = d;
                            ((ViewSpline.PathRotate) splineSet).setPathRotate(r3, fC, d8, d9);
                        }
                        r3 = view;
                        fC = fC;
                        d = d;
                    }
                    r3 = view;
                    fC = fC;
                    d = d;
                }
            }
            fC = fC;
            double d10 = d;
            i = 1;
            if (pathRotate != 0) {
                double[] dArr7 = this.q;
                View view2 = view;
                boolean pathRotate2 = pathRotate.setPathRotate(view2, keyCache, fC, j, dArr7[0], dArr7[1]);
                fC = fC;
                z |= pathRotate2;
                r2 = view2;
            } else {
                r2 = view;
            }
            int i14 = i;
            while (true) {
                CurveFit[] curveFitArr2 = this.j;
                if (i14 >= curveFitArr2.length) {
                    break;
                }
                CurveFit curveFit2 = curveFitArr2[i14];
                float[] fArr3 = this.t;
                curveFit2.getPos(d10, fArr3);
                CustomSupport.setInterpolatedValue((ConstraintAttribute) w11Var.n.get(this.r[i14 - 1]), r2, fArr3);
                i14++;
            }
            m11 m11Var = this.h;
            if (m11Var.a == 0) {
                if (fC <= f4) {
                    r2.setVisibility(m11Var.b);
                } else {
                    m11 m11Var2 = this.i;
                    if (fC >= 1065353216) {
                        r2.setVisibility(m11Var2.b);
                    } else if (m11Var2.b != m11Var.b) {
                        r2.setVisibility(0);
                    }
                }
            }
            if (this.A != null) {
                int i15 = 0;
                while (true) {
                    ?? r4 = this.A;
                    if (i15 >= r4.length) {
                        break;
                    }
                    r4[i15].conditionallyFire(fC, r2);
                    i15++;
                }
            }
        } else {
            i = 1;
            float f30 = w11Var.e;
            w11 w11Var2 = this.g;
            float fG = b2.g(w11Var2.e, f30, fC, f30);
            float f31 = w11Var.f;
            float fG2 = b2.g(w11Var2.f, f31, fC, f31);
            float f32 = w11Var.g;
            float f33 = w11Var2.g;
            float fG3 = b2.g(f33, f32, fC, f32);
            float f34 = w11Var.h;
            float f35 = w11Var2.h;
            float f36 = fG + 0.5f;
            int i16 = (int) f36;
            float f37 = fG2 + 0.5f;
            int i17 = (int) f37;
            int i18 = (int) (f36 + fG3);
            int iG = (int) (f37 + b2.g(f35, f34, fC, f34));
            int i19 = i18 - i16;
            int i20 = iG - i17;
            if (f33 != f32 || f35 != f34 || this.d) {
                r2.measure(View.MeasureSpec.makeMeasureSpec(i19, BasicMeasure.EXACTLY), View.MeasureSpec.makeMeasureSpec(i20, BasicMeasure.EXACTLY));
                this.d = false;
            }
            r2.layout(i16, i17, i18, iG);
        }
        HashMap map4 = this.z;
        if (map4 != null) {
            for (?? r5 : map4.values()) {
                if (r5 instanceof ViewOscillator.PathRotateSet) {
                    double[] dArr8 = this.q;
                    ((ViewOscillator.PathRotateSet) r5).setPathRotate(r2, fC, dArr8[0], dArr8[i]);
                } else {
                    r5.setProperty(r2, fC);
                }
            }
        }
        return z;
    }

    public final void g(w11 w11Var) {
        w11Var.i((int) this.b.getX(), (int) this.b.getY(), this.b.getWidth(), this.b.getHeight());
    }

    public int getAnimateRelativeTo() {
        return this.f.k;
    }

    /* JADX WARN: Failed to calculate best type for var: r0v4 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r0v4 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r0v5 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r0v5 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r10v0 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r10v0 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.calculateFromBounds(FixTypesVisitor.java:159)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.setBestType(FixTypesVisitor.java:136)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.deduceType(FixTypesVisitor.java:241)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.tryDeduceTypes(FixTypesVisitor.java:224)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.visit(FixTypesVisitor.java:94)
    Caused by: java.lang.NullPointerException
     */
    /* JADX WARN: Failed to calculate best type for var: r10v0 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r10v0 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r10v1 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r10v1 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r10v2 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r10v2 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r10v4 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r10v4 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r10v5 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r10v5 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r10v6 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r10v6 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r11v0 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r11v0 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r11v1 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r11v1 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r11v2 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r11v2 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r11v3 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r11v3 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r11v4 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r11v4 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r11v5 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r11v5 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r12v0 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r12v0 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r12v1 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r12v1 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r12v2 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r12v2 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r12v3 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r12v3 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r12v4 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r12v4 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r12v5 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r12v5 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r12v6 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r12v6 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r13v0 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r13v0 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r13v1 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r13v1 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r13v2 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r13v2 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r13v3 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r13v3 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r13v4 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r13v4 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r13v5 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r13v5 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r13v6 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r13v6 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r1v2 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r1v2 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r1v3 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r1v3 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r26v0 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r26v0 ??, new type: float[]
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to calculate best type for var: r4v5 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r4v5 ??, new type: float
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.calculateFromBounds(TypeInferenceVisitor.java:147)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setBestType(TypeInferenceVisitor.java:125)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$1(TypeInferenceVisitor.java:103)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:103)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 7 more
     */
    /* JADX WARN: Failed to set immutable type for var: r26v0 ??
    jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r26v0 ??, new type: float[]
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.applyWithWiderIgnSame(TypeUpdate.java:73)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.setImmutableType(TypeInferenceVisitor.java:111)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.lambda$runTypePropagation$0(TypeInferenceVisitor.java:102)
    	at java.base/java.util.ArrayList.forEach(Unknown Source)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.runTypePropagation(TypeInferenceVisitor.java:102)
    	at jadx.core.dex.visitors.typeinference.TypeInferenceVisitor.visit(TypeInferenceVisitor.java:75)
    Caused by: java.lang.NullPointerException: Cannot invoke "jadx.core.dex.instructions.args.InsnArg.getType()" because "arg" is null
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.verifyType(TypeUpdate.java:210)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.queueTypeUpdate(TypeUpdate.java:171)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.sameFirstArgListener(TypeUpdate.java:454)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.requestUpdate(TypeUpdate.java:310)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.runUpdate(TypeUpdate.java:124)
    	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:91)
    	... 6 more
     */
    /*  JADX ERROR: Types fix failed
        jadx.core.utils.exceptions.JadxRuntimeException: Type update failed for variable: r10v0 ??, new type: float
        	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:109)
        	at jadx.core.dex.visitors.typeinference.TypeUpdate.apply(TypeUpdate.java:59)
        	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.tryPossibleTypes(FixTypesVisitor.java:186)
        	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.deduceType(FixTypesVisitor.java:245)
        	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.tryDeduceTypes(FixTypesVisitor.java:224)
        	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.visit(FixTypesVisitor.java:94)
        Caused by: java.lang.NullPointerException
        */
    public void getCenter(double r24, float[] r26, float[] r27) {
        /*
            Method dump skipped, instruction units count: 234
            To view this dump change 'Code comments level' option to 'DEBUG'
        */
        throw new UnsupportedOperationException("Method not decompiled: androidx.constraintlayout.motion.widget.MotionController.getCenter(double, float[], float[]):void");
    }

    public float getCenterX() {
        return qf.HUE_RED;
    }

    public float getCenterY() {
        return qf.HUE_RED;
    }

    public int getDrawPath() {
        int iMax = this.f.b;
        ArrayList arrayList = this.u;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            iMax = Math.max(iMax, ((w11) obj).b);
        }
        return Math.max(iMax, this.g.b);
    }

    public float getFinalHeight() {
        return this.g.h;
    }

    public float getFinalWidth() {
        return this.g.g;
    }

    public float getFinalX() {
        return this.g.e;
    }

    public float getFinalY() {
        return this.g.f;
    }

    public int getKeyFrameInfo(int i, int[] iArr) {
        float[] fArr = new float[2];
        ArrayList arrayList = this.w;
        int size = arrayList.size();
        int i2 = 0;
        int i3 = 0;
        int i4 = 0;
        while (i2 < size) {
            int i5 = i2 + 1;
            Key key = (Key) arrayList.get(i2);
            int i6 = key.mType;
            if (i6 == i || i != -1) {
                iArr[i4] = 0;
                iArr[i4 + 1] = i6;
                int i7 = key.a;
                iArr[i4 + 2] = i7;
                double d = i7 / 100.0f;
                this.j[0].getPos(d, this.p);
                this.f.g(d, this.o, this.p, fArr, 0);
                iArr[i4 + 3] = Float.floatToIntBits(fArr[0]);
                int i8 = i4 + 4;
                iArr[i8] = Float.floatToIntBits(fArr[1]);
                if (key instanceof KeyPosition) {
                    KeyPosition keyPosition = (KeyPosition) key;
                    iArr[i4 + 5] = keyPosition.o;
                    iArr[i4 + 6] = Float.floatToIntBits(keyPosition.k);
                    i8 = i4 + 7;
                    iArr[i8] = Float.floatToIntBits(keyPosition.l);
                }
                int i9 = i8 + 1;
                iArr[i4] = i9 - i4;
                i3++;
                i4 = i9;
            }
            i2 = i5;
        }
        return i3;
    }

    public int getKeyFramePositions(int[] iArr, float[] fArr) {
        ArrayList arrayList = this.w;
        int size = arrayList.size();
        int i = 0;
        int i2 = 0;
        int i3 = 0;
        while (i2 < size) {
            int i4 = i2 + 1;
            Key key = (Key) arrayList.get(i2);
            int i5 = key.a;
            iArr[i] = (key.mType * 1000) + i5;
            double d = i5 / 100.0f;
            this.j[0].getPos(d, this.p);
            this.f.g(d, this.o, this.p, fArr, i3);
            i3 += 2;
            i2 = i4;
            i++;
        }
        return i;
    }

    public float getStartHeight() {
        return this.f.h;
    }

    public float getStartWidth() {
        return this.f.g;
    }

    public float getStartX() {
        return this.f.e;
    }

    public float getStartY() {
        return this.f.f;
    }

    public int getTransformPivotTarget() {
        return this.C;
    }

    public View getView() {
        return this.b;
    }

    public void remeasure() {
        this.d = true;
    }

    public void setDrawPath(int i) {
        this.f.b = i;
    }

    public void setPathMotionArc(int i) {
        this.B = i;
    }

    public void setStartState(ViewState viewState, View view, int i, int i2, int i3) {
        w11 w11Var = this.f;
        w11Var.c = qf.HUE_RED;
        w11Var.d = qf.HUE_RED;
        Rect rect = new Rect();
        if (i == 1) {
            int i4 = viewState.left + viewState.right;
            rect.left = ((viewState.top + viewState.bottom) - viewState.width()) / 2;
            rect.top = i2 - ((viewState.height() + i4) / 2);
            rect.right = viewState.width() + rect.left;
            rect.bottom = viewState.height() + rect.top;
        } else if (i == 2) {
            int i5 = viewState.left + viewState.right;
            rect.left = i3 - ((viewState.width() + (viewState.top + viewState.bottom)) / 2);
            rect.top = (i5 - viewState.height()) / 2;
            rect.right = viewState.width() + rect.left;
            rect.bottom = viewState.height() + rect.top;
        }
        w11Var.i(rect.left, rect.top, rect.width(), rect.height());
        float f = viewState.rotation;
        m11 m11Var = this.h;
        m11Var.getClass();
        rect.width();
        rect.height();
        m11Var.e(view);
        m11Var.j = Float.NaN;
        m11Var.k = Float.NaN;
        if (i == 1) {
            m11Var.f = f - 90.0f;
        } else {
            if (i != 2) {
                return;
            }
            m11Var.f = f + 90.0f;
        }
    }

    public void setTransformPivotTarget(int i) {
        this.C = i;
        this.D = null;
    }

    public void setView(View view) {
        this.b = view;
        this.c = view.getId();
        ViewGroup.LayoutParams layoutParams = view.getLayoutParams();
        if (layoutParams instanceof ConstraintLayout.LayoutParams) {
            ((ConstraintLayout.LayoutParams) layoutParams).getConstraintTag();
        }
    }

    public void setup(int i, int i2, float f, long j) {
        m11 m11Var;
        ArrayList arrayList;
        HashSet hashSet;
        HashSet hashSet2;
        String[] strArr;
        Iterator it;
        double d;
        char c;
        int i3;
        ConstraintAttribute constraintAttribute;
        Iterator it2;
        ViewTimeCycle viewTimeCycleMakeSpline;
        ConstraintAttribute constraintAttribute2;
        Integer num;
        HashSet hashSet3;
        ViewSpline viewSplineMakeSpline;
        ConstraintAttribute constraintAttribute3;
        m11 m11Var2;
        m11 m11Var3;
        int i4;
        int i5;
        float fMin;
        float fG;
        new HashSet();
        HashSet hashSet4 = new HashSet();
        HashSet<String> hashSet5 = new HashSet();
        HashSet hashSet6 = new HashSet();
        HashMap<String, Integer> map = new HashMap<>();
        int i6 = this.B;
        int i7 = Key.UNSET;
        w11 w11Var = this.f;
        if (i6 != i7) {
            w11Var.j = i6;
        }
        m11 m11Var4 = this.h;
        float f2 = m11Var4.d;
        m11 m11Var5 = this.i;
        if (m11.g(f2, m11Var5.d)) {
            hashSet5.add("alpha");
        }
        if (m11.g(m11Var4.e, m11Var5.e)) {
            hashSet5.add("elevation");
        }
        int i8 = m11Var4.b;
        int i9 = m11Var5.b;
        if (i8 != i9 && m11Var4.a == 0 && (i8 == 0 || i9 == 0)) {
            hashSet5.add("alpha");
        }
        if (m11.g(m11Var4.f, m11Var5.f)) {
            hashSet5.add(Key.ROTATION);
        }
        if (!Float.isNaN(m11Var4.o) || !Float.isNaN(m11Var5.o)) {
            hashSet5.add("transitionPathRotate");
        }
        if (!Float.isNaN(m11Var4.p) || !Float.isNaN(m11Var5.p)) {
            hashSet5.add("progress");
        }
        if (m11.g(m11Var4.g, m11Var5.g)) {
            hashSet5.add("rotationX");
        }
        if (m11.g(m11Var4.rotationY, m11Var5.rotationY)) {
            hashSet5.add("rotationY");
        }
        if (m11.g(m11Var4.j, m11Var5.j)) {
            hashSet5.add(Key.PIVOT_X);
        }
        if (m11.g(m11Var4.k, m11Var5.k)) {
            hashSet5.add(Key.PIVOT_Y);
        }
        if (m11.g(m11Var4.h, m11Var5.h)) {
            hashSet5.add("scaleX");
        }
        if (m11.g(m11Var4.i, m11Var5.i)) {
            hashSet5.add("scaleY");
        }
        if (m11.g(m11Var4.l, m11Var5.l)) {
            hashSet5.add("translationX");
        }
        if (m11.g(m11Var4.m, m11Var5.m)) {
            hashSet5.add("translationY");
        }
        if (m11.g(m11Var4.n, m11Var5.n)) {
            hashSet5.add("translationZ");
        }
        w11 w11Var2 = this.g;
        ArrayList arrayList2 = this.u;
        ArrayList arrayList3 = this.w;
        int i10 = 0;
        if (arrayList3 != null) {
            int size = arrayList3.size();
            int i11 = 0;
            ArrayList arrayList4 = null;
            while (i11 < size) {
                Object obj = arrayList3.get(i11);
                int i12 = i11 + 1;
                Key key = (Key) obj;
                if (key instanceof KeyPosition) {
                    KeyPosition keyPosition = (KeyPosition) key;
                    w11 w11Var3 = new w11();
                    w11Var3.b = i10;
                    w11Var3.i = Float.NaN;
                    int i13 = Key.UNSET;
                    w11Var3.j = i13;
                    w11Var3.k = i13;
                    w11Var3.l = Float.NaN;
                    w11Var3.m = null;
                    w11Var3.n = new LinkedHashMap();
                    w11Var3.o = 0;
                    i4 = i12;
                    w11Var3.p = new double[18];
                    w11Var3.q = new double[18];
                    if (w11Var.k != Key.UNSET) {
                        float f3 = keyPosition.a / 100.0f;
                        w11Var3.c = f3;
                        w11Var3.b = keyPosition.h;
                        w11Var3.o = keyPosition.o;
                        float f4 = Float.isNaN(keyPosition.i) ? f3 : keyPosition.i;
                        i5 = size;
                        float f5 = Float.isNaN(keyPosition.j) ? f3 : keyPosition.j;
                        m11Var3 = m11Var5;
                        float f6 = w11Var2.g;
                        float f7 = w11Var.g;
                        float f8 = f6 - f7;
                        float f9 = w11Var2.h;
                        float f10 = w11Var.h;
                        w11Var3.d = w11Var3.c;
                        w11Var3.g = (int) ((f8 * f4) + f7);
                        w11Var3.h = (int) (((f9 - f10) * f5) + f10);
                        int i14 = keyPosition.o;
                        m11Var2 = m11Var4;
                        float f11 = keyPosition.k;
                        if (i14 != 2) {
                            float f12 = Float.isNaN(f11) ? f3 : keyPosition.k;
                            float f13 = w11Var2.e;
                            float f14 = w11Var.e;
                            w11Var3.e = b2.g(f13, f14, f12, f14);
                            if (!Float.isNaN(keyPosition.l)) {
                                f3 = keyPosition.l;
                            }
                            float f15 = w11Var2.f;
                            float f16 = w11Var.f;
                            w11Var3.f = b2.g(f15, f16, f3, f16);
                        } else {
                            if (Float.isNaN(f11)) {
                                float f17 = w11Var2.e;
                                float f18 = w11Var.e;
                                fMin = b2.g(f17, f18, f3, f18);
                            } else {
                                fMin = keyPosition.k * Math.min(f5, f4);
                            }
                            w11Var3.e = fMin;
                            if (Float.isNaN(keyPosition.l)) {
                                float f19 = w11Var2.f;
                                float f20 = w11Var.f;
                                fG = b2.g(f19, f20, f3, f20);
                            } else {
                                fG = keyPosition.l;
                            }
                            w11Var3.f = fG;
                        }
                        w11Var3.k = w11Var.k;
                        w11Var3.a = Easing.getInterpolator(keyPosition.f);
                        w11Var3.j = keyPosition.g;
                    } else {
                        m11Var2 = m11Var4;
                        m11Var3 = m11Var5;
                        i5 = size;
                        int i15 = keyPosition.o;
                        int i16 = keyPosition.a;
                        if (i15 == 1) {
                            float f21 = i16 / 100.0f;
                            w11Var3.c = f21;
                            w11Var3.b = keyPosition.h;
                            float f22 = Float.isNaN(keyPosition.i) ? f21 : keyPosition.i;
                            float f23 = Float.isNaN(keyPosition.j) ? f21 : keyPosition.j;
                            float f24 = w11Var2.g - w11Var.g;
                            float f25 = f21;
                            float f26 = w11Var2.h - w11Var.h;
                            w11Var3.d = w11Var3.c;
                            if (!Float.isNaN(keyPosition.k)) {
                                f25 = keyPosition.k;
                            }
                            float f27 = w11Var.e;
                            float f28 = w11Var.g;
                            float f29 = (f28 / 2.0f) + f27;
                            float f30 = w11Var.f;
                            float f31 = w11Var.h;
                            float f32 = ((w11Var2.g / 2.0f) + w11Var2.e) - f29;
                            float f33 = ((w11Var2.h / 2.0f) + w11Var2.f) - ((f31 / 2.0f) + f30);
                            float f34 = f32 * f25;
                            float f35 = f24 * f22;
                            float f36 = f35 / 2.0f;
                            w11Var3.e = (int) ((f27 + f34) - f36);
                            float f37 = f25 * f33;
                            float f38 = f26 * f23;
                            float f39 = f38 / 2.0f;
                            w11Var3.f = (int) ((f30 + f37) - f39);
                            w11Var3.g = (int) (f28 + f35);
                            w11Var3.h = (int) (f31 + f38);
                            float f40 = Float.isNaN(keyPosition.l) ? qf.HUE_RED : keyPosition.l;
                            float f41 = (-f33) * f40;
                            float f42 = f32 * f40;
                            w11Var3.o = 1;
                            float f43 = (int) ((w11Var.e + f34) - f36);
                            float f44 = (int) ((w11Var.f + f37) - f39);
                            w11Var3.e = f43 + f41;
                            w11Var3.f = f44 + f42;
                            w11Var3.k = w11Var3.k;
                            w11Var3.a = Easing.getInterpolator(keyPosition.f);
                            w11Var3.j = keyPosition.g;
                        } else if (i15 == 2) {
                            float f45 = i16 / 100.0f;
                            w11Var3.c = f45;
                            w11Var3.b = keyPosition.h;
                            float f46 = Float.isNaN(keyPosition.i) ? f45 : keyPosition.i;
                            float f47 = Float.isNaN(keyPosition.j) ? f45 : keyPosition.j;
                            float f48 = w11Var2.g;
                            float f49 = w11Var.g;
                            float f50 = f48 - f49;
                            float f51 = w11Var2.h;
                            float f52 = w11Var.h;
                            float f53 = f51 - f52;
                            w11Var3.d = w11Var3.c;
                            float f54 = w11Var.e;
                            float f55 = (f49 / 2.0f) + f54;
                            float f56 = w11Var.f;
                            float f57 = (f48 / 2.0f) + w11Var2.e;
                            float f58 = ((f51 / 2.0f) + w11Var2.f) - ((f52 / 2.0f) + f56);
                            float f59 = f50 * f46;
                            w11Var3.e = (int) ((((f57 - f55) * f45) + f54) - (f59 / 2.0f));
                            float f60 = f53 * f47;
                            w11Var3.f = (int) (((f58 * f45) + f56) - (f60 / 2.0f));
                            w11Var3.g = (int) (f49 + f59);
                            w11Var3.h = (int) (f52 + f60);
                            w11Var3.o = 2;
                            if (!Float.isNaN(keyPosition.k)) {
                                w11Var3.e = (int) (keyPosition.k * (i - ((int) w11Var3.g)));
                            }
                            if (!Float.isNaN(keyPosition.l)) {
                                w11Var3.f = (int) (keyPosition.l * (i2 - ((int) w11Var3.h)));
                            }
                            w11Var3.k = w11Var3.k;
                            w11Var3.a = Easing.getInterpolator(keyPosition.f);
                            w11Var3.j = keyPosition.g;
                        } else if (i15 != 3) {
                            float f61 = i16 / 100.0f;
                            w11Var3.c = f61;
                            w11Var3.b = keyPosition.h;
                            float f62 = Float.isNaN(keyPosition.i) ? f61 : keyPosition.i;
                            float f63 = Float.isNaN(keyPosition.j) ? f61 : keyPosition.j;
                            float f64 = w11Var2.g;
                            float f65 = w11Var.g;
                            float f66 = f64 - f65;
                            float f67 = w11Var2.h;
                            float f68 = w11Var.h;
                            float f69 = f67 - f68;
                            w11Var3.d = w11Var3.c;
                            float f70 = w11Var.e;
                            float f71 = (f65 / 2.0f) + f70;
                            float f72 = w11Var.f;
                            float f73 = ((f64 / 2.0f) + w11Var2.e) - f71;
                            float f74 = ((f67 / 2.0f) + w11Var2.f) - ((f68 / 2.0f) + f72);
                            float f75 = f66 * f62;
                            float f76 = f75 / 2.0f;
                            w11Var3.e = (int) (((f73 * f61) + f70) - f76);
                            float f77 = f69 * f63;
                            float f78 = f77 / 2.0f;
                            w11Var3.f = (int) (((f74 * f61) + f72) - f78);
                            w11Var3.g = (int) (f65 + f75);
                            w11Var3.h = (int) (f68 + f77);
                            float f79 = Float.isNaN(keyPosition.k) ? f61 : keyPosition.k;
                            float f80 = Float.isNaN(keyPosition.n) ? qf.HUE_RED : keyPosition.n;
                            float f81 = f79;
                            float f82 = Float.isNaN(keyPosition.l) ? f61 : keyPosition.l;
                            float f83 = Float.isNaN(keyPosition.m) ? qf.HUE_RED : keyPosition.m;
                            w11Var3.o = 0;
                            w11Var3.e = (int) (((f83 * f74) + ((f81 * f73) + w11Var.e)) - f76);
                            w11Var3.f = (int) (((f74 * f82) + ((f73 * f80) + w11Var.f)) - f78);
                            w11Var3.a = Easing.getInterpolator(keyPosition.f);
                            w11Var3.j = keyPosition.g;
                        } else {
                            float f84 = i16 / 100.0f;
                            w11Var3.c = f84;
                            w11Var3.b = keyPosition.h;
                            float f85 = Float.isNaN(keyPosition.i) ? f84 : keyPosition.i;
                            float f86 = Float.isNaN(keyPosition.j) ? f84 : keyPosition.j;
                            float f87 = w11Var2.g;
                            float f88 = w11Var.g;
                            float f89 = f87 - f88;
                            float f90 = w11Var2.h;
                            float f91 = w11Var.h;
                            float f92 = f90 - f91;
                            w11Var3.d = w11Var3.c;
                            float f93 = w11Var.e;
                            float f94 = (f88 / 2.0f) + f93;
                            float f95 = w11Var.f;
                            float f96 = (f91 / 2.0f) + f95;
                            float f97 = (f87 / 2.0f) + w11Var2.e;
                            float f98 = (f90 / 2.0f) + w11Var2.f;
                            if (f94 > f97) {
                                f94 = f97;
                                f97 = f94;
                            }
                            if (f96 <= f98) {
                                f96 = f98;
                                f98 = f96;
                            }
                            float f99 = f97 - f94;
                            float f100 = f96 - f98;
                            float f101 = f89 * f85;
                            float f102 = f101 / 2.0f;
                            w11Var3.e = (int) (((f99 * f84) + f93) - f102);
                            float f103 = f92 * f86;
                            float f104 = f103 / 2.0f;
                            w11Var3.f = (int) (((f100 * f84) + f95) - f104);
                            w11Var3.g = (int) (f88 + f101);
                            w11Var3.h = (int) (f91 + f103);
                            float f105 = Float.isNaN(keyPosition.k) ? f84 : keyPosition.k;
                            float f106 = Float.isNaN(keyPosition.n) ? qf.HUE_RED : keyPosition.n;
                            float f107 = f105;
                            float f108 = Float.isNaN(keyPosition.l) ? f84 : keyPosition.l;
                            float f109 = Float.isNaN(keyPosition.m) ? qf.HUE_RED : keyPosition.m;
                            w11Var3.o = 0;
                            w11Var3.e = (int) (((f109 * f100) + ((f107 * f99) + w11Var.e)) - f102);
                            w11Var3.f = (int) (((f100 * f108) + ((f99 * f106) + w11Var.f)) - f104);
                            w11Var3.a = Easing.getInterpolator(keyPosition.f);
                            w11Var3.j = keyPosition.g;
                        }
                    }
                    int iBinarySearch = Collections.binarySearch(arrayList2, w11Var3);
                    if (iBinarySearch == 0) {
                        Log.e("MotionController", " KeyPath position \"" + w11Var3.d + "\" outside of range");
                    }
                    arrayList2.add((-iBinarySearch) - 1, w11Var3);
                    int i17 = keyPosition.e;
                    if (i17 != Key.UNSET) {
                        this.e = i17;
                    }
                } else {
                    m11Var2 = m11Var4;
                    m11Var3 = m11Var5;
                    i4 = i12;
                    i5 = size;
                    if (key instanceof KeyCycle) {
                        key.getAttributeNames(hashSet6);
                    } else if (key instanceof KeyTimeCycle) {
                        key.getAttributeNames(hashSet4);
                    } else if (key instanceof KeyTrigger) {
                        ArrayList arrayList5 = arrayList4 == null ? new ArrayList() : arrayList4;
                        arrayList5.add((KeyTrigger) key);
                        arrayList4 = arrayList5;
                    } else {
                        key.setInterpolation(map);
                        key.getAttributeNames(hashSet5);
                    }
                }
                i11 = i4;
                size = i5;
                m11Var5 = m11Var3;
                m11Var4 = m11Var2;
                i10 = 0;
            }
            m11Var = m11Var4;
            arrayList = arrayList4;
        } else {
            m11Var = m11Var4;
            arrayList = null;
        }
        m11 m11Var6 = m11Var5;
        if (arrayList != null) {
            this.A = (KeyTrigger[]) arrayList.toArray(new KeyTrigger[0]);
        }
        if (hashSet5.isEmpty()) {
            hashSet = hashSet4;
            hashSet2 = hashSet6;
        } else {
            this.y = new HashMap();
            for (String str : hashSet5) {
                if (str.startsWith("CUSTOM,")) {
                    SparseArray sparseArray = new SparseArray();
                    String str2 = str.split(",")[1];
                    int size2 = arrayList3.size();
                    int i18 = 0;
                    while (i18 < size2) {
                        Object obj2 = arrayList3.get(i18);
                        int i19 = i18 + 1;
                        Key key2 = (Key) obj2;
                        HashSet hashSet7 = hashSet6;
                        HashMap map2 = key2.d;
                        if (map2 != null && (constraintAttribute3 = (ConstraintAttribute) map2.get(str2)) != null) {
                            sparseArray.append(key2.a, constraintAttribute3);
                        }
                        i18 = i19;
                        hashSet6 = hashSet7;
                    }
                    hashSet3 = hashSet6;
                    viewSplineMakeSpline = ViewSpline.makeCustomSpline(str, (SparseArray<ConstraintAttribute>) sparseArray);
                } else {
                    hashSet3 = hashSet6;
                    viewSplineMakeSpline = ViewSpline.makeSpline(str);
                }
                if (viewSplineMakeSpline != null) {
                    viewSplineMakeSpline.setType(str);
                    this.y.put(str, viewSplineMakeSpline);
                }
                hashSet4 = hashSet4;
                hashSet6 = hashSet3;
            }
            hashSet = hashSet4;
            hashSet2 = hashSet6;
            if (arrayList3 != null) {
                int size3 = arrayList3.size();
                int i20 = 0;
                while (i20 < size3) {
                    Object obj3 = arrayList3.get(i20);
                    i20++;
                    Key key3 = (Key) obj3;
                    if (key3 instanceof KeyAttributes) {
                        key3.addValues(this.y);
                    }
                }
            }
            m11Var.b(this.y, 0);
            m11Var6.b(this.y, 100);
            for (String str3 : this.y.keySet()) {
                int iIntValue = (!map.containsKey(str3) || (num = map.get(str3)) == null) ? 0 : num.intValue();
                SplineSet splineSet = (SplineSet) this.y.get(str3);
                if (splineSet != null) {
                    splineSet.setup(iIntValue);
                }
            }
        }
        if (!hashSet.isEmpty()) {
            if (this.x == null) {
                this.x = new HashMap();
            }
            Iterator it3 = hashSet.iterator();
            while (it3.hasNext()) {
                String str4 = (String) it3.next();
                if (!this.x.containsKey(str4)) {
                    if (str4.startsWith("CUSTOM,")) {
                        SparseArray sparseArray2 = new SparseArray();
                        String str5 = str4.split(",")[1];
                        int size4 = arrayList3.size();
                        int i21 = 0;
                        while (i21 < size4) {
                            Object obj4 = arrayList3.get(i21);
                            i21++;
                            Key key4 = (Key) obj4;
                            Iterator it4 = it3;
                            HashMap map3 = key4.d;
                            if (map3 != null && (constraintAttribute2 = (ConstraintAttribute) map3.get(str5)) != null) {
                                sparseArray2.append(key4.a, constraintAttribute2);
                            }
                            it3 = it4;
                        }
                        it2 = it3;
                        viewTimeCycleMakeSpline = ViewTimeCycle.makeCustomSpline(str4, sparseArray2);
                    } else {
                        it2 = it3;
                        viewTimeCycleMakeSpline = ViewTimeCycle.makeSpline(str4, j);
                    }
                    if (viewTimeCycleMakeSpline != null) {
                        viewTimeCycleMakeSpline.setType(str4);
                        this.x.put(str4, viewTimeCycleMakeSpline);
                    }
                    it3 = it2;
                }
            }
            if (arrayList3 != null) {
                int size5 = arrayList3.size();
                int i22 = 0;
                while (i22 < size5) {
                    Object obj5 = arrayList3.get(i22);
                    i22++;
                    Key key5 = (Key) obj5;
                    if (key5 instanceof KeyTimeCycle) {
                        ((KeyTimeCycle) key5).addTimeValues(this.x);
                    }
                }
            }
            for (String str6 : this.x.keySet()) {
                ((ViewTimeCycle) this.x.get(str6)).setup(map.containsKey(str6) ? map.get(str6).intValue() : 0);
            }
        }
        int size6 = arrayList2.size();
        int i23 = size6 + 2;
        w11[] w11VarArr = new w11[i23];
        w11VarArr[0] = w11Var;
        w11VarArr[size6 + 1] = w11Var2;
        if (arrayList2.size() > 0 && this.e == -1) {
            this.e = 0;
        }
        int size7 = arrayList2.size();
        int i24 = 1;
        int i25 = 0;
        while (i25 < size7) {
            Object obj6 = arrayList2.get(i25);
            i25++;
            w11VarArr[i24] = (w11) obj6;
            i24++;
        }
        HashSet hashSet8 = new HashSet();
        for (String str7 : w11Var2.n.keySet()) {
            if (w11Var.n.containsKey(str7)) {
                if (!hashSet5.contains("CUSTOM," + str7)) {
                    hashSet8.add(str7);
                }
            }
        }
        String[] strArr2 = (String[]) hashSet8.toArray(new String[0]);
        this.r = strArr2;
        this.s = new int[strArr2.length];
        int i26 = 0;
        while (true) {
            strArr = this.r;
            if (i26 >= strArr.length) {
                break;
            }
            String str8 = strArr[i26];
            this.s[i26] = 0;
            for (int i27 = 0; i27 < i23; i27++) {
                if (w11VarArr[i27].n.containsKey(str8) && (constraintAttribute = (ConstraintAttribute) w11VarArr[i27].n.get(str8)) != null) {
                    int[] iArr = this.s;
                    iArr[i26] = constraintAttribute.numberOfInterpolatedValues() + iArr[i26];
                    break;
                }
            }
            i26++;
        }
        boolean z = w11VarArr[0].j != Key.UNSET;
        int length = 18 + strArr.length;
        boolean[] zArr = new boolean[length];
        int i28 = 1;
        while (i28 < i23) {
            w11 w11Var4 = w11VarArr[i28];
            w11 w11Var5 = w11VarArr[i28 - 1];
            boolean zE = w11.e(w11Var4.e, w11Var5.e);
            boolean zE2 = w11.e(w11Var4.f, w11Var5.f);
            boolean z2 = z;
            zArr[0] = w11.e(w11Var4.d, w11Var5.d) | zArr[0];
            boolean z3 = zE | zE2 | z2;
            zArr[1] = zArr[1] | z3;
            zArr[2] = zArr[2] | z3;
            zArr[3] = zArr[3] | w11.e(w11Var4.g, w11Var5.g);
            zArr[4] = zArr[4] | w11.e(w11Var4.h, w11Var5.h);
            i28++;
            z = z2;
        }
        int i29 = 0;
        for (int i30 = 1; i30 < length; i30++) {
            if (zArr[i30]) {
                i29++;
            }
        }
        this.o = new int[i29];
        int iMax = Math.max(2, i29);
        this.p = new double[iMax];
        this.q = new double[iMax];
        int i31 = 0;
        for (int i32 = 1; i32 < length; i32++) {
            if (zArr[i32]) {
                this.o[i31] = i32;
                i31++;
            }
        }
        int[] iArr2 = {i23, this.o.length};
        Class cls = Double.TYPE;
        double[][] dArr = (double[][]) Array.newInstance((Class<?>) cls, iArr2);
        double[] dArr2 = new double[i23];
        int i33 = 0;
        while (i33 < i23) {
            w11 w11Var6 = w11VarArr[i33];
            double[] dArr3 = dArr[i33];
            int[] iArr3 = this.o;
            w11[] w11VarArr2 = w11VarArr;
            int i34 = i33;
            float[] fArr = {w11Var6.d, w11Var6.e, w11Var6.f, w11Var6.g, w11Var6.h, w11Var6.i};
            int i35 = 0;
            for (int i36 : iArr3) {
                if (i36 < 6) {
                    dArr3[i35] = fArr[i36];
                    i35++;
                }
            }
            dArr2[i34] = w11VarArr2[i34].c;
            i33 = i34 + 1;
            w11VarArr = w11VarArr2;
        }
        w11[] w11VarArr3 = w11VarArr;
        int i37 = 0;
        while (true) {
            int[] iArr4 = this.o;
            if (i37 >= iArr4.length) {
                break;
            }
            if (iArr4[i37] < 6) {
                String strS = b2.s(new StringBuilder(), w11.r[this.o[i37]], " [");
                for (int i38 = 0; i38 < i23; i38++) {
                    strS = strS + dArr[i38][i37];
                }
            }
            i37++;
        }
        this.j = new CurveFit[this.r.length + 1];
        int i39 = 0;
        while (true) {
            String[] strArr3 = this.r;
            if (i39 >= strArr3.length) {
                break;
            }
            String str9 = strArr3[i39];
            int i40 = 0;
            int i41 = 0;
            double[] dArr4 = null;
            double[][] dArr5 = null;
            while (i40 < i23) {
                if (w11VarArr3[i40].n.containsKey(str9)) {
                    if (dArr5 == null) {
                        dArr4 = new double[i23];
                        ConstraintAttribute constraintAttribute4 = (ConstraintAttribute) w11VarArr3[i40].n.get(str9);
                        dArr5 = (double[][]) Array.newInstance((Class<?>) cls, i23, constraintAttribute4 == null ? 0 : constraintAttribute4.numberOfInterpolatedValues());
                    }
                    w11 w11Var7 = w11VarArr3[i40];
                    double[] dArr6 = dArr4;
                    double[][] dArr7 = dArr5;
                    dArr6[i41] = w11Var7.c;
                    double[] dArr8 = dArr7[i41];
                    ConstraintAttribute constraintAttribute5 = (ConstraintAttribute) w11Var7.n.get(str9);
                    if (constraintAttribute5 != null) {
                        if (constraintAttribute5.numberOfInterpolatedValues() == 1) {
                            dArr8[0] = constraintAttribute5.getValueToInterpolate();
                        } else {
                            int iNumberOfInterpolatedValues = constraintAttribute5.numberOfInterpolatedValues();
                            float[] fArr2 = new float[iNumberOfInterpolatedValues];
                            constraintAttribute5.getValuesToInterpolate(fArr2);
                            int i42 = 0;
                            int i43 = 0;
                            while (i42 < iNumberOfInterpolatedValues) {
                                double[] dArr9 = dArr8;
                                dArr9[i43] = fArr2[i42];
                                i42++;
                                dArr8 = dArr9;
                                i43++;
                                i39 = i39;
                            }
                        }
                    }
                    i3 = i39;
                    i41++;
                    dArr4 = dArr6;
                    dArr5 = dArr7;
                } else {
                    i3 = i39;
                }
                i40++;
                i39 = i3;
            }
            int i44 = i39;
            double[] dArrCopyOf = Arrays.copyOf(dArr4, i41);
            double[][] dArr10 = (double[][]) Arrays.copyOf(dArr5, i41);
            int i45 = i44 + 1;
            this.j[i45] = CurveFit.get(this.e, dArrCopyOf, dArr10);
            i39 = i45;
        }
        this.j[0] = CurveFit.get(this.e, dArr2, dArr);
        if (w11VarArr3[0].j != Key.UNSET) {
            int[] iArr5 = new int[i23];
            double[] dArr11 = new double[i23];
            double[][] dArr12 = (double[][]) Array.newInstance((Class<?>) cls, i23, 2);
            for (int i46 = 0; i46 < i23; i46++) {
                w11 w11Var8 = w11VarArr3[i46];
                iArr5[i46] = w11Var8.j;
                dArr11[i46] = w11Var8.c;
                double[] dArr13 = dArr12[i46];
                dArr13[0] = w11Var8.e;
                dArr13[1] = w11Var8.f;
            }
            this.k = CurveFit.getArc(iArr5, dArr11, dArr12);
        }
        this.z = new HashMap();
        if (arrayList3 != null) {
            Iterator it5 = hashSet2.iterator();
            float f110 = Float.NaN;
            while (it5.hasNext()) {
                String str10 = (String) it5.next();
                ViewOscillator viewOscillatorMakeSpline = ViewOscillator.makeSpline(str10);
                if (viewOscillatorMakeSpline != null) {
                    if (viewOscillatorMakeSpline.variesByPath() && Float.isNaN(f110)) {
                        float[] fArr3 = new float[2];
                        double d2 = 0.0d;
                        double d3 = 0.0d;
                        int i47 = 0;
                        float fHypot = qf.HUE_RED;
                        while (i47 < 100) {
                            float f111 = i47 * 0.01010101f;
                            Iterator it6 = it5;
                            float[] fArr4 = fArr3;
                            double d4 = f111;
                            Easing easing = w11Var.a;
                            int size8 = arrayList2.size();
                            int i48 = 0;
                            float f112 = Float.NaN;
                            float f113 = qf.HUE_RED;
                            while (i48 < size8) {
                                Object obj7 = arrayList2.get(i48);
                                int i49 = i48 + 1;
                                int i50 = size8;
                                w11 w11Var9 = (w11) obj7;
                                Easing easing2 = w11Var9.a;
                                if (easing2 != null) {
                                    float f114 = w11Var9.c;
                                    if (f114 < f111) {
                                        f113 = f114;
                                        easing = easing2;
                                    } else if (Float.isNaN(f112)) {
                                        f112 = w11Var9.c;
                                    }
                                }
                                size8 = i50;
                                i48 = i49;
                            }
                            if (easing != null) {
                                if (Float.isNaN(f112)) {
                                    f112 = 1.0f;
                                }
                                float f115 = f112 - f113;
                                d = (((float) easing.get((f111 - f113) / f115)) * f115) + f113;
                            } else {
                                d = d4;
                            }
                            this.j[0].getPos(d, this.p);
                            this.f.g(d, this.o, this.p, fArr4, 0);
                            if (i47 > 0) {
                                c = 0;
                                fHypot += (float) Math.hypot(d3 - ((double) fArr4[1]), d2 - ((double) fArr4[0]));
                            } else {
                                c = 0;
                            }
                            d2 = fArr4[c];
                            d3 = fArr4[1];
                            i47++;
                            it5 = it6;
                            fArr3 = fArr4;
                        }
                        it = it5;
                        f110 = fHypot;
                    } else {
                        it = it5;
                    }
                    viewOscillatorMakeSpline.setType(str10);
                    this.z.put(str10, viewOscillatorMakeSpline);
                    it5 = it;
                }
            }
            int size9 = arrayList3.size();
            int i51 = 0;
            while (i51 < size9) {
                Object obj8 = arrayList3.get(i51);
                i51++;
                Key key6 = (Key) obj8;
                if (key6 instanceof KeyCycle) {
                    ((KeyCycle) key6).addCycleValues(this.z);
                }
            }
            Iterator it7 = this.z.values().iterator();
            while (it7.hasNext()) {
                ((ViewOscillator) it7.next()).setup(f110);
            }
        }
    }

    public void setupRelative(MotionController motionController) {
        this.f.k(motionController, motionController.f);
        this.g.k(motionController, motionController.g);
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder(" start: x: ");
        w11 w11Var = this.f;
        sb.append(w11Var.e);
        sb.append(" y: ");
        sb.append(w11Var.f);
        sb.append(" end: x: ");
        w11 w11Var2 = this.g;
        sb.append(w11Var2.e);
        sb.append(" y: ");
        sb.append(w11Var2.f);
        return sb.toString();
    }

    public void setStartState(Rect rect, ConstraintSet constraintSet, int i, int i2) {
        Interpolator interpolatorLoadInterpolator;
        int i3 = constraintSet.mRotate;
        if (i3 != 0) {
            h(rect, this.a, i3, i, i2);
        }
        w11 w11Var = this.f;
        w11Var.c = qf.HUE_RED;
        w11Var.d = qf.HUE_RED;
        g(w11Var);
        w11Var.i(rect.left, rect.top, rect.width(), rect.height());
        ConstraintSet.Constraint parameters = constraintSet.getParameters(this.c);
        w11Var.b(parameters);
        this.l = parameters.motion.mMotionStagger;
        this.h.h(rect, constraintSet, i3, this.c);
        this.C = parameters.transform.transformPivotTarget;
        ConstraintSet.Motion motion = parameters.motion;
        this.E = motion.mQuantizeMotionSteps;
        this.F = motion.mQuantizeMotionPhase;
        Context context = this.b.getContext();
        ConstraintSet.Motion motion2 = parameters.motion;
        int i4 = motion2.mQuantizeInterpolatorType;
        String str = motion2.mQuantizeInterpolatorString;
        int i5 = motion2.mQuantizeInterpolatorID;
        if (i4 == -2) {
            interpolatorLoadInterpolator = AnimationUtils.loadInterpolator(context, i5);
        } else if (i4 == -1) {
            interpolatorLoadInterpolator = new o11(Easing.getInterpolator(str), (byte) 0);
        } else if (i4 == 0) {
            interpolatorLoadInterpolator = new AccelerateDecelerateInterpolator();
        } else if (i4 == 1) {
            interpolatorLoadInterpolator = new AccelerateInterpolator();
        } else if (i4 == 2) {
            interpolatorLoadInterpolator = new DecelerateInterpolator();
        } else if (i4 != 4) {
            interpolatorLoadInterpolator = i4 != 5 ? null : new OvershootInterpolator();
        } else {
            interpolatorLoadInterpolator = new BounceInterpolator();
        }
        this.G = interpolatorLoadInterpolator;
    }
}
