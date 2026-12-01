package androidx.constraintlayout.core.dsl;

import androidx.constraintlayout.core.motion.utils.TypedValues;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class KeyAttributes extends Keys {
    protected String TYPE;
    public String[] a;
    public String b;
    public Fit c;
    public Visibility[] d;
    public float[] e;
    public float[] f;
    public float[] g;
    public float[] h;
    public float[] i;
    public float[] j;
    public float[] k;
    public float[] l;
    public float[] m;
    public float[] n;
    public float[] o;
    public float[] p;

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Fit {
        public static final Fit LINEAR;
        public static final Fit SPLINE;
        public static final /* synthetic */ Fit[] a;

        static {
            Fit fit = new Fit("SPLINE", 0);
            SPLINE = fit;
            Fit fit2 = new Fit("LINEAR", 1);
            LINEAR = fit2;
            a = new Fit[]{fit, fit2};
        }

        public static Fit valueOf(String str) {
            return (Fit) Enum.valueOf(Fit.class, str);
        }

        public static Fit[] values() {
            return (Fit[]) a.clone();
        }
    }

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Visibility {
        public static final Visibility GONE;
        public static final Visibility INVISIBLE;
        public static final Visibility VISIBLE;
        public static final /* synthetic */ Visibility[] a;

        static {
            Visibility visibility = new Visibility("VISIBLE", 0);
            VISIBLE = visibility;
            Visibility visibility2 = new Visibility("INVISIBLE", 1);
            INVISIBLE = visibility2;
            Visibility visibility3 = new Visibility("GONE", 2);
            GONE = visibility3;
            a = new Visibility[]{visibility, visibility2, visibility3};
        }

        public static Visibility valueOf(String str) {
            return (Visibility) Enum.valueOf(Visibility.class, str);
        }

        public static Visibility[] values() {
            return (Visibility[]) a.clone();
        }
    }

    public void attributesToString(StringBuilder sb) {
        append(sb, TypedValues.AttributesType.S_TARGET, this.a);
        sb.append("frame:");
        sb.append(Arrays.toString((int[]) null));
        sb.append(",\n");
        append(sb, "easing", this.b);
        if (this.c != null) {
            sb.append("fit:'");
            sb.append(this.c);
            sb.append("',\n");
        }
        if (this.d != null) {
            sb.append("visibility:'");
            sb.append(Arrays.toString(this.d));
            sb.append("',\n");
        }
        append(sb, "alpha", this.e);
        append(sb, "rotationX", this.g);
        append(sb, "rotationY", this.h);
        append(sb, "rotationZ", this.f);
        append(sb, "pivotX", this.i);
        append(sb, "pivotY", this.j);
        append(sb, "pathRotate", this.k);
        append(sb, "scaleX", this.l);
        append(sb, "scaleY", this.m);
        append(sb, "translationX", this.n);
        append(sb, "translationY", this.o);
        append(sb, "translationZ", this.p);
    }

    public float[] getAlpha() {
        return this.e;
    }

    public Fit getCurveFit() {
        return this.c;
    }

    public float[] getPivotX() {
        return this.i;
    }

    public float[] getPivotY() {
        return this.j;
    }

    public float[] getRotation() {
        return this.f;
    }

    public float[] getRotationX() {
        return this.g;
    }

    public float[] getRotationY() {
        return this.h;
    }

    public float[] getScaleX() {
        return this.l;
    }

    public float[] getScaleY() {
        return this.m;
    }

    public String[] getTarget() {
        return this.a;
    }

    public String getTransitionEasing() {
        return this.b;
    }

    public float[] getTransitionPathRotate() {
        return this.k;
    }

    public float[] getTranslationX() {
        return this.n;
    }

    public float[] getTranslationY() {
        return this.o;
    }

    public float[] getTranslationZ() {
        return this.p;
    }

    public Visibility[] getVisibility() {
        return this.d;
    }

    public void setAlpha(float... fArr) {
        this.e = fArr;
    }

    public void setCurveFit(Fit fit) {
        this.c = fit;
    }

    public void setPivotX(float... fArr) {
        this.i = fArr;
    }

    public void setPivotY(float... fArr) {
        this.j = fArr;
    }

    public void setRotation(float... fArr) {
        this.f = fArr;
    }

    public void setRotationX(float... fArr) {
        this.g = fArr;
    }

    public void setRotationY(float... fArr) {
        this.h = fArr;
    }

    public void setScaleX(float[] fArr) {
        this.l = fArr;
    }

    public void setScaleY(float[] fArr) {
        this.m = fArr;
    }

    public void setTarget(String[] strArr) {
        this.a = strArr;
    }

    public void setTransitionEasing(String str) {
        this.b = str;
    }

    public void setTransitionPathRotate(float... fArr) {
        this.k = fArr;
    }

    public void setTranslationX(float[] fArr) {
        this.n = fArr;
    }

    public void setTranslationY(float[] fArr) {
        this.o = fArr;
    }

    public void setTranslationZ(float[] fArr) {
        this.p = fArr;
    }

    public void setVisibility(Visibility... visibilityArr) {
        this.d = visibilityArr;
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder();
        sb.append(this.TYPE);
        sb.append(":{\n");
        attributesToString(sb);
        sb.append("},\n");
        return sb.toString();
    }
}
