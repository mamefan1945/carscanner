package androidx.transition;

import android.content.Context;
import android.content.res.TypedArray;
import android.graphics.Path;
import android.util.AttributeSet;
import defpackage.b2;
import defpackage.e72;
import defpackage.jj1;
import defpackage.qf;
import defpackage.wm3;
import org.xmlpull.v1.XmlPullParser;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ArcMotion extends PathMotion {
    public static final float g = (float) Math.tan(Math.toRadians(35.0d));
    public float a;
    public float b;
    public float c;
    public float d;
    public float e;
    public float f;

    public ArcMotion(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        float f = qf.HUE_RED;
        this.a = qf.HUE_RED;
        this.b = qf.HUE_RED;
        this.c = 70.0f;
        this.d = qf.HUE_RED;
        this.e = qf.HUE_RED;
        this.f = g;
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, wm3.j);
        XmlPullParser xmlPullParser = (XmlPullParser) attributeSet;
        setMinimumVerticalAngle(!e72.d(xmlPullParser, "minimumVerticalAngle") ? 0.0f : typedArrayObtainStyledAttributes.getFloat(1, qf.HUE_RED));
        setMinimumHorizontalAngle(xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "minimumHorizontalAngle") != null ? typedArrayObtainStyledAttributes.getFloat(0, qf.HUE_RED) : f);
        setMaximumAngle(xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "maximumAngle") != null ? typedArrayObtainStyledAttributes.getFloat(2, 70.0f) : 70.0f);
        typedArrayObtainStyledAttributes.recycle();
    }

    public static float a(float f) {
        if (f >= qf.HUE_RED && f <= 90.0f) {
            return (float) Math.tan(Math.toRadians(f / 2.0f));
        }
        jj1.h("Arc must be between 0 and 90 degrees");
        return qf.HUE_RED;
    }

    public float getMaximumAngle() {
        return this.c;
    }

    public float getMinimumHorizontalAngle() {
        return this.a;
    }

    public float getMinimumVerticalAngle() {
        return this.b;
    }

    @Override // androidx.transition.PathMotion
    public Path getPath(float f, float f2, float f3, float f4) {
        float fG;
        float fG2;
        float f5;
        Path path = new Path();
        path.moveTo(f, f2);
        float f6 = f3 - f;
        float f7 = f4 - f2;
        float f8 = (f7 * f7) + (f6 * f6);
        float f9 = (f + f3) / 2.0f;
        float f10 = (f2 + f4) / 2.0f;
        float f11 = 0.25f * f8;
        boolean z = f2 > f4;
        if (Math.abs(f6) < Math.abs(f7)) {
            float fAbs = Math.abs(f8 / (f7 * 2.0f));
            if (z) {
                fG2 = fAbs + f4;
                fG = f3;
            } else {
                fG2 = fAbs + f2;
                fG = f;
            }
            f5 = this.e;
        } else {
            float f12 = f8 / (f6 * 2.0f);
            if (z) {
                fG2 = f2;
                fG = f12 + f;
            } else {
                fG = f3 - f12;
                fG2 = f4;
            }
            f5 = this.d;
        }
        float f13 = f11 * f5 * f5;
        float f14 = f9 - fG;
        float f15 = f10 - fG2;
        float f16 = (f15 * f15) + (f14 * f14);
        float f17 = this.f;
        float f18 = f11 * f17 * f17;
        if (f16 >= f13) {
            f13 = f16 > f18 ? f18 : 0.0f;
        }
        if (f13 != qf.HUE_RED) {
            float fSqrt = (float) Math.sqrt(f13 / f16);
            fG = b2.g(fG, f9, fSqrt, f9);
            fG2 = b2.g(fG2, f10, fSqrt, f10);
        }
        path.cubicTo((f + fG) / 2.0f, (f2 + fG2) / 2.0f, (fG + f3) / 2.0f, (fG2 + f4) / 2.0f, f3, f4);
        return path;
    }

    public void setMaximumAngle(float f) {
        this.c = f;
        this.f = a(f);
    }

    public void setMinimumHorizontalAngle(float f) {
        this.a = f;
        this.d = a(f);
    }

    public void setMinimumVerticalAngle(float f) {
        this.b = f;
        this.e = a(f);
    }

    public ArcMotion() {
        this.a = qf.HUE_RED;
        this.b = qf.HUE_RED;
        this.c = 70.0f;
        this.d = qf.HUE_RED;
        this.e = qf.HUE_RED;
        this.f = g;
    }
}
