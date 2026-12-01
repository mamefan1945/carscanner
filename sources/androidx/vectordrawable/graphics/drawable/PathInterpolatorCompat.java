package androidx.vectordrawable.graphics.drawable;

import android.content.Context;
import android.content.res.Resources;
import android.content.res.TypedArray;
import android.graphics.Path;
import android.graphics.PathMeasure;
import android.util.AttributeSet;
import android.view.InflateException;
import android.view.animation.Interpolator;
import defpackage.b2;
import defpackage.e72;
import defpackage.gi0;
import defpackage.jj1;
import defpackage.qf;
import defpackage.s6;
import defpackage.sa1;
import org.xmlpull.v1.XmlPullParser;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class PathInterpolatorCompat implements Interpolator {
    public static final double EPSILON = 1.0E-5d;
    public static final int MAX_NUM_POINTS = 3000;
    public float[] a;
    public float[] b;

    public PathInterpolatorCompat(Resources resources, Resources.Theme theme, AttributeSet attributeSet, XmlPullParser xmlPullParser) {
        TypedArray typedArrayE = e72.e(resources, theme, attributeSet, s6.STYLEABLE_PATH_INTERPOLATOR);
        if (e72.d(xmlPullParser, "pathData")) {
            a(sa1.d(e72.c(typedArrayE, xmlPullParser, "pathData", 4)));
        } else {
            if (xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "controlX1") == null) {
                throw new InflateException("pathInterpolator requires the controlX1 attribute");
            }
            if (xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "controlY1") == null) {
                throw new InflateException("pathInterpolator requires the controlY1 attribute");
            }
            float f = !e72.d(xmlPullParser, "controlX1") ? 0.0f : typedArrayE.getFloat(0, qf.HUE_RED);
            float f2 = !e72.d(xmlPullParser, "controlY1") ? 0.0f : typedArrayE.getFloat(1, qf.HUE_RED);
            boolean z = xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "controlX2") != null;
            if (z != (xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "controlY2") != null)) {
                throw new InflateException("pathInterpolator requires both controlX2 and controlY2 for cubic Beziers.");
            }
            if (z) {
                float f3 = !e72.d(xmlPullParser, "controlX2") ? 0.0f : typedArrayE.getFloat(2, qf.HUE_RED);
                float f4 = !e72.d(xmlPullParser, "controlY2") ? 0.0f : typedArrayE.getFloat(3, qf.HUE_RED);
                Path path = new Path();
                path.moveTo(qf.HUE_RED, qf.HUE_RED);
                path.cubicTo(f, f2, f3, f4, 1.0f, 1.0f);
                a(path);
            } else {
                Path path2 = new Path();
                path2.moveTo(qf.HUE_RED, qf.HUE_RED);
                path2.quadTo(f, f2, 1.0f, 1.0f);
                a(path2);
            }
        }
        typedArrayE.recycle();
    }

    public final void a(Path path) {
        int i = 0;
        PathMeasure pathMeasure = new PathMeasure(path, false);
        float length = pathMeasure.getLength();
        int iMin = Math.min(3000, ((int) (length / 0.002f)) + 1);
        if (iMin <= 0) {
            gi0.j("The Path has a invalid length ", length);
            return;
        }
        this.a = new float[iMin];
        this.b = new float[iMin];
        float[] fArr = new float[2];
        for (int i2 = 0; i2 < iMin; i2++) {
            pathMeasure.getPosTan((i2 * length) / (iMin - 1), fArr, null);
            this.a[i2] = fArr[0];
            this.b[i2] = fArr[1];
        }
        if (Math.abs(this.a[0]) <= 1.0E-5d && Math.abs(this.b[0]) <= 1.0E-5d) {
            int i3 = iMin - 1;
            if (Math.abs(this.a[i3] - 1.0f) <= 1.0E-5d && Math.abs(this.b[i3] - 1.0f) <= 1.0E-5d) {
                float f = qf.HUE_RED;
                int i4 = 0;
                while (i < iMin) {
                    float[] fArr2 = this.a;
                    int i5 = i4 + 1;
                    float f2 = fArr2[i4];
                    if (f2 < f) {
                        gi0.j("The Path cannot loop back on itself, x :", f2);
                        return;
                    }
                    fArr2[i] = f2;
                    i++;
                    f = f2;
                    i4 = i5;
                }
                if (pathMeasure.nextContour()) {
                    jj1.h("The Path should be continuous, can't have 2+ contours");
                    return;
                }
                return;
            }
        }
        int i6 = iMin - 1;
        throw new IllegalArgumentException("The Path must start at (0,0) and end at (1,1) start: " + this.a[0] + "," + this.b[0] + " end:" + this.a[i6] + "," + this.b[i6]);
    }

    @Override // android.animation.TimeInterpolator
    public float getInterpolation(float f) {
        float[] fArr;
        if (f <= qf.HUE_RED) {
            return qf.HUE_RED;
        }
        if (f >= 1.0f) {
            return 1.0f;
        }
        int length = this.a.length - 1;
        int i = 0;
        while (true) {
            int i2 = length - i;
            fArr = this.a;
            if (i2 <= 1) {
                break;
            }
            int i3 = (i + length) / 2;
            if (f < fArr[i3]) {
                length = i3;
            } else {
                i = i3;
            }
        }
        float f2 = fArr[length];
        float f3 = fArr[i];
        float f4 = f2 - f3;
        float[] fArr2 = this.b;
        if (f4 == qf.HUE_RED) {
            return fArr2[i];
        }
        float f5 = fArr2[i];
        return b2.g(fArr2[length], f5, (f - f3) / f4, f5);
    }

    public PathInterpolatorCompat(Context context, AttributeSet attributeSet, XmlPullParser xmlPullParser) {
        this(context.getResources(), context.getTheme(), attributeSet, xmlPullParser);
    }
}
