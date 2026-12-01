package androidx.constraintlayout.core.motion;

import androidx.constraintlayout.core.motion.utils.TypedValues;
import defpackage.b2;
import defpackage.kq0;
import defpackage.p11;
import defpackage.qf;
import defpackage.t31;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class CustomVariable {
    public final String a;
    public final int b;
    public int c;
    public float d;
    public String e;
    public boolean f;

    public CustomVariable(CustomVariable customVariable) {
        this.c = Integer.MIN_VALUE;
        this.d = Float.NaN;
        this.e = null;
        this.a = customVariable.a;
        this.b = customVariable.b;
        this.c = customVariable.c;
        this.d = customVariable.d;
        this.e = customVariable.e;
        this.f = customVariable.f;
    }

    public static int a(int i) {
        int i2 = (i & (~(i >> 31))) - 255;
        return (i2 & (i2 >> 31)) + p11.ACTION_MASK;
    }

    public static String colorString(int i) {
        String str = "00000000" + Integer.toHexString(i);
        return "#".concat(str.substring(str.length() - 8));
    }

    public static int hsvToRgb(float f, float f2, float f3) {
        float f4 = f * 6.0f;
        int i = (int) f4;
        float f5 = f4 - i;
        float f6 = f3 * 255.0f;
        int iG = (int) b2.g(1.0f, f2, f6, 0.5f);
        int i2 = (int) (((1.0f - (f5 * f2)) * f6) + 0.5f);
        int i3 = (int) (((1.0f - ((1.0f - f5) * f2)) * f6) + 0.5f);
        int i4 = (int) (f6 + 0.5f);
        if (i == 0) {
            return ((i4 << 16) + (i3 << 8) + iG) | (-16777216);
        }
        if (i == 1) {
            return ((i2 << 16) + (i4 << 8) + iG) | (-16777216);
        }
        if (i == 2) {
            return ((iG << 16) + (i4 << 8) + i3) | (-16777216);
        }
        if (i == 3) {
            return ((iG << 16) + (i2 << 8) + i4) | (-16777216);
        }
        if (i == 4) {
            return ((i3 << 16) + (iG << 8) + i4) | (-16777216);
        }
        if (i != 5) {
            return 0;
        }
        return ((i4 << 16) + (iG << 8) + i2) | (-16777216);
    }

    public static int rgbaTocColor(float f, float f2, float f3, float f4) {
        int iA = a((int) (f * 255.0f));
        int iA2 = a((int) (f2 * 255.0f));
        return (iA << 16) | (a((int) (f4 * 255.0f)) << 24) | (iA2 << 8) | a((int) (f3 * 255.0f));
    }

    public void applyToWidget(MotionWidget motionWidget) {
        String str = this.a;
        int i = this.b;
        switch (i) {
            case 900:
            case TypedValues.Custom.TYPE_COLOR /* 902 */:
            case TypedValues.Custom.TYPE_REFERENCE /* 906 */:
                motionWidget.setCustomAttribute(str, i, this.c);
                break;
            case TypedValues.Custom.TYPE_FLOAT /* 901 */:
            case TypedValues.Custom.TYPE_DIMENSION /* 905 */:
                motionWidget.setCustomAttribute(str, i, this.d);
                break;
            case TypedValues.Custom.TYPE_STRING /* 903 */:
                motionWidget.setCustomAttribute(str, i, this.e);
                break;
            case TypedValues.Custom.TYPE_BOOLEAN /* 904 */:
                motionWidget.setCustomAttribute(str, i, this.f);
                break;
        }
    }

    public CustomVariable copy() {
        return new CustomVariable(this);
    }

    public boolean diff(CustomVariable customVariable) {
        if (customVariable != null) {
            int i = customVariable.b;
            int i2 = this.b;
            if (i2 == i) {
                switch (i2) {
                    case 900:
                    case TypedValues.Custom.TYPE_REFERENCE /* 906 */:
                        if (this.c == customVariable.c) {
                            return true;
                        }
                        break;
                    case TypedValues.Custom.TYPE_FLOAT /* 901 */:
                        return this.d == customVariable.d;
                    case TypedValues.Custom.TYPE_COLOR /* 902 */:
                        return this.c == customVariable.c;
                    case TypedValues.Custom.TYPE_STRING /* 903 */:
                        return this.c == customVariable.c;
                    case TypedValues.Custom.TYPE_BOOLEAN /* 904 */:
                        return this.f == customVariable.f;
                    case TypedValues.Custom.TYPE_DIMENSION /* 905 */:
                        return this.d == customVariable.d;
                    default:
                        return false;
                }
            }
        }
        return false;
    }

    public boolean getBooleanValue() {
        return this.f;
    }

    public int getColorValue() {
        return this.c;
    }

    public float getFloatValue() {
        return this.d;
    }

    public int getIntegerValue() {
        return this.c;
    }

    public int getInterpolatedColor(float[] fArr) {
        return (a((int) (((float) Math.pow(fArr[0], 0.45454545454545453d)) * 255.0f)) << 16) | (a((int) (fArr[3] * 255.0f)) << 24) | (a((int) (((float) Math.pow(fArr[1], 0.45454545454545453d)) * 255.0f)) << 8) | a((int) (((float) Math.pow(fArr[2], 0.45454545454545453d)) * 255.0f));
    }

    public String getName() {
        return this.a;
    }

    public String getStringValue() {
        return this.e;
    }

    public int getType() {
        return this.b;
    }

    public float getValueToInterpolate() {
        switch (this.b) {
            case 900:
                return this.c;
            case TypedValues.Custom.TYPE_FLOAT /* 901 */:
                return this.d;
            case TypedValues.Custom.TYPE_COLOR /* 902 */:
                t31.b("Color does not have a single color to interpolate");
                return qf.HUE_RED;
            case TypedValues.Custom.TYPE_STRING /* 903 */:
                t31.b("Cannot interpolate String");
                return qf.HUE_RED;
            case TypedValues.Custom.TYPE_BOOLEAN /* 904 */:
                if (this.f) {
                    return 1.0f;
                }
                return qf.HUE_RED;
            case TypedValues.Custom.TYPE_DIMENSION /* 905 */:
                return this.d;
            default:
                return Float.NaN;
        }
    }

    public void getValuesToInterpolate(float[] fArr) {
        switch (this.b) {
            case 900:
                fArr[0] = this.c;
                break;
            case TypedValues.Custom.TYPE_FLOAT /* 901 */:
                fArr[0] = this.d;
                break;
            case TypedValues.Custom.TYPE_COLOR /* 902 */:
                int i = this.c;
                int i2 = (i >> 24) & p11.ACTION_MASK;
                int i3 = (i >> 16) & p11.ACTION_MASK;
                int i4 = (i >> 8) & p11.ACTION_MASK;
                int i5 = i & p11.ACTION_MASK;
                float fPow = (float) Math.pow(i3 / 255.0f, 2.2d);
                float fPow2 = (float) Math.pow(i4 / 255.0f, 2.2d);
                float fPow3 = (float) Math.pow(i5 / 255.0f, 2.2d);
                fArr[0] = fPow;
                fArr[1] = fPow2;
                fArr[2] = fPow3;
                fArr[3] = i2 / 255.0f;
                break;
            case TypedValues.Custom.TYPE_STRING /* 903 */:
                t31.b("Cannot interpolate String");
                break;
            case TypedValues.Custom.TYPE_BOOLEAN /* 904 */:
                fArr[0] = this.f ? 1.0f : qf.HUE_RED;
                break;
            case TypedValues.Custom.TYPE_DIMENSION /* 905 */:
                fArr[0] = this.d;
                break;
        }
    }

    public boolean isContinuous() {
        int i = this.b;
        return (i == 903 || i == 904 || i == 906) ? false : true;
    }

    public int numberOfInterpolatedValues() {
        return this.b != 902 ? 1 : 4;
    }

    public void setBooleanValue(boolean z) {
        this.f = z;
    }

    public void setFloatValue(float f) {
        this.d = f;
    }

    public void setIntValue(int i) {
        this.c = i;
    }

    public void setInterpolatedValue(MotionWidget motionWidget, float[] fArr) {
        String str = this.a;
        int i = this.b;
        switch (i) {
            case 900:
                motionWidget.setCustomAttribute(str, i, (int) fArr[0]);
                break;
            case TypedValues.Custom.TYPE_FLOAT /* 901 */:
            case TypedValues.Custom.TYPE_DIMENSION /* 905 */:
                motionWidget.setCustomAttribute(str, i, fArr[0]);
                break;
            case TypedValues.Custom.TYPE_COLOR /* 902 */:
                motionWidget.setCustomAttribute(str, i, (a((int) (fArr[3] * 255.0f)) << 24) | (a((int) (((float) Math.pow(fArr[0], 0.45454545454545453d)) * 255.0f)) << 16) | (a((int) (((float) Math.pow(fArr[1], 0.45454545454545453d)) * 255.0f)) << 8) | a((int) (((float) Math.pow(fArr[2], 0.45454545454545453d)) * 255.0f)));
                break;
            case TypedValues.Custom.TYPE_STRING /* 903 */:
            case TypedValues.Custom.TYPE_REFERENCE /* 906 */:
                kq0.j(str, "unable to interpolate ");
                break;
            case TypedValues.Custom.TYPE_BOOLEAN /* 904 */:
                motionWidget.setCustomAttribute(str, i, fArr[0] > 0.5f);
                break;
        }
    }

    public void setStringValue(String str) {
        this.e = str;
    }

    public void setValue(float[] fArr) {
        switch (this.b) {
            case 900:
            case TypedValues.Custom.TYPE_REFERENCE /* 906 */:
                this.c = (int) fArr[0];
                break;
            case TypedValues.Custom.TYPE_FLOAT /* 901 */:
            case TypedValues.Custom.TYPE_DIMENSION /* 905 */:
                this.d = fArr[0];
                break;
            case TypedValues.Custom.TYPE_COLOR /* 902 */:
                this.c = ((Math.round(fArr[3] * 255.0f) & p11.ACTION_MASK) << 24) | ((Math.round(((float) Math.pow(fArr[0], 0.5d)) * 255.0f) & p11.ACTION_MASK) << 16) | ((Math.round(((float) Math.pow(fArr[1], 0.5d)) * 255.0f) & p11.ACTION_MASK) << 8) | (Math.round(((float) Math.pow(fArr[2], 0.5d)) * 255.0f) & p11.ACTION_MASK);
                break;
            case TypedValues.Custom.TYPE_STRING /* 903 */:
                t31.b("Cannot interpolate String");
                break;
            case TypedValues.Custom.TYPE_BOOLEAN /* 904 */:
                this.f = ((double) fArr[0]) > 0.5d;
                break;
        }
    }

    public final String toString() {
        String str = this.a + ':';
        switch (this.b) {
            case 900:
                return str + this.c;
            case TypedValues.Custom.TYPE_FLOAT /* 901 */:
                return str + this.d;
            case TypedValues.Custom.TYPE_COLOR /* 902 */:
                return str + colorString(this.c);
            case TypedValues.Custom.TYPE_STRING /* 903 */:
                return str + this.e;
            case TypedValues.Custom.TYPE_BOOLEAN /* 904 */:
                return str + Boolean.valueOf(this.f);
            case TypedValues.Custom.TYPE_DIMENSION /* 905 */:
                return str + this.d;
            default:
                return str.concat("????");
        }
    }

    public CustomVariable(String str, int i, String str2) {
        this.c = Integer.MIN_VALUE;
        this.d = Float.NaN;
        this.a = str;
        this.b = i;
        this.e = str2;
    }

    public CustomVariable(String str, int i, int i2) {
        this.c = Integer.MIN_VALUE;
        this.d = Float.NaN;
        this.e = null;
        this.a = str;
        this.b = i;
        if (i == 901) {
            this.d = i2;
        } else {
            this.c = i2;
        }
    }

    public CustomVariable(String str, int i, float f) {
        this.c = Integer.MIN_VALUE;
        this.e = null;
        this.a = str;
        this.b = i;
        this.d = f;
    }

    public CustomVariable(String str, int i, boolean z) {
        this.c = Integer.MIN_VALUE;
        this.d = Float.NaN;
        this.e = null;
        this.a = str;
        this.b = i;
        this.f = z;
    }

    public CustomVariable(String str, int i) {
        this.c = Integer.MIN_VALUE;
        this.d = Float.NaN;
        this.e = null;
        this.a = str;
        this.b = i;
    }

    public CustomVariable(String str, int i, Object obj) {
        this.c = Integer.MIN_VALUE;
        this.d = Float.NaN;
        this.e = null;
        this.a = str;
        this.b = i;
        setValue(obj);
    }

    public CustomVariable(CustomVariable customVariable, Object obj) {
        this.c = Integer.MIN_VALUE;
        this.d = Float.NaN;
        this.e = null;
        this.a = customVariable.a;
        this.b = customVariable.b;
        setValue(obj);
    }

    public void setValue(Object obj) {
        switch (this.b) {
            case 900:
            case TypedValues.Custom.TYPE_REFERENCE /* 906 */:
                this.c = ((Integer) obj).intValue();
                break;
            case TypedValues.Custom.TYPE_FLOAT /* 901 */:
                this.d = ((Float) obj).floatValue();
                break;
            case TypedValues.Custom.TYPE_COLOR /* 902 */:
                this.c = ((Integer) obj).intValue();
                break;
            case TypedValues.Custom.TYPE_STRING /* 903 */:
                this.e = (String) obj;
                break;
            case TypedValues.Custom.TYPE_BOOLEAN /* 904 */:
                this.f = ((Boolean) obj).booleanValue();
                break;
            case TypedValues.Custom.TYPE_DIMENSION /* 905 */:
                this.d = ((Float) obj).floatValue();
                break;
        }
    }
}
