package defpackage;

import androidx.constraintlayout.core.motion.CustomVariable;
import androidx.constraintlayout.core.motion.MotionWidget;
import androidx.constraintlayout.core.motion.utils.SplineSet;
import androidx.constraintlayout.core.motion.utils.Utils;
import java.util.HashMap;
import java.util.LinkedHashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class n11 implements Comparable {
    public static final boolean DEBUG = false;
    public static final String TAG = "MotionPaths";
    public int b;
    public float a = 1.0f;
    public float c = qf.HUE_RED;
    public float d = qf.HUE_RED;
    public float rotationY = qf.HUE_RED;
    public float e = 1.0f;
    public float f = 1.0f;
    public float g = Float.NaN;
    public float h = Float.NaN;
    public float i = qf.HUE_RED;
    public float j = qf.HUE_RED;
    public float k = qf.HUE_RED;
    public final LinkedHashMap l = new LinkedHashMap();

    public static boolean g(float f, float f2) {
        if (Float.isNaN(f) || Float.isNaN(f2)) {
            return Float.isNaN(f) != Float.isNaN(f2);
        }
        return Math.abs(f - f2) > 1.0E-6f;
    }

    /* JADX WARN: Failed to restore switch over string. Please report as a decompilation issue */
    public final void b(HashMap map, int i) {
        for (String str : map.keySet()) {
            SplineSet splineSet = (SplineSet) map.get(str);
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
                case -1249320804:
                    if (str.equals("rotationZ")) {
                        b = 2;
                    }
                    break;
                case -1225497657:
                    if (str.equals("translationX")) {
                        b = 3;
                    }
                    break;
                case -1225497656:
                    if (str.equals("translationY")) {
                        b = 4;
                    }
                    break;
                case -1225497655:
                    if (str.equals("translationZ")) {
                        b = 5;
                    }
                    break;
                case -1001078227:
                    if (str.equals("progress")) {
                        b = 6;
                    }
                    break;
                case -987906986:
                    if (str.equals("pivotX")) {
                        b = 7;
                    }
                    break;
                case -987906985:
                    if (str.equals("pivotY")) {
                        b = 8;
                    }
                    break;
                case -908189618:
                    if (str.equals("scaleX")) {
                        b = 9;
                    }
                    break;
                case -908189617:
                    if (str.equals("scaleY")) {
                        b = 10;
                    }
                    break;
                case 92909918:
                    if (str.equals("alpha")) {
                        b = 11;
                    }
                    break;
                case 803192288:
                    if (str.equals("pathRotate")) {
                        b = 12;
                    }
                    break;
            }
            float f = qf.HUE_RED;
            switch (b) {
                case 0:
                    if (!Float.isNaN(this.d)) {
                        f = this.d;
                    }
                    splineSet.setPoint(i, f);
                    break;
                case 1:
                    if (!Float.isNaN(this.rotationY)) {
                        f = this.rotationY;
                    }
                    splineSet.setPoint(i, f);
                    break;
                case 2:
                    if (!Float.isNaN(this.c)) {
                        f = this.c;
                    }
                    splineSet.setPoint(i, f);
                    break;
                case 3:
                    if (!Float.isNaN(this.i)) {
                        f = this.i;
                    }
                    splineSet.setPoint(i, f);
                    break;
                case 4:
                    if (!Float.isNaN(this.j)) {
                        f = this.j;
                    }
                    splineSet.setPoint(i, f);
                    break;
                case 5:
                    if (!Float.isNaN(this.k)) {
                        f = this.k;
                    }
                    splineSet.setPoint(i, f);
                    break;
                case 6:
                    splineSet.setPoint(i, Float.isNaN(Float.NaN) ? 0.0f : Float.NaN);
                    break;
                case 7:
                    if (!Float.isNaN(this.g)) {
                        f = this.g;
                    }
                    splineSet.setPoint(i, f);
                    break;
                case 8:
                    if (!Float.isNaN(this.h)) {
                        f = this.h;
                    }
                    splineSet.setPoint(i, f);
                    break;
                case 9:
                    splineSet.setPoint(i, Float.isNaN(this.e) ? 1.0f : this.e);
                    break;
                case 10:
                    splineSet.setPoint(i, Float.isNaN(this.f) ? 1.0f : this.f);
                    break;
                case 11:
                    splineSet.setPoint(i, Float.isNaN(this.a) ? 1.0f : this.a);
                    break;
                case 12:
                    splineSet.setPoint(i, Float.isNaN(Float.NaN) ? 0.0f : Float.NaN);
                    break;
                default:
                    if (str.startsWith("CUSTOM")) {
                        String str2 = str.split(",")[1];
                        LinkedHashMap linkedHashMap = this.l;
                        if (linkedHashMap.containsKey(str2)) {
                            CustomVariable customVariable = (CustomVariable) linkedHashMap.get(str2);
                            if (splineSet instanceof SplineSet.CustomSpline) {
                                ((SplineSet.CustomSpline) splineSet).setPoint(i, customVariable);
                            } else {
                                Utils.loge("MotionPaths", str + " ViewSpline not a CustomSet frame = " + i + ", value" + customVariable.getValueToInterpolate() + splineSet);
                            }
                        }
                    } else {
                        Utils.loge("MotionPaths", "UNKNOWN spline ".concat(str));
                    }
                    break;
            }
        }
    }

    @Override // java.lang.Comparable
    public final int compareTo(Object obj) {
        ((n11) obj).getClass();
        return Float.compare(qf.HUE_RED, qf.HUE_RED);
    }

    public final void e(MotionWidget motionWidget) {
        this.b = motionWidget.getVisibility();
        this.a = motionWidget.getVisibility() != 4 ? qf.HUE_RED : motionWidget.getAlpha();
        this.c = motionWidget.getRotationZ();
        this.d = motionWidget.getRotationX();
        this.rotationY = motionWidget.getRotationY();
        this.e = motionWidget.getScaleX();
        this.f = motionWidget.getScaleY();
        this.g = motionWidget.getPivotX();
        this.h = motionWidget.getPivotY();
        this.i = motionWidget.getTranslationX();
        this.j = motionWidget.getTranslationY();
        this.k = motionWidget.getTranslationZ();
        for (String str : motionWidget.getCustomAttributeNames()) {
            CustomVariable customAttribute = motionWidget.getCustomAttribute(str);
            if (customAttribute != null && customAttribute.isContinuous()) {
                this.l.put(str, customAttribute);
            }
        }
    }
}
