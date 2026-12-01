package androidx.constraintlayout.core.motion;

import androidx.constraintlayout.core.motion.key.MotionKey;
import androidx.constraintlayout.core.motion.key.MotionKeyAttributes;
import androidx.constraintlayout.core.motion.key.MotionKeyCycle;
import androidx.constraintlayout.core.motion.key.MotionKeyPosition;
import androidx.constraintlayout.core.motion.key.MotionKeyTimeCycle;
import androidx.constraintlayout.core.motion.key.MotionKeyTrigger;
import androidx.constraintlayout.core.motion.utils.CurveFit;
import androidx.constraintlayout.core.motion.utils.Easing;
import androidx.constraintlayout.core.motion.utils.KeyCache;
import androidx.constraintlayout.core.motion.utils.KeyCycleOscillator;
import androidx.constraintlayout.core.motion.utils.KeyFrameArray;
import androidx.constraintlayout.core.motion.utils.Rect;
import androidx.constraintlayout.core.motion.utils.SplineSet;
import androidx.constraintlayout.core.motion.utils.TimeCycleSplineSet;
import androidx.constraintlayout.core.motion.utils.TypedBundle;
import androidx.constraintlayout.core.motion.utils.TypedValues;
import androidx.constraintlayout.core.motion.utils.Utils;
import androidx.constraintlayout.core.motion.utils.ViewState;
import defpackage.b2;
import defpackage.k11;
import defpackage.n11;
import defpackage.qf;
import java.lang.reflect.Array;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collections;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class Motion implements TypedValues {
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
    public MotionWidget A;
    public int B;
    public float C;
    public k11 D;
    public Motion E;
    public MotionWidget a;
    public int b;
    public final MotionPaths c;
    public final MotionPaths d;
    public final n11 e;
    public final n11 f;
    public CurveFit[] g;
    public CurveFit h;
    public float i;
    public float j;
    public float k;
    public int[] l;
    public double[] m;
    public String mId;
    public double[] n;
    public String[] o;
    public int[] p;
    public final float[] q;
    public final ArrayList r;
    public final float[] s;
    public final ArrayList t;
    public HashMap u;
    public HashMap v;
    public HashMap w;
    public MotionKeyTrigger[] x;
    public int y;
    public int z;

    public Motion(MotionWidget motionWidget) {
        new Rect();
        this.b = 0;
        this.c = new MotionPaths();
        this.d = new MotionPaths();
        this.e = new n11();
        this.f = new n11();
        this.i = Float.NaN;
        this.j = qf.HUE_RED;
        this.k = 1.0f;
        this.q = new float[4];
        this.r = new ArrayList();
        this.s = new float[1];
        this.t = new ArrayList();
        this.y = -1;
        this.z = -1;
        this.A = null;
        this.B = -1;
        this.C = Float.NaN;
        this.D = null;
        setView(motionWidget);
    }

    private void setupRelative() {
        Motion motion = this.E;
        if (motion == null) {
            return;
        }
        this.c.setupRelative(motion, motion.c);
        Motion motion2 = this.E;
        this.d.setupRelative(motion2, motion2.d);
    }

    public final float a(float f, float[] fArr) {
        float f2 = qf.HUE_RED;
        if (fArr != null) {
            fArr[0] = 1.0f;
        } else {
            float f3 = this.k;
            if (f3 != 1.0d) {
                float f4 = this.j;
                if (f < f4) {
                    f = 0.0f;
                }
                if (f > f4 && f < 1.0d) {
                    f = Math.min((f - f4) * f3, 1.0f);
                }
            }
        }
        Easing easing = this.c.a;
        ArrayList arrayList = this.r;
        int size = arrayList.size();
        float f5 = Float.NaN;
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            MotionPaths motionPaths = (MotionPaths) obj;
            Easing easing2 = motionPaths.a;
            if (easing2 != null) {
                float f6 = motionPaths.c;
                if (f6 < f) {
                    easing = easing2;
                    f2 = f6;
                } else if (Float.isNaN(f5)) {
                    f5 = motionPaths.c;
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

    public void addKey(MotionKey motionKey) {
        this.t.add(motionKey);
    }

    public int buildKeyFrames(float[] fArr, int[] iArr, int[] iArr2) {
        if (fArr == null) {
            return 0;
        }
        double[] timePoints = this.g[0].getTimePoints();
        ArrayList arrayList = this.r;
        if (iArr != null) {
            int size = arrayList.size();
            int i = 0;
            int i2 = 0;
            while (i2 < size) {
                Object obj = arrayList.get(i2);
                i2++;
                iArr[i] = ((MotionPaths) obj).p;
                i++;
            }
        }
        if (iArr2 != null) {
            int size2 = arrayList.size();
            int i3 = 0;
            int i4 = 0;
            while (i4 < size2) {
                Object obj2 = arrayList.get(i4);
                i4++;
                iArr2[i3] = (int) (((MotionPaths) obj2).d * 100.0f);
                i3++;
            }
        }
        int i5 = 0;
        for (int i6 = 0; i6 < timePoints.length; i6++) {
            this.g[0].getPos(timePoints[i6], this.m);
            this.c.e(timePoints[i6], this.l, this.m, fArr, i5);
            i5 += 2;
        }
        return i5 / 2;
    }

    public void buildPath(float[] fArr, int i) {
        int i2 = i;
        float f = 1.0f;
        float f2 = 1.0f / (i2 - 1);
        HashMap map = this.v;
        SplineSet splineSet = map == null ? null : (SplineSet) map.get("translationX");
        HashMap map2 = this.v;
        SplineSet splineSet2 = map2 == null ? null : (SplineSet) map2.get("translationY");
        HashMap map3 = this.w;
        KeyCycleOscillator keyCycleOscillator = map3 == null ? null : (KeyCycleOscillator) map3.get("translationX");
        HashMap map4 = this.w;
        KeyCycleOscillator keyCycleOscillator2 = map4 != null ? (KeyCycleOscillator) map4.get("translationY") : null;
        int i3 = 0;
        while (i3 < i2) {
            float fMin = i3 * f2;
            float f3 = this.k;
            float f4 = qf.HUE_RED;
            if (f3 != f) {
                float f5 = this.j;
                if (fMin < f5) {
                    fMin = 0.0f;
                }
                if (fMin > f5 && fMin < 1.0d) {
                    fMin = Math.min((fMin - f5) * f3, f);
                }
            }
            double d = fMin;
            Easing easing = this.c.a;
            ArrayList arrayList = this.r;
            int size = arrayList.size();
            float f6 = Float.NaN;
            int i4 = 0;
            while (i4 < size) {
                Object obj = arrayList.get(i4);
                i4++;
                MotionPaths motionPaths = (MotionPaths) obj;
                float f7 = f2;
                Easing easing2 = motionPaths.a;
                if (easing2 != null) {
                    float f8 = motionPaths.c;
                    if (f8 < fMin) {
                        f4 = f8;
                        easing = easing2;
                    } else if (Float.isNaN(f6)) {
                        f6 = motionPaths.c;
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
            this.g[0].getPos(d, this.m);
            CurveFit curveFit = this.h;
            if (curveFit != null) {
                double[] dArr = this.m;
                if (dArr.length > 0) {
                    curveFit.getPos(d, dArr);
                }
            }
            int i5 = i3 * 2;
            this.c.e(d, this.l, this.m, fArr, i5);
            if (keyCycleOscillator != null) {
                fArr[i5] = keyCycleOscillator.get(fMin) + fArr[i5];
            } else if (splineSet != null) {
                fArr[i5] = splineSet.get(fMin) + fArr[i5];
            }
            if (keyCycleOscillator2 != null) {
                int i6 = i5 + 1;
                fArr[i6] = keyCycleOscillator2.get(fMin) + fArr[i6];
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

    public void buildRect(float f, float[] fArr, int i) {
        this.g[0].getPos(a(f, null), this.m);
        int[] iArr = this.l;
        double[] dArr = this.m;
        MotionPaths motionPaths = this.c;
        float f2 = motionPaths.e;
        float fCos = motionPaths.f;
        float f3 = motionPaths.g;
        float f4 = motionPaths.h;
        for (int i2 = 0; i2 < iArr.length; i2++) {
            float f5 = (float) dArr[i2];
            int i3 = iArr[i2];
            if (i3 == 1) {
                f2 = f5;
            } else if (i3 == 2) {
                fCos = f5;
            } else if (i3 == 3) {
                f3 = f5;
            } else if (i3 == 4) {
                f4 = f5;
            }
        }
        Motion motion = motionPaths.n;
        if (motion != null) {
            float centerX = motion.getCenterX();
            float centerY = motionPaths.n.getCenterY();
            double d = f2;
            double d2 = fCos;
            float fSin = (float) (((Math.sin(d2) * d) + ((double) centerX)) - ((double) (f3 / 2.0f)));
            fCos = (float) ((((double) centerY) - (Math.cos(d2) * d)) - ((double) (f4 / 2.0f)));
            f2 = fSin;
        }
        float f6 = f3 + f2;
        float f7 = f4 + fCos;
        Float.isNaN(Float.NaN);
        Float.isNaN(Float.NaN);
        float f8 = f2 + qf.HUE_RED;
        float f9 = fCos + qf.HUE_RED;
        float f10 = f6 + qf.HUE_RED;
        float f11 = f7 + qf.HUE_RED;
        fArr[i] = f8;
        fArr[i + 1] = f9;
        fArr[i + 2] = f10;
        fArr[i + 3] = f9;
        fArr[i + 4] = f10;
        fArr[i + 5] = f11;
        fArr[i + 6] = f8;
        fArr[i + 7] = f11;
    }

    public String getAnimateRelativeTo() {
        return this.c.l;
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
    Caused by: java.lang.NullPointerException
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
        throw new UnsupportedOperationException("Method not decompiled: androidx.constraintlayout.core.motion.Motion.getCenter(double, float[], float[]):void");
    }

    public float getCenterX() {
        return qf.HUE_RED;
    }

    public float getCenterY() {
        return qf.HUE_RED;
    }

    public void getDpDt(float f, float f2, float f3, float[] fArr) {
        double[] dArr;
        float[] fArr2 = this.s;
        float fA = a(f, fArr2);
        CurveFit[] curveFitArr = this.g;
        MotionPaths motionPaths = this.c;
        int i = 0;
        if (curveFitArr == null) {
            MotionPaths motionPaths2 = this.d;
            float f4 = motionPaths2.e - motionPaths.e;
            float f5 = motionPaths2.f - motionPaths.f;
            float f6 = motionPaths2.g - motionPaths.g;
            float f7 = (motionPaths2.h - motionPaths.h) + f5;
            fArr[0] = ((f6 + f4) * f2) + ((1.0f - f2) * f4);
            fArr[1] = (f7 * f3) + ((1.0f - f3) * f5);
            return;
        }
        double d = fA;
        curveFitArr[0].getSlope(d, this.n);
        this.g[0].getPos(d, this.m);
        float f8 = fArr2[0];
        while (true) {
            dArr = this.n;
            if (i >= dArr.length) {
                break;
            }
            dArr[i] = dArr[i] * ((double) f8);
            i++;
        }
        CurveFit curveFit = this.h;
        if (curveFit == null) {
            int[] iArr = this.l;
            motionPaths.getClass();
            MotionPaths.g(f2, f3, fArr, iArr, dArr);
            return;
        }
        double[] dArr2 = this.m;
        if (dArr2.length > 0) {
            curveFit.getPos(d, dArr2);
            this.h.getSlope(d, this.n);
            int[] iArr2 = this.l;
            double[] dArr3 = this.n;
            motionPaths.getClass();
            MotionPaths.g(f2, f3, fArr, iArr2, dArr3);
        }
    }

    public int getDrawPath() {
        int iMax = this.c.b;
        ArrayList arrayList = this.r;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            iMax = Math.max(iMax, ((MotionPaths) obj).b);
        }
        return Math.max(iMax, this.d.b);
    }

    public float getFinalHeight() {
        return this.d.h;
    }

    public float getFinalWidth() {
        return this.d.g;
    }

    public float getFinalX() {
        return this.d.e;
    }

    public float getFinalY() {
        return this.d.f;
    }

    @Override // androidx.constraintlayout.core.motion.utils.TypedValues
    public int getId(String str) {
        return 0;
    }

    public MotionPaths getKeyFrame(int i) {
        return (MotionPaths) this.r.get(i);
    }

    public int getKeyFrameInfo(int i, int[] iArr) {
        float[] fArr = new float[2];
        ArrayList arrayList = this.t;
        int size = arrayList.size();
        int i2 = 0;
        int i3 = 0;
        int i4 = 0;
        while (i2 < size) {
            int i5 = i2 + 1;
            MotionKey motionKey = (MotionKey) arrayList.get(i2);
            int i6 = motionKey.mType;
            if (i6 == i || i != -1) {
                iArr[i4] = 0;
                iArr[i4 + 1] = i6;
                int i7 = motionKey.mFramePosition;
                iArr[i4 + 2] = i7;
                double d = i7 / 100.0f;
                this.g[0].getPos(d, this.m);
                this.c.e(d, this.l, this.m, fArr, 0);
                iArr[i4 + 3] = Float.floatToIntBits(fArr[0]);
                int i8 = i4 + 4;
                iArr[i8] = Float.floatToIntBits(fArr[1]);
                if (motionKey instanceof MotionKeyPosition) {
                    MotionKeyPosition motionKeyPosition = (MotionKeyPosition) motionKey;
                    iArr[i4 + 5] = motionKeyPosition.mPositionType;
                    iArr[i4 + 6] = Float.floatToIntBits(motionKeyPosition.mPercentX);
                    i8 = i4 + 7;
                    iArr[i8] = Float.floatToIntBits(motionKeyPosition.mPercentY);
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
        ArrayList arrayList = this.t;
        int size = arrayList.size();
        int i = 0;
        int i2 = 0;
        int i3 = 0;
        while (i2 < size) {
            int i4 = i2 + 1;
            MotionKey motionKey = (MotionKey) arrayList.get(i2);
            int i5 = motionKey.mFramePosition;
            iArr[i] = (motionKey.mType * 1000) + i5;
            double d = i5 / 100.0f;
            this.g[0].getPos(d, this.m);
            this.c.e(d, this.l, this.m, fArr, i3);
            i3 += 2;
            i2 = i4;
            i++;
        }
        return i;
    }

    public float getMotionStagger() {
        return this.i;
    }

    public float getStartHeight() {
        return this.c.h;
    }

    public float getStartWidth() {
        return this.c.g;
    }

    public float getStartX() {
        return this.c.e;
    }

    public float getStartY() {
        return this.c.f;
    }

    public int getTransformPivotTarget() {
        return this.z;
    }

    public MotionWidget getView() {
        return this.a;
    }

    /* JADX WARN: Type inference failed for: r37v1 */
    /* JADX WARN: Type inference failed for: r37v2, types: [boolean] */
    /* JADX WARN: Type inference failed for: r37v3 */
    public boolean interpolate(MotionWidget motionWidget, float f, long j, KeyCache keyCache) {
        ?? r37;
        float f2;
        double d;
        float f3;
        int i;
        float fA = a(f, null);
        int i2 = this.B;
        if (i2 != -1) {
            float f4 = 1.0f / i2;
            float fFloor = ((float) Math.floor(fA / f4)) * f4;
            float f5 = (fA % f4) / f4;
            if (!Float.isNaN(this.C)) {
                f5 = (f5 + this.C) % 1.0f;
            }
            k11 k11Var = this.D;
            fA = ((k11Var != null ? (float) ((Easing) k11Var.b).get(f5) : ((double) f5) > 0.5d ? 1.0f : qf.HUE_RED) * f4) + fFloor;
        }
        float f6 = fA;
        HashMap map = this.v;
        if (map != null) {
            Iterator it = map.values().iterator();
            while (it.hasNext()) {
                ((SplineSet) it.next()).setProperty(motionWidget, f6);
            }
        }
        CurveFit[] curveFitArr = this.g;
        MotionPaths motionPaths = this.c;
        if (curveFitArr != null) {
            double d2 = f6;
            curveFitArr[0].getPos(d2, this.m);
            this.g[0].getSlope(d2, this.n);
            CurveFit curveFit = this.h;
            if (curveFit != null) {
                double[] dArr = this.m;
                if (dArr.length > 0) {
                    curveFit.getPos(d2, dArr);
                    this.h.getSlope(d2, this.n);
                }
            }
            int[] iArr = this.l;
            double[] dArr2 = this.m;
            double[] dArr3 = this.n;
            float fSin = motionPaths.e;
            float f7 = motionPaths.f;
            float f8 = motionPaths.g;
            float f9 = motionPaths.h;
            r37 = 0;
            if (iArr.length != 0 && motionPaths.q.length <= iArr[iArr.length - 1]) {
                int i3 = iArr[iArr.length - 1] + 1;
                motionPaths.q = new double[i3];
                motionPaths.r = new double[i3];
            }
            Arrays.fill(motionPaths.q, Double.NaN);
            for (int i4 = 0; i4 < iArr.length; i4++) {
                double[] dArr4 = motionPaths.q;
                int i5 = iArr[i4];
                dArr4[i5] = dArr2[i4];
                motionPaths.r[i5] = dArr3[i4];
            }
            float f10 = Float.NaN;
            float f11 = 0.0f;
            float f12 = 0.0f;
            float f13 = 0.0f;
            float f14 = 0.0f;
            int i6 = 0;
            float f15 = f8;
            while (true) {
                double[] dArr5 = motionPaths.q;
                f2 = f9;
                if (i6 >= dArr5.length) {
                    break;
                }
                if (Double.isNaN(dArr5[i6])) {
                    i = i6;
                } else {
                    i = i6;
                    float f16 = (float) (Double.isNaN(motionPaths.q[i6]) ? 0.0d : motionPaths.q[i6] + 0.0d);
                    float f17 = (float) motionPaths.r[i];
                    if (i == 1) {
                        f11 = f17;
                        fSin = f16;
                    } else if (i == 2) {
                        f12 = f17;
                        f7 = f16;
                    } else if (i == 3) {
                        f13 = f17;
                        f15 = f16;
                    } else if (i == 4) {
                        f14 = f17;
                        f2 = f16;
                    } else if (i == 5) {
                        f10 = f16;
                    }
                }
                i6 = i + 1;
                f9 = f2;
            }
            Motion motion = motionPaths.n;
            if (motion != null) {
                float[] fArr = new float[2];
                f3 = 2.0f;
                float[] fArr2 = new float[2];
                motion.getCenter(d2, fArr, fArr2);
                float f18 = fArr[0];
                float f19 = fArr[1];
                float f20 = fArr2[0];
                float f21 = fArr2[1];
                d = d2;
                double d3 = fSin;
                double d4 = f7;
                fSin = (float) (((Math.sin(d4) * d3) + ((double) f18)) - ((double) (f15 / 2.0f)));
                float fCos = (float) ((((double) f19) - (Math.cos(d4) * d3)) - ((double) (f2 / 2.0f)));
                double d5 = f11;
                double d6 = f12;
                float fCos2 = (float) ((Math.cos(d4) * d3 * d6) + (Math.sin(d4) * d5) + ((double) f20));
                float fSin2 = (float) ((Math.sin(d4) * d3 * d6) + (((double) f21) - (Math.cos(d4) * d5)));
                if (dArr3.length >= 2) {
                    dArr3[0] = fCos2;
                    dArr3[1] = fSin2;
                }
                if (!Float.isNaN(f10)) {
                    motionWidget.setRotationZ((float) (Math.toDegrees(Math.atan2(fSin2, fCos2)) + ((double) f10)));
                }
                f7 = fCos;
            } else {
                d = d2;
                f3 = 2.0f;
                if (!Float.isNaN(f10)) {
                    motionWidget.setRotationZ(((float) (Math.toDegrees(Math.atan2((f14 / 2.0f) + f12, (f13 / 2.0f) + f11)) + ((double) f10))) + qf.HUE_RED);
                }
            }
            float f22 = fSin + 0.5f;
            float f23 = f7 + 0.5f;
            motionWidget.layout((int) f22, (int) f23, (int) (f22 + f15), (int) (f23 + f2));
            if (this.z != -1) {
                MotionWidget motionWidgetFindViewById = this.A;
                if (motionWidgetFindViewById == null) {
                    motionWidgetFindViewById = motionWidget.getParent().findViewById(this.z);
                    this.A = motionWidgetFindViewById;
                }
                if (motionWidgetFindViewById != null) {
                    float bottom = (this.A.getBottom() + motionWidgetFindViewById.getTop()) / f3;
                    float right = (this.A.getRight() + this.A.getLeft()) / f3;
                    if (motionWidget.getRight() - motionWidget.getLeft() > 0 && motionWidget.getBottom() - motionWidget.getTop() > 0) {
                        float left = right - motionWidget.getLeft();
                        float top = bottom - motionWidget.getTop();
                        motionWidget.setPivotX(left);
                        motionWidget.setPivotY(top);
                    }
                }
            }
            int i7 = 1;
            while (true) {
                CurveFit[] curveFitArr2 = this.g;
                if (i7 >= curveFitArr2.length) {
                    break;
                }
                CurveFit curveFit2 = curveFitArr2[i7];
                float[] fArr3 = this.q;
                curveFit2.getPos(d, fArr3);
                ((CustomVariable) motionPaths.o.get(this.o[i7 - 1])).setInterpolatedValue(motionWidget, fArr3);
                i7++;
            }
            n11 n11Var = this.e;
            n11Var.getClass();
            if (f6 <= qf.HUE_RED) {
                motionWidget.setVisibility(n11Var.b);
            } else {
                n11 n11Var2 = this.f;
                if (f6 >= 1.0f) {
                    motionWidget.setVisibility(n11Var2.b);
                } else if (n11Var2.b != n11Var.b) {
                    motionWidget.setVisibility(4);
                }
            }
            if (this.x != null) {
                int i8 = 0;
                while (true) {
                    MotionKeyTrigger[] motionKeyTriggerArr = this.x;
                    if (i8 >= motionKeyTriggerArr.length) {
                        break;
                    }
                    motionKeyTriggerArr[i8].conditionallyFire(f6, motionWidget);
                    i8++;
                }
            }
        } else {
            r37 = 0;
            float f24 = motionPaths.e;
            MotionPaths motionPaths2 = this.d;
            float fG = b2.g(motionPaths2.e, f24, f6, f24);
            float f25 = motionPaths.f;
            float fG2 = b2.g(motionPaths2.f, f25, f6, f25);
            float f26 = motionPaths.g;
            float fG3 = b2.g(motionPaths2.g, f26, f6, f26);
            float f27 = motionPaths.h;
            float f28 = fG + 0.5f;
            float f29 = fG2 + 0.5f;
            motionWidget.layout((int) f28, (int) f29, (int) (f28 + fG3), (int) (f29 + b2.g(motionPaths2.h, f27, f6, f27)));
        }
        HashMap map2 = this.w;
        if (map2 != null) {
            for (KeyCycleOscillator keyCycleOscillator : map2.values()) {
                if (keyCycleOscillator instanceof KeyCycleOscillator.PathRotateSet) {
                    double[] dArr6 = this.n;
                    ((KeyCycleOscillator.PathRotateSet) keyCycleOscillator).setPathRotate(motionWidget, f6, dArr6[r37], dArr6[1]);
                } else {
                    keyCycleOscillator.setProperty(motionWidget, f6);
                }
            }
        }
        return r37;
    }

    public void setDrawPath(int i) {
        this.c.b = i;
    }

    public void setEnd(MotionWidget motionWidget) {
        MotionPaths motionPaths = this.d;
        motionPaths.c = 1.0f;
        motionPaths.d = 1.0f;
        float x = this.a.getX();
        float y = this.a.getY();
        float width = this.a.getWidth();
        float height = this.a.getHeight();
        motionPaths.e = x;
        motionPaths.f = y;
        motionPaths.g = width;
        motionPaths.h = height;
        float left = motionWidget.getLeft();
        float top = motionWidget.getTop();
        float width2 = motionWidget.getWidth();
        float height2 = motionWidget.getHeight();
        motionPaths.e = left;
        motionPaths.f = top;
        motionPaths.g = width2;
        motionPaths.h = height2;
        motionPaths.applyParameters(motionWidget);
        n11 n11Var = this.f;
        n11Var.getClass();
        motionWidget.getX();
        motionWidget.getY();
        motionWidget.getWidth();
        motionWidget.getHeight();
        n11Var.e(motionWidget);
    }

    public void setIdString(String str) {
        this.mId = str;
        this.c.mId = str;
    }

    public void setPathMotionArc(int i) {
        this.y = i;
    }

    public void setStaggerOffset(float f) {
        this.j = f;
    }

    public void setStaggerScale(float f) {
        this.k = f;
    }

    public void setStart(MotionWidget motionWidget) {
        MotionPaths motionPaths = this.c;
        motionPaths.c = qf.HUE_RED;
        motionPaths.d = qf.HUE_RED;
        float x = motionWidget.getX();
        float y = motionWidget.getY();
        float width = motionWidget.getWidth();
        float height = motionWidget.getHeight();
        motionPaths.e = x;
        motionPaths.f = y;
        motionPaths.g = width;
        motionPaths.h = height;
        motionPaths.applyParameters(motionWidget);
        n11 n11Var = this.e;
        n11Var.getClass();
        motionWidget.getX();
        motionWidget.getY();
        motionWidget.getWidth();
        motionWidget.getHeight();
        n11Var.e(motionWidget);
        TypedBundle motionProperties = motionWidget.getWidgetFrame().getMotionProperties();
        if (motionProperties != null) {
            motionProperties.applyDelta(this);
        }
    }

    public void setStartState(ViewState viewState, MotionWidget motionWidget, int i, int i2, int i3) {
        MotionPaths motionPaths = this.c;
        motionPaths.c = qf.HUE_RED;
        motionPaths.d = qf.HUE_RED;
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
        float f = rect.left;
        float f2 = rect.top;
        float fWidth = rect.width();
        float fHeight = rect.height();
        motionPaths.e = f;
        motionPaths.f = f2;
        motionPaths.g = fWidth;
        motionPaths.h = fHeight;
        float f3 = viewState.rotation;
        n11 n11Var = this.e;
        n11Var.getClass();
        rect.width();
        rect.height();
        n11Var.e(motionWidget);
        n11Var.g = Float.NaN;
        n11Var.h = Float.NaN;
        if (i == 1) {
            n11Var.c = f3 - 90.0f;
        } else {
            if (i != 2) {
                return;
            }
            n11Var.c = f3 + 90.0f;
        }
    }

    public void setTransformPivotTarget(int i) {
        this.z = i;
        this.A = null;
    }

    @Override // androidx.constraintlayout.core.motion.utils.TypedValues
    public boolean setValue(int i, String str) {
        if (705 == i || 611 == i) {
            this.D = new k11(Easing.getInterpolator(str), (byte) 0);
            return true;
        }
        if (605 != i) {
            return false;
        }
        this.c.l = str;
        return true;
    }

    public void setView(MotionWidget motionWidget) {
        this.a = motionWidget;
    }

    public void setup(int i, int i2, float f, long j) {
        MotionPaths motionPaths;
        ArrayList arrayList;
        HashSet<String> hashSet;
        HashSet<String> hashSet2;
        String[] strArr;
        Iterator<String> it;
        double d;
        char c;
        int i3;
        CustomVariable customVariable;
        Iterator<String> it2;
        SplineSet splineSetMakeSpline;
        CustomVariable customVariable2;
        Integer num;
        SplineSet splineSetMakeSpline2;
        CustomVariable customVariable3;
        MotionPaths motionPaths2;
        int i4;
        int i5;
        new HashSet();
        HashSet<String> hashSet3 = new HashSet<>();
        HashSet<String> hashSet4 = new HashSet<>();
        HashSet<String> hashSet5 = new HashSet<>();
        HashMap<String, Integer> map = new HashMap<>();
        setupRelative();
        int i6 = this.y;
        MotionPaths motionPaths3 = this.c;
        if (i6 != -1 && motionPaths3.k == -1) {
            motionPaths3.k = i6;
        }
        n11 n11Var = this.e;
        float f2 = n11Var.a;
        n11 n11Var2 = this.f;
        if (n11.g(f2, n11Var2.a)) {
            hashSet4.add("alpha");
        }
        if (n11.g(qf.HUE_RED, qf.HUE_RED)) {
            hashSet4.add("translationZ");
        }
        int i7 = n11Var.b;
        int i8 = n11Var2.b;
        if (i7 != i8 && (i7 == 4 || i8 == 4)) {
            hashSet4.add("alpha");
        }
        if (n11.g(n11Var.c, n11Var2.c)) {
            hashSet4.add("rotationZ");
        }
        if (!Float.isNaN(Float.NaN) || !Float.isNaN(Float.NaN)) {
            hashSet4.add("pathRotate");
        }
        if (!Float.isNaN(Float.NaN) || !Float.isNaN(Float.NaN)) {
            hashSet4.add("progress");
        }
        if (n11.g(n11Var.d, n11Var2.d)) {
            hashSet4.add("rotationX");
        }
        if (n11.g(n11Var.rotationY, n11Var2.rotationY)) {
            hashSet4.add("rotationY");
        }
        if (n11.g(n11Var.g, n11Var2.g)) {
            hashSet4.add("pivotX");
        }
        if (n11.g(n11Var.h, n11Var2.h)) {
            hashSet4.add("pivotY");
        }
        if (n11.g(n11Var.e, n11Var2.e)) {
            hashSet4.add("scaleX");
        }
        if (n11.g(n11Var.f, n11Var2.f)) {
            hashSet4.add("scaleY");
        }
        if (n11.g(n11Var.i, n11Var2.i)) {
            hashSet4.add("translationX");
        }
        if (n11.g(n11Var.j, n11Var2.j)) {
            hashSet4.add("translationY");
        }
        if (n11.g(n11Var.k, n11Var2.k)) {
            hashSet4.add("translationZ");
        }
        if (n11.g(qf.HUE_RED, qf.HUE_RED)) {
            hashSet4.add("elevation");
        }
        ArrayList arrayList2 = this.r;
        ArrayList arrayList3 = this.t;
        if (arrayList3 != null) {
            int size = arrayList3.size();
            ArrayList arrayList4 = null;
            int i9 = 0;
            while (i9 < size) {
                Object obj = arrayList3.get(i9);
                int i10 = i9 + 1;
                MotionKey motionKey = (MotionKey) obj;
                if (motionKey instanceof MotionKeyPosition) {
                    MotionKeyPosition motionKeyPosition = (MotionKeyPosition) motionKey;
                    MotionPaths motionPaths4 = new MotionPaths(i, i2, motionKeyPosition, this.c, this.d);
                    i4 = size;
                    int size2 = arrayList2.size();
                    motionPaths2 = motionPaths3;
                    i5 = i10;
                    MotionPaths motionPaths5 = null;
                    int i11 = 0;
                    while (i11 < size2) {
                        Object obj2 = arrayList2.get(i11);
                        int i12 = i11 + 1;
                        int i13 = size2;
                        MotionPaths motionPaths6 = (MotionPaths) obj2;
                        if (motionPaths4.d == motionPaths6.d) {
                            motionPaths5 = motionPaths6;
                        }
                        i11 = i12;
                        size2 = i13;
                    }
                    if (motionPaths5 != null) {
                        arrayList2.remove(motionPaths5);
                    }
                    int iBinarySearch = Collections.binarySearch(arrayList2, motionPaths4);
                    if (iBinarySearch == 0) {
                        Utils.loge("MotionController", " KeyPath position \"" + motionPaths4.d + "\" outside of range");
                    }
                    arrayList2.add((-iBinarySearch) - 1, motionPaths4);
                    int i14 = motionKeyPosition.mCurveFit;
                    if (i14 != -1) {
                        this.b = i14;
                    }
                } else {
                    motionPaths2 = motionPaths3;
                    i4 = size;
                    i5 = i10;
                    if (motionKey instanceof MotionKeyCycle) {
                        motionKey.getAttributeNames(hashSet5);
                    } else if (motionKey instanceof MotionKeyTimeCycle) {
                        motionKey.getAttributeNames(hashSet3);
                    } else if (motionKey instanceof MotionKeyTrigger) {
                        ArrayList arrayList5 = arrayList4 == null ? new ArrayList() : arrayList4;
                        arrayList5.add((MotionKeyTrigger) motionKey);
                        arrayList4 = arrayList5;
                    } else {
                        motionKey.setInterpolation(map);
                        motionKey.getAttributeNames(hashSet4);
                    }
                }
                size = i4;
                i9 = i5;
                motionPaths3 = motionPaths2;
            }
            motionPaths = motionPaths3;
            arrayList = arrayList4;
        } else {
            motionPaths = motionPaths3;
            arrayList = null;
        }
        int i15 = 1;
        if (arrayList != null) {
            this.x = (MotionKeyTrigger[]) arrayList.toArray(new MotionKeyTrigger[0]);
        }
        if (hashSet4.isEmpty()) {
            hashSet = hashSet3;
            hashSet2 = hashSet5;
        } else {
            this.v = new HashMap();
            Iterator<String> it3 = hashSet4.iterator();
            while (it3.hasNext()) {
                String next = it3.next();
                if (next.startsWith("CUSTOM,")) {
                    KeyFrameArray.CustomVar customVar = new KeyFrameArray.CustomVar();
                    String str = next.split(",")[1];
                    int size3 = arrayList3.size();
                    int i16 = 0;
                    while (i16 < size3) {
                        Object obj3 = arrayList3.get(i16);
                        int i17 = i16 + 1;
                        int i18 = size3;
                        MotionKey motionKey2 = (MotionKey) obj3;
                        HashMap<String, CustomVariable> map2 = motionKey2.mCustom;
                        if (map2 != null && (customVariable3 = map2.get(str)) != null) {
                            customVar.append(motionKey2.mFramePosition, customVariable3);
                        }
                        i16 = i17;
                        size3 = i18;
                    }
                    splineSetMakeSpline2 = SplineSet.makeCustomSplineSet(next, customVar);
                } else {
                    splineSetMakeSpline2 = SplineSet.makeSpline(next, j);
                }
                if (splineSetMakeSpline2 != null) {
                    splineSetMakeSpline2.setType(next);
                    this.v.put(next, splineSetMakeSpline2);
                }
                it3 = it3;
                hashSet5 = hashSet5;
                hashSet3 = hashSet3;
            }
            hashSet = hashSet3;
            hashSet2 = hashSet5;
            if (arrayList3 != null) {
                int size4 = arrayList3.size();
                int i19 = 0;
                while (i19 < size4) {
                    Object obj4 = arrayList3.get(i19);
                    i19++;
                    MotionKey motionKey3 = (MotionKey) obj4;
                    if (motionKey3 instanceof MotionKeyAttributes) {
                        motionKey3.addValues(this.v);
                    }
                }
            }
            n11Var.b(this.v, 0);
            n11Var2.b(this.v, 100);
            for (String str2 : this.v.keySet()) {
                int iIntValue = (!map.containsKey(str2) || (num = map.get(str2)) == null) ? 0 : num.intValue();
                SplineSet splineSet = (SplineSet) this.v.get(str2);
                if (splineSet != null) {
                    splineSet.setup(iIntValue);
                }
            }
        }
        if (!hashSet.isEmpty()) {
            if (this.u == null) {
                this.u = new HashMap();
            }
            Iterator<String> it4 = hashSet.iterator();
            while (it4.hasNext()) {
                String next2 = it4.next();
                if (!this.u.containsKey(next2)) {
                    if (next2.startsWith("CUSTOM,")) {
                        KeyFrameArray.CustomVar customVar2 = new KeyFrameArray.CustomVar();
                        String str3 = next2.split(",")[1];
                        int size5 = arrayList3.size();
                        int i20 = 0;
                        while (i20 < size5) {
                            Object obj5 = arrayList3.get(i20);
                            i20++;
                            MotionKey motionKey4 = (MotionKey) obj5;
                            Iterator<String> it5 = it4;
                            HashMap<String, CustomVariable> map3 = motionKey4.mCustom;
                            if (map3 != null && (customVariable2 = map3.get(str3)) != null) {
                                customVar2.append(motionKey4.mFramePosition, customVariable2);
                            }
                            it4 = it5;
                        }
                        it2 = it4;
                        splineSetMakeSpline = SplineSet.makeCustomSplineSet(next2, customVar2);
                    } else {
                        it2 = it4;
                        splineSetMakeSpline = SplineSet.makeSpline(next2, j);
                    }
                    if (splineSetMakeSpline != null) {
                        splineSetMakeSpline.setType(next2);
                    }
                    it4 = it2;
                }
            }
            if (arrayList3 != null) {
                int size6 = arrayList3.size();
                int i21 = 0;
                while (i21 < size6) {
                    Object obj6 = arrayList3.get(i21);
                    i21++;
                    MotionKey motionKey5 = (MotionKey) obj6;
                    if (motionKey5 instanceof MotionKeyTimeCycle) {
                        ((MotionKeyTimeCycle) motionKey5).addTimeValues(this.u);
                    }
                }
            }
            for (String str4 : this.u.keySet()) {
                ((TimeCycleSplineSet) this.u.get(str4)).setup(map.containsKey(str4) ? map.get(str4).intValue() : 0);
            }
        }
        int size7 = arrayList2.size();
        int i22 = size7 + 2;
        MotionPaths[] motionPathsArr = new MotionPaths[i22];
        motionPathsArr[0] = motionPaths;
        MotionPaths motionPaths7 = this.d;
        motionPathsArr[size7 + 1] = motionPaths7;
        if (arrayList2.size() > 0 && this.b == MotionKey.UNSET) {
            this.b = 0;
        }
        int size8 = arrayList2.size();
        int i23 = 1;
        int i24 = 0;
        while (i24 < size8) {
            Object obj7 = arrayList2.get(i24);
            i24++;
            motionPathsArr[i23] = (MotionPaths) obj7;
            i23++;
        }
        HashSet hashSet6 = new HashSet();
        for (String str5 : motionPaths7.o.keySet()) {
            MotionPaths motionPaths8 = motionPaths;
            if (motionPaths8.o.containsKey(str5)) {
                if (!hashSet4.contains("CUSTOM," + str5)) {
                    hashSet6.add(str5);
                }
            }
            motionPaths = motionPaths8;
        }
        MotionPaths motionPaths9 = motionPaths;
        String[] strArr2 = (String[]) hashSet6.toArray(new String[0]);
        this.o = strArr2;
        this.p = new int[strArr2.length];
        int i25 = 0;
        while (true) {
            strArr = this.o;
            if (i25 >= strArr.length) {
                break;
            }
            String str6 = strArr[i25];
            this.p[i25] = 0;
            for (int i26 = 0; i26 < i22; i26++) {
                if (motionPathsArr[i26].o.containsKey(str6) && (customVariable = (CustomVariable) motionPathsArr[i26].o.get(str6)) != null) {
                    int[] iArr = this.p;
                    iArr[i25] = customVariable.numberOfInterpolatedValues() + iArr[i25];
                    break;
                }
            }
            i25++;
        }
        boolean z = motionPathsArr[0].k != -1;
        int length = 18 + strArr.length;
        boolean[] zArr = new boolean[length];
        int i27 = 1;
        while (i27 < i22) {
            MotionPaths motionPaths10 = motionPathsArr[i27];
            MotionPaths motionPaths11 = motionPathsArr[i27 - 1];
            boolean zB = MotionPaths.b(motionPaths10.e, motionPaths11.e);
            boolean zB2 = MotionPaths.b(motionPaths10.f, motionPaths11.f);
            boolean z2 = z;
            zArr[0] = MotionPaths.b(motionPaths10.d, motionPaths11.d) | zArr[0];
            zArr[1] = zArr[1] | (zB || zB2 || z2);
            zArr[2] = zArr[2] | (zB || zB2 || z2);
            zArr[3] = zArr[3] | MotionPaths.b(motionPaths10.g, motionPaths11.g);
            zArr[4] = zArr[4] | MotionPaths.b(motionPaths10.h, motionPaths11.h);
            i27++;
            z = z2;
        }
        int i28 = 0;
        for (int i29 = 1; i29 < length; i29++) {
            if (zArr[i29]) {
                i28++;
            }
        }
        this.l = new int[i28];
        int iMax = Math.max(2, i28);
        this.m = new double[iMax];
        this.n = new double[iMax];
        int i30 = 0;
        for (int i31 = 1; i31 < length; i31++) {
            if (zArr[i31]) {
                this.l[i30] = i31;
                i30++;
            }
        }
        int[] iArr2 = {i22, this.l.length};
        Class cls = Double.TYPE;
        double[][] dArr = (double[][]) Array.newInstance((Class<?>) cls, iArr2);
        double[] dArr2 = new double[i22];
        int i32 = 0;
        while (i32 < i22) {
            MotionPaths motionPaths12 = motionPathsArr[i32];
            double[] dArr3 = dArr[i32];
            int[] iArr3 = this.l;
            MotionPaths[] motionPathsArr2 = motionPathsArr;
            int i33 = i32;
            float[] fArr = {motionPaths12.d, motionPaths12.e, motionPaths12.f, motionPaths12.g, motionPaths12.h, motionPaths12.i};
            int i34 = 0;
            for (int i35 : iArr3) {
                if (i35 < 6) {
                    dArr3[i34] = fArr[i35];
                    i34++;
                }
            }
            dArr2[i33] = motionPathsArr2[i33].c;
            i32 = i33 + 1;
            motionPathsArr = motionPathsArr2;
        }
        MotionPaths[] motionPathsArr3 = motionPathsArr;
        int i36 = 0;
        while (true) {
            int[] iArr4 = this.l;
            if (i36 >= iArr4.length) {
                break;
            }
            if (iArr4[i36] < 6) {
                String strS = b2.s(new StringBuilder(), MotionPaths.s[this.l[i36]], " [");
                for (int i37 = 0; i37 < i22; i37++) {
                    strS = strS + dArr[i37][i36];
                }
            }
            i36++;
        }
        this.g = new CurveFit[this.o.length + 1];
        int i38 = 0;
        while (true) {
            String[] strArr3 = this.o;
            if (i38 >= strArr3.length) {
                break;
            }
            String str7 = strArr3[i38];
            double[] dArr4 = null;
            double[][] dArr5 = null;
            int i39 = 0;
            int i40 = 0;
            while (i39 < i22) {
                if (motionPathsArr3[i39].o.containsKey(str7)) {
                    if (dArr5 == null) {
                        dArr4 = new double[i22];
                        CustomVariable customVariable4 = (CustomVariable) motionPathsArr3[i39].o.get(str7);
                        int[] iArr5 = new int[2];
                        iArr5[i15] = customVariable4 == null ? 0 : customVariable4.numberOfInterpolatedValues();
                        iArr5[0] = i22;
                        dArr5 = (double[][]) Array.newInstance((Class<?>) cls, iArr5);
                    }
                    MotionPaths motionPaths13 = motionPathsArr3[i39];
                    double[] dArr6 = dArr4;
                    double[][] dArr7 = dArr5;
                    dArr6[i40] = motionPaths13.c;
                    double[] dArr8 = dArr7[i40];
                    CustomVariable customVariable5 = (CustomVariable) motionPaths13.o.get(str7);
                    if (customVariable5 != null) {
                        if (customVariable5.numberOfInterpolatedValues() == i15) {
                            dArr8[0] = customVariable5.getValueToInterpolate();
                        } else {
                            int iNumberOfInterpolatedValues = customVariable5.numberOfInterpolatedValues();
                            float[] fArr2 = new float[iNumberOfInterpolatedValues];
                            customVariable5.getValuesToInterpolate(fArr2);
                            int i41 = 0;
                            int i42 = 0;
                            while (i41 < iNumberOfInterpolatedValues) {
                                double[] dArr9 = dArr8;
                                dArr9[i42] = fArr2[i41];
                                i41++;
                                i42++;
                                i38 = i38;
                                dArr8 = dArr9;
                            }
                        }
                    }
                    i3 = i38;
                    i40++;
                    dArr4 = dArr6;
                    dArr5 = dArr7;
                } else {
                    i3 = i38;
                }
                i39++;
                i38 = i3;
                i15 = 1;
            }
            int i43 = i38;
            double[] dArrCopyOf = Arrays.copyOf(dArr4, i40);
            double[][] dArr10 = (double[][]) Arrays.copyOf(dArr5, i40);
            int i44 = i43 + 1;
            this.g[i44] = CurveFit.get(this.b, dArrCopyOf, dArr10);
            i38 = i44;
            i15 = 1;
        }
        this.g[0] = CurveFit.get(this.b, dArr2, dArr);
        if (motionPathsArr3[0].k != -1) {
            int[] iArr6 = new int[i22];
            double[] dArr11 = new double[i22];
            double[][] dArr12 = (double[][]) Array.newInstance((Class<?>) cls, i22, 2);
            for (int i45 = 0; i45 < i22; i45++) {
                MotionPaths motionPaths14 = motionPathsArr3[i45];
                iArr6[i45] = motionPaths14.k;
                dArr11[i45] = motionPaths14.c;
                double[] dArr13 = dArr12[i45];
                dArr13[0] = motionPaths14.e;
                dArr13[1] = motionPaths14.f;
            }
            this.h = CurveFit.getArc(iArr6, dArr11, dArr12);
        }
        this.w = new HashMap();
        if (arrayList3 != null) {
            Iterator<String> it6 = hashSet2.iterator();
            float f3 = Float.NaN;
            while (it6.hasNext()) {
                String next3 = it6.next();
                KeyCycleOscillator keyCycleOscillatorMakeWidgetCycle = KeyCycleOscillator.makeWidgetCycle(next3);
                if (keyCycleOscillatorMakeWidgetCycle != null) {
                    if (keyCycleOscillatorMakeWidgetCycle.variesByPath() && Float.isNaN(f3)) {
                        float[] fArr3 = new float[2];
                        double d2 = 0.0d;
                        double d3 = 0.0d;
                        int i46 = 0;
                        float fHypot = qf.HUE_RED;
                        while (i46 < 100) {
                            float f4 = i46 * 0.01010101f;
                            Iterator<String> it7 = it6;
                            float[] fArr4 = fArr3;
                            double d4 = f4;
                            Easing easing = motionPaths9.a;
                            int size9 = arrayList2.size();
                            int i47 = 0;
                            float f5 = Float.NaN;
                            float f6 = qf.HUE_RED;
                            while (i47 < size9) {
                                Object obj8 = arrayList2.get(i47);
                                int i48 = i47 + 1;
                                int i49 = size9;
                                MotionPaths motionPaths15 = (MotionPaths) obj8;
                                Easing easing2 = motionPaths15.a;
                                if (easing2 != null) {
                                    float f7 = motionPaths15.c;
                                    if (f7 < f4) {
                                        f6 = f7;
                                        easing = easing2;
                                    } else if (Float.isNaN(f5)) {
                                        f5 = motionPaths15.c;
                                    }
                                }
                                size9 = i49;
                                i47 = i48;
                            }
                            if (easing != null) {
                                if (Float.isNaN(f5)) {
                                    f5 = 1.0f;
                                }
                                float f8 = f5 - f6;
                                d = (((float) easing.get((f4 - f6) / f8)) * f8) + f6;
                            } else {
                                d = d4;
                            }
                            this.g[0].getPos(d, this.m);
                            this.c.e(d, this.l, this.m, fArr4, 0);
                            if (i46 > 0) {
                                c = 0;
                                fHypot += (float) Math.hypot(d3 - ((double) fArr4[1]), d2 - ((double) fArr4[0]));
                            } else {
                                c = 0;
                            }
                            d2 = fArr4[c];
                            d3 = fArr4[1];
                            i46++;
                            it6 = it7;
                            fArr3 = fArr4;
                        }
                        it = it6;
                        f3 = fHypot;
                    } else {
                        it = it6;
                    }
                    keyCycleOscillatorMakeWidgetCycle.setType(next3);
                    this.w.put(next3, keyCycleOscillatorMakeWidgetCycle);
                    it6 = it;
                }
            }
            int size10 = arrayList3.size();
            int i50 = 0;
            while (i50 < size10) {
                Object obj9 = arrayList3.get(i50);
                i50++;
                MotionKey motionKey6 = (MotionKey) obj9;
                if (motionKey6 instanceof MotionKeyCycle) {
                    ((MotionKeyCycle) motionKey6).addCycleValues(this.w);
                }
            }
            Iterator it8 = this.w.values().iterator();
            while (it8.hasNext()) {
                ((KeyCycleOscillator) it8.next()).setup(f3);
            }
        }
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder(" start: x: ");
        MotionPaths motionPaths = this.c;
        sb.append(motionPaths.e);
        sb.append(" y: ");
        sb.append(motionPaths.f);
        sb.append(" end: x: ");
        MotionPaths motionPaths2 = this.d;
        sb.append(motionPaths2.e);
        sb.append(" y: ");
        sb.append(motionPaths2.f);
        return sb.toString();
    }

    public void setupRelative(Motion motion) {
        this.E = motion;
    }

    @Override // androidx.constraintlayout.core.motion.utils.TypedValues
    public boolean setValue(int i, int i2) {
        if (i == 509) {
            setPathMotionArc(i2);
            return true;
        }
        if (i != 610) {
            return i == 704;
        }
        this.B = i2;
        return true;
    }

    @Override // androidx.constraintlayout.core.motion.utils.TypedValues
    public boolean setValue(int i, float f) {
        if (602 == i) {
            this.C = f;
            return true;
        }
        if (600 != i) {
            return false;
        }
        this.i = f;
        return true;
    }

    @Override // androidx.constraintlayout.core.motion.utils.TypedValues
    public boolean setValue(int i, boolean z) {
        return false;
    }
}
