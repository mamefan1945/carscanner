package defpackage;

import android.graphics.Rect;
import android.util.Log;
import android.view.View;
import androidx.constraintlayout.core.motion.utils.Easing;
import androidx.constraintlayout.motion.utils.ViewSpline;
import androidx.constraintlayout.motion.widget.Key;
import androidx.constraintlayout.widget.ConstraintAttribute;
import androidx.constraintlayout.widget.ConstraintSet;
import java.util.HashMap;
import java.util.LinkedHashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class m11 implements Comparable {
    public static final boolean DEBUG = false;
    public static final String TAG = "MotionPaths";
    public int b;
    public float rotationY = qf.HUE_RED;
    public int a = 0;
    public final LinkedHashMap c = new LinkedHashMap();
    public float d = 1.0f;
    public float e = qf.HUE_RED;
    public float f = qf.HUE_RED;
    public float g = qf.HUE_RED;
    public float h = 1.0f;
    public float i = 1.0f;
    public float j = Float.NaN;
    public float k = Float.NaN;
    public float l = qf.HUE_RED;
    public float m = qf.HUE_RED;
    public float n = qf.HUE_RED;
    public float o = Float.NaN;
    public float p = Float.NaN;

    public static boolean g(float f, float f2) {
        if (Float.isNaN(f) || Float.isNaN(f2)) {
            return Float.isNaN(f) != Float.isNaN(f2);
        }
        return Math.abs(f - f2) > 1.0E-6f;
    }

    /* JADX WARN: Failed to restore switch over string. Please report as a decompilation issue */
    public final void b(HashMap map, int i) {
        for (String str : map.keySet()) {
            ViewSpline viewSpline = (ViewSpline) map.get(str);
            if (viewSpline != null) {
                str.getClass();
                byte b = -1;
                switch (str.hashCode()) {
                    case -1249320806:
                        if (str.equals("rotationX")) {
                            b = 0;
                        }
                        break;
                    case -1249320805:
                        if (str.equals("rotationY")) {
                            b = 1;
                        }
                        break;
                    case -1225497657:
                        if (str.equals("translationX")) {
                            b = 2;
                        }
                        break;
                    case -1225497656:
                        if (str.equals("translationY")) {
                            b = 3;
                        }
                        break;
                    case -1225497655:
                        if (str.equals("translationZ")) {
                            b = 4;
                        }
                        break;
                    case -1001078227:
                        if (str.equals("progress")) {
                            b = 5;
                        }
                        break;
                    case -908189618:
                        if (str.equals("scaleX")) {
                            b = 6;
                        }
                        break;
                    case -908189617:
                        if (str.equals("scaleY")) {
                            b = 7;
                        }
                        break;
                    case -760884510:
                        if (str.equals(Key.PIVOT_X)) {
                            b = 8;
                        }
                        break;
                    case -760884509:
                        if (str.equals(Key.PIVOT_Y)) {
                            b = 9;
                        }
                        break;
                    case -40300674:
                        if (str.equals(Key.ROTATION)) {
                            b = 10;
                        }
                        break;
                    case -4379043:
                        if (str.equals("elevation")) {
                            b = 11;
                        }
                        break;
                    case 37232917:
                        if (str.equals("transitionPathRotate")) {
                            b = 12;
                        }
                        break;
                    case 92909918:
                        if (str.equals("alpha")) {
                            b = 13;
                        }
                        break;
                }
                float f = qf.HUE_RED;
                switch (b) {
                    case 0:
                        if (!Float.isNaN(this.g)) {
                            f = this.g;
                        }
                        viewSpline.setPoint(i, f);
                        break;
                    case 1:
                        if (!Float.isNaN(this.rotationY)) {
                            f = this.rotationY;
                        }
                        viewSpline.setPoint(i, f);
                        break;
                    case 2:
                        if (!Float.isNaN(this.l)) {
                            f = this.l;
                        }
                        viewSpline.setPoint(i, f);
                        break;
                    case 3:
                        if (!Float.isNaN(this.m)) {
                            f = this.m;
                        }
                        viewSpline.setPoint(i, f);
                        break;
                    case 4:
                        if (!Float.isNaN(this.n)) {
                            f = this.n;
                        }
                        viewSpline.setPoint(i, f);
                        break;
                    case 5:
                        if (!Float.isNaN(this.p)) {
                            f = this.p;
                        }
                        viewSpline.setPoint(i, f);
                        break;
                    case 6:
                        viewSpline.setPoint(i, Float.isNaN(this.h) ? 1.0f : this.h);
                        break;
                    case 7:
                        viewSpline.setPoint(i, Float.isNaN(this.i) ? 1.0f : this.i);
                        break;
                    case 8:
                        if (!Float.isNaN(this.j)) {
                            f = this.j;
                        }
                        viewSpline.setPoint(i, f);
                        break;
                    case 9:
                        if (!Float.isNaN(this.k)) {
                            f = this.k;
                        }
                        viewSpline.setPoint(i, f);
                        break;
                    case 10:
                        if (!Float.isNaN(this.f)) {
                            f = this.f;
                        }
                        viewSpline.setPoint(i, f);
                        break;
                    case 11:
                        if (!Float.isNaN(this.e)) {
                            f = this.e;
                        }
                        viewSpline.setPoint(i, f);
                        break;
                    case 12:
                        if (!Float.isNaN(this.o)) {
                            f = this.o;
                        }
                        viewSpline.setPoint(i, f);
                        break;
                    case 13:
                        viewSpline.setPoint(i, Float.isNaN(this.d) ? 1.0f : this.d);
                        break;
                    default:
                        if (str.startsWith("CUSTOM")) {
                            String str2 = str.split(",")[1];
                            LinkedHashMap linkedHashMap = this.c;
                            if (linkedHashMap.containsKey(str2)) {
                                ConstraintAttribute constraintAttribute = (ConstraintAttribute) linkedHashMap.get(str2);
                                if (viewSpline instanceof ViewSpline.CustomSet) {
                                    ((ViewSpline.CustomSet) viewSpline).setPoint(i, constraintAttribute);
                                } else {
                                    Log.e("MotionPaths", str + " ViewSpline not a CustomSet frame = " + i + ", value" + constraintAttribute.getValueToInterpolate() + viewSpline);
                                }
                            }
                        } else {
                            Log.e("MotionPaths", "UNKNOWN spline ".concat(str));
                        }
                        break;
                }
            }
        }
    }

    @Override // java.lang.Comparable
    public final int compareTo(Object obj) {
        ((m11) obj).getClass();
        return Float.compare(qf.HUE_RED, qf.HUE_RED);
    }

    public final void e(View view) {
        this.b = view.getVisibility();
        this.d = view.getVisibility() != 0 ? qf.HUE_RED : view.getAlpha();
        this.e = view.getElevation();
        this.f = view.getRotation();
        this.g = view.getRotationX();
        this.rotationY = view.getRotationY();
        this.h = view.getScaleX();
        this.i = view.getScaleY();
        this.j = view.getPivotX();
        this.k = view.getPivotY();
        this.l = view.getTranslationX();
        this.m = view.getTranslationY();
        this.n = view.getTranslationZ();
    }

    public final void h(Rect rect, ConstraintSet constraintSet, int i, int i2) {
        rect.width();
        rect.height();
        ConstraintSet.Constraint parameters = constraintSet.getParameters(i2);
        ConstraintSet.PropertySet propertySet = parameters.propertySet;
        int i3 = propertySet.mVisibilityMode;
        this.a = i3;
        int i4 = propertySet.visibility;
        this.b = i4;
        this.d = (i4 == 0 || i3 != 0) ? propertySet.alpha : qf.HUE_RED;
        ConstraintSet.Transform transform = parameters.transform;
        boolean z = transform.applyElevation;
        this.e = transform.elevation;
        this.f = transform.rotation;
        this.g = transform.rotationX;
        this.rotationY = transform.rotationY;
        this.h = transform.scaleX;
        this.i = transform.scaleY;
        this.j = transform.transformPivotX;
        this.k = transform.transformPivotY;
        this.l = transform.translationX;
        this.m = transform.translationY;
        this.n = transform.translationZ;
        Easing.getInterpolator(parameters.motion.mTransitionEasing);
        this.o = parameters.motion.mPathRotate;
        this.p = parameters.propertySet.mProgress;
        for (String str : parameters.mCustomConstraints.keySet()) {
            ConstraintAttribute constraintAttribute = parameters.mCustomConstraints.get(str);
            if (constraintAttribute.isContinuous()) {
                this.c.put(str, constraintAttribute);
            }
        }
        if (i != 1) {
            if (i != 2) {
                if (i != 3) {
                    if (i != 4) {
                        return;
                    }
                }
            }
            float f = this.f + 90.0f;
            this.f = f;
            if (f > 180.0f) {
                this.f = f - 360.0f;
                return;
            }
            return;
        }
        this.f -= 90.0f;
    }
}
