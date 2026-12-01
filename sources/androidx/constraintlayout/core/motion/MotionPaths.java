package androidx.constraintlayout.core.motion;

import androidx.constraintlayout.core.motion.key.MotionKeyPosition;
import androidx.constraintlayout.core.motion.utils.CurveFit;
import androidx.constraintlayout.core.motion.utils.Easing;
import androidx.constraintlayout.core.state.WidgetFrame;
import androidx.constraintlayout.core.widgets.ConstraintWidget;
import defpackage.b2;
import defpackage.qf;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class MotionPaths implements Comparable<MotionPaths> {
    public static final int CARTESIAN = 0;
    public static final boolean DEBUG = false;
    public static final boolean OLD_WAY = false;
    public static final int PERPENDICULAR = 1;
    public static final int SCREEN = 2;
    public static final String TAG = "MotionPaths";
    public static final String[] s = {"position", "x", "y", "width", "height", "pathRotate"};
    public Easing a;
    public int b;
    public float c;
    public float d;
    public float e;
    public float f;
    public float g;
    public float h;
    public float i;
    public float j;
    public int k;
    public String l;
    public float m;
    public String mId;
    public Motion n;
    public final HashMap o;
    public final int p;
    public double[] q;
    public double[] r;

    public MotionPaths(int i, int i2, MotionKeyPosition motionKeyPosition, MotionPaths motionPaths, MotionPaths motionPaths2) {
        float fMin;
        float fG;
        this.b = 0;
        this.i = Float.NaN;
        this.j = Float.NaN;
        this.k = -1;
        this.l = null;
        this.m = Float.NaN;
        this.n = null;
        this.o = new HashMap();
        this.p = 0;
        this.q = new double[18];
        this.r = new double[18];
        if (motionPaths.l != null) {
            float f = motionKeyPosition.mFramePosition / 100.0f;
            this.c = f;
            this.b = motionKeyPosition.mDrawPath;
            this.p = motionKeyPosition.mPositionType;
            float f2 = Float.isNaN(motionKeyPosition.mPercentWidth) ? f : motionKeyPosition.mPercentWidth;
            float f3 = Float.isNaN(motionKeyPosition.mPercentHeight) ? f : motionKeyPosition.mPercentHeight;
            float f4 = motionPaths2.g;
            float f5 = motionPaths.g;
            float f6 = motionPaths2.h;
            float f7 = motionPaths.h;
            this.d = this.c;
            this.g = (int) (((f4 - f5) * f2) + f5);
            this.h = (int) (((f6 - f7) * f3) + f7);
            int i3 = motionKeyPosition.mPositionType;
            float f8 = motionKeyPosition.mPercentX;
            if (i3 == 1) {
                float f9 = Float.isNaN(f8) ? f : motionKeyPosition.mPercentX;
                float f10 = motionPaths2.e;
                float f11 = motionPaths.e;
                this.e = b2.g(f10, f11, f9, f11);
                f = Float.isNaN(motionKeyPosition.mPercentY) ? f : motionKeyPosition.mPercentY;
                float f12 = motionPaths2.f;
                float f13 = motionPaths.f;
                this.f = b2.g(f12, f13, f, f13);
            } else if (i3 != 2) {
                float f14 = Float.isNaN(f8) ? f : motionKeyPosition.mPercentX;
                float f15 = motionPaths2.e;
                float f16 = motionPaths.e;
                this.e = b2.g(f15, f16, f14, f16);
                f = Float.isNaN(motionKeyPosition.mPercentY) ? f : motionKeyPosition.mPercentY;
                float f17 = motionPaths2.f;
                float f18 = motionPaths.f;
                this.f = b2.g(f17, f18, f, f18);
            } else {
                if (Float.isNaN(f8)) {
                    float f19 = motionPaths2.e;
                    float f20 = motionPaths.e;
                    fMin = b2.g(f19, f20, f, f20);
                } else {
                    fMin = Math.min(f3, f2) * motionKeyPosition.mPercentX;
                }
                this.e = fMin;
                if (Float.isNaN(motionKeyPosition.mPercentY)) {
                    float f21 = motionPaths2.f;
                    float f22 = motionPaths.f;
                    fG = b2.g(f21, f22, f, f22);
                } else {
                    fG = motionKeyPosition.mPercentY;
                }
                this.f = fG;
            }
            this.l = motionPaths.l;
            this.a = Easing.getInterpolator(motionKeyPosition.mTransitionEasing);
            this.k = motionKeyPosition.mPathMotionArc;
            return;
        }
        int i4 = motionKeyPosition.mPositionType;
        if (i4 == 1) {
            float f23 = motionKeyPosition.mFramePosition / 100.0f;
            this.c = f23;
            this.b = motionKeyPosition.mDrawPath;
            float f24 = Float.isNaN(motionKeyPosition.mPercentWidth) ? f23 : motionKeyPosition.mPercentWidth;
            float f25 = Float.isNaN(motionKeyPosition.mPercentHeight) ? f23 : motionKeyPosition.mPercentHeight;
            float f26 = motionPaths2.g - motionPaths.g;
            float f27 = motionPaths2.h - motionPaths.h;
            this.d = this.c;
            f23 = Float.isNaN(motionKeyPosition.mPercentX) ? f23 : motionKeyPosition.mPercentX;
            float f28 = motionPaths.e;
            float f29 = motionPaths.g;
            float f30 = motionPaths.f;
            float f31 = motionPaths.h;
            float f32 = f23;
            float f33 = ((motionPaths2.g / 2.0f) + motionPaths2.e) - ((f29 / 2.0f) + f28);
            float f34 = ((motionPaths2.h / 2.0f) + motionPaths2.f) - ((f31 / 2.0f) + f30);
            float f35 = f33 * f32;
            float f36 = f26 * f24;
            float f37 = f36 / 2.0f;
            this.e = (int) ((f28 + f35) - f37);
            float f38 = f34 * f32;
            float f39 = f27 * f25;
            float f40 = f39 / 2.0f;
            this.f = (int) ((f30 + f38) - f40);
            this.g = (int) (f29 + f36);
            this.h = (int) (f31 + f39);
            float f41 = Float.isNaN(motionKeyPosition.mPercentY) ? qf.HUE_RED : motionKeyPosition.mPercentY;
            this.p = 1;
            float f42 = (int) ((motionPaths.e + f35) - f37);
            float f43 = (int) ((motionPaths.f + f38) - f40);
            this.e = f42 + ((-f34) * f41);
            this.f = f43 + (f33 * f41);
            this.l = this.l;
            this.a = Easing.getInterpolator(motionKeyPosition.mTransitionEasing);
            this.k = motionKeyPosition.mPathMotionArc;
            return;
        }
        int i5 = motionKeyPosition.mFramePosition;
        if (i4 == 2) {
            float f44 = i5 / 100.0f;
            this.c = f44;
            this.b = motionKeyPosition.mDrawPath;
            float f45 = Float.isNaN(motionKeyPosition.mPercentWidth) ? f44 : motionKeyPosition.mPercentWidth;
            float f46 = Float.isNaN(motionKeyPosition.mPercentHeight) ? f44 : motionKeyPosition.mPercentHeight;
            float f47 = motionPaths2.g;
            float f48 = motionPaths.g;
            float f49 = f47 - f48;
            float f50 = motionPaths2.h;
            float f51 = motionPaths.h;
            float f52 = f50 - f51;
            this.d = this.c;
            float f53 = motionPaths.e;
            float f54 = motionPaths.f;
            float f55 = (f47 / 2.0f) + motionPaths2.e;
            float f56 = (f50 / 2.0f) + motionPaths2.f;
            float f57 = f49 * f45;
            this.e = (int) ((((f55 - ((f48 / 2.0f) + f53)) * f44) + f53) - (f57 / 2.0f));
            float f58 = f52 * f46;
            this.f = (int) ((((f56 - ((f51 / 2.0f) + f54)) * f44) + f54) - (f58 / 2.0f));
            this.g = (int) (f48 + f57);
            this.h = (int) (f51 + f58);
            this.p = 2;
            if (!Float.isNaN(motionKeyPosition.mPercentX)) {
                this.e = (int) (motionKeyPosition.mPercentX * (i - ((int) this.g)));
            }
            if (!Float.isNaN(motionKeyPosition.mPercentY)) {
                this.f = (int) (motionKeyPosition.mPercentY * (i2 - ((int) this.h)));
            }
            this.l = this.l;
            this.a = Easing.getInterpolator(motionKeyPosition.mTransitionEasing);
            this.k = motionKeyPosition.mPathMotionArc;
            return;
        }
        float f59 = i5 / 100.0f;
        this.c = f59;
        this.b = motionKeyPosition.mDrawPath;
        float f60 = Float.isNaN(motionKeyPosition.mPercentWidth) ? f59 : motionKeyPosition.mPercentWidth;
        float f61 = Float.isNaN(motionKeyPosition.mPercentHeight) ? f59 : motionKeyPosition.mPercentHeight;
        float f62 = motionPaths2.g;
        float f63 = motionPaths.g;
        float f64 = f62 - f63;
        float f65 = motionPaths2.h;
        float f66 = motionPaths.h;
        float f67 = f65 - f66;
        this.d = this.c;
        float f68 = motionPaths.e;
        float f69 = motionPaths.f;
        float f70 = ((f62 / 2.0f) + motionPaths2.e) - ((f63 / 2.0f) + f68);
        float f71 = ((f65 / 2.0f) + motionPaths2.f) - ((f66 / 2.0f) + f69);
        float f72 = f64 * f60;
        float f73 = f72 / 2.0f;
        this.e = (int) (((f70 * f59) + f68) - f73);
        float f74 = f67 * f61;
        float f75 = f74 / 2.0f;
        this.f = (int) (((f71 * f59) + f69) - f75);
        this.g = (int) (f63 + f72);
        this.h = (int) (f66 + f74);
        float f76 = Float.isNaN(motionKeyPosition.mPercentX) ? f59 : motionKeyPosition.mPercentX;
        float f77 = Float.isNaN(motionKeyPosition.mAltPercentY) ? qf.HUE_RED : motionKeyPosition.mAltPercentY;
        f59 = Float.isNaN(motionKeyPosition.mPercentY) ? f59 : motionKeyPosition.mPercentY;
        float f78 = Float.isNaN(motionKeyPosition.mAltPercentX) ? qf.HUE_RED : motionKeyPosition.mAltPercentX;
        this.p = 0;
        this.e = (int) (((f78 * f71) + ((f76 * f70) + motionPaths.e)) - f73);
        this.f = (int) (((f71 * f59) + ((f70 * f77) + motionPaths.f)) - f75);
        this.a = Easing.getInterpolator(motionKeyPosition.mTransitionEasing);
        this.k = motionKeyPosition.mPathMotionArc;
    }

    public static boolean b(float f, float f2) {
        if (Float.isNaN(f) || Float.isNaN(f2)) {
            return Float.isNaN(f) != Float.isNaN(f2);
        }
        return Math.abs(f - f2) > 1.0E-6f;
    }

    public static void g(float f, float f2, float[] fArr, int[] iArr, double[] dArr) {
        float f3 = 0.0f;
        float f4 = 0.0f;
        float f5 = 0.0f;
        float f6 = 0.0f;
        for (int i = 0; i < iArr.length; i++) {
            float f7 = (float) dArr[i];
            int i2 = iArr[i];
            if (i2 == 1) {
                f3 = f7;
            } else if (i2 == 2) {
                f5 = f7;
            } else if (i2 == 3) {
                f4 = f7;
            } else if (i2 == 4) {
                f6 = f7;
            }
        }
        float f8 = f3 - ((qf.HUE_RED * f4) / 2.0f);
        float f9 = f5 - ((qf.HUE_RED * f6) / 2.0f);
        fArr[0] = (((f4 * 1.0f) + f8) * f) + ((1.0f - f) * f8) + qf.HUE_RED;
        fArr[1] = (((f6 * 1.0f) + f9) * f2) + ((1.0f - f2) * f9) + qf.HUE_RED;
    }

    public void applyParameters(MotionWidget motionWidget) {
        ConstraintWidget constraintWidget;
        this.a = Easing.getInterpolator(motionWidget.b.mTransitionEasing);
        MotionWidget.Motion motion = motionWidget.b;
        this.k = motion.mPathMotionArc;
        this.l = motion.mAnimateRelativeTo;
        this.i = motion.mPathRotate;
        this.b = motion.mDrawPath;
        int i = motion.mAnimateCircleAngleTo;
        this.j = motionWidget.c.mProgress;
        WidgetFrame widgetFrame = motionWidget.a;
        if (widgetFrame != null && (constraintWidget = widgetFrame.widget) != null) {
            this.m = constraintWidget.mCircleConstraintAngle;
        }
        for (String str : motionWidget.getCustomAttributeNames()) {
            CustomVariable customAttribute = motionWidget.getCustomAttribute(str);
            if (customAttribute != null && customAttribute.isContinuous()) {
                this.o.put(str, customAttribute);
            }
        }
    }

    @Override // java.lang.Comparable
    public int compareTo(MotionPaths motionPaths) {
        return Float.compare(this.d, motionPaths.d);
    }

    public void configureRelativeTo(Motion motion) {
        double d = this.j;
        motion.g[0].getPos(d, motion.m);
        CurveFit curveFit = motion.h;
        if (curveFit != null) {
            double[] dArr = motion.m;
            if (dArr.length > 0) {
                curveFit.getPos(d, dArr);
            }
        }
    }

    public final void e(double d, int[] iArr, double[] dArr, float[] fArr, int i) {
        float f = this.e;
        float fCos = this.f;
        float f2 = this.g;
        float f3 = this.h;
        for (int i2 = 0; i2 < iArr.length; i2++) {
            float f4 = (float) dArr[i2];
            int i3 = iArr[i2];
            if (i3 == 1) {
                f = f4;
            } else if (i3 == 2) {
                fCos = f4;
            } else if (i3 == 3) {
                f2 = f4;
            } else if (i3 == 4) {
                f3 = f4;
            }
        }
        Motion motion = this.n;
        if (motion != null) {
            float[] fArr2 = new float[2];
            motion.getCenter(d, fArr2, new float[2]);
            float f5 = fArr2[0];
            float f6 = fArr2[1];
            double d2 = f;
            double d3 = fCos;
            double dSin = Math.sin(d3) * d2;
            fCos = (float) ((((double) f6) - (Math.cos(d3) * d2)) - ((double) (f3 / 2.0f)));
            f = (float) ((dSin + ((double) f5)) - ((double) (f2 / 2.0f)));
        }
        fArr[i] = (f2 / 2.0f) + f + qf.HUE_RED;
        fArr[i + 1] = (f3 / 2.0f) + fCos + qf.HUE_RED;
    }

    public void setupRelative(Motion motion, MotionPaths motionPaths) {
        double d = (((this.g / 2.0f) + this.e) - motionPaths.e) - (motionPaths.g / 2.0f);
        double d2 = (((this.h / 2.0f) + this.f) - motionPaths.f) - (motionPaths.h / 2.0f);
        this.n = motion;
        this.e = (float) Math.hypot(d2, d);
        if (Float.isNaN(this.m)) {
            this.f = (float) (Math.atan2(d2, d) + 1.5707963267948966d);
        } else {
            this.f = (float) Math.toRadians(this.m);
        }
    }

    public MotionPaths() {
        this.b = 0;
        this.i = Float.NaN;
        this.j = Float.NaN;
        this.k = -1;
        this.l = null;
        this.m = Float.NaN;
        this.n = null;
        this.o = new HashMap();
        this.p = 0;
        this.q = new double[18];
        this.r = new double[18];
    }
}
