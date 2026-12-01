package androidx.constraintlayout.core.motion;

import androidx.core.view.ViewCompat;
import defpackage.b2;
import defpackage.p11;
import defpackage.qf;
import defpackage.t31;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class CustomAttribute {
    public final String a;
    public final AttributeType b;
    public int c;
    public float d;
    public boolean e;
    public int f;

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class AttributeType {
        public static final AttributeType BOOLEAN_TYPE;
        public static final AttributeType COLOR_DRAWABLE_TYPE;
        public static final AttributeType COLOR_TYPE;
        public static final AttributeType DIMENSION_TYPE;
        public static final AttributeType FLOAT_TYPE;
        public static final AttributeType INT_TYPE;
        public static final AttributeType REFERENCE_TYPE;
        public static final AttributeType STRING_TYPE;
        public static final /* synthetic */ AttributeType[] a;

        static {
            AttributeType attributeType = new AttributeType("INT_TYPE", 0);
            INT_TYPE = attributeType;
            AttributeType attributeType2 = new AttributeType("FLOAT_TYPE", 1);
            FLOAT_TYPE = attributeType2;
            AttributeType attributeType3 = new AttributeType("COLOR_TYPE", 2);
            COLOR_TYPE = attributeType3;
            AttributeType attributeType4 = new AttributeType("COLOR_DRAWABLE_TYPE", 3);
            COLOR_DRAWABLE_TYPE = attributeType4;
            AttributeType attributeType5 = new AttributeType("STRING_TYPE", 4);
            STRING_TYPE = attributeType5;
            AttributeType attributeType6 = new AttributeType("BOOLEAN_TYPE", 5);
            BOOLEAN_TYPE = attributeType6;
            AttributeType attributeType7 = new AttributeType("DIMENSION_TYPE", 6);
            DIMENSION_TYPE = attributeType7;
            AttributeType attributeType8 = new AttributeType("REFERENCE_TYPE", 7);
            REFERENCE_TYPE = attributeType8;
            a = new AttributeType[]{attributeType, attributeType2, attributeType3, attributeType4, attributeType5, attributeType6, attributeType7, attributeType8};
        }

        public static AttributeType valueOf(String str) {
            return (AttributeType) Enum.valueOf(AttributeType.class, str);
        }

        public static AttributeType[] values() {
            return (AttributeType[]) a.clone();
        }
    }

    public CustomAttribute(CustomAttribute customAttribute, Object obj) {
        this.a = customAttribute.a;
        this.b = customAttribute.b;
        setValue(obj);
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

    public boolean diff(CustomAttribute customAttribute) {
        if (customAttribute != null) {
            AttributeType attributeType = customAttribute.b;
            AttributeType attributeType2 = this.b;
            if (attributeType2 == attributeType) {
                switch (attributeType2.ordinal()) {
                    case 0:
                    case 7:
                        if (this.c == customAttribute.c) {
                            return true;
                        }
                        break;
                    case 1:
                        return this.d == customAttribute.d;
                    case 2:
                    case 3:
                        return this.f == customAttribute.f;
                    case 4:
                        return this.c == customAttribute.c;
                    case 5:
                        return this.e == customAttribute.e;
                    case 6:
                        return this.d == customAttribute.d;
                    default:
                        return false;
                }
            }
        }
        return false;
    }

    public AttributeType getType() {
        return this.b;
    }

    public float getValueToInterpolate() {
        switch (this.b.ordinal()) {
            case 0:
                return this.c;
            case 1:
                return this.d;
            case 2:
            case 3:
                t31.b("Color does not have a single color to interpolate");
                return qf.HUE_RED;
            case 4:
                t31.b("Cannot interpolate String");
                return qf.HUE_RED;
            case 5:
                if (this.e) {
                    return 1.0f;
                }
                return qf.HUE_RED;
            case 6:
                return this.d;
            default:
                return Float.NaN;
        }
    }

    public void getValuesToInterpolate(float[] fArr) {
        switch (this.b.ordinal()) {
            case 0:
                fArr[0] = this.c;
                break;
            case 1:
                fArr[0] = this.d;
                break;
            case 2:
            case 3:
                int i = this.f;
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
            case 4:
                t31.b("Color does not have a single color to interpolate");
                break;
            case 5:
                fArr[0] = this.e ? 1.0f : qf.HUE_RED;
                break;
            case 6:
                fArr[0] = this.d;
                break;
        }
    }

    public boolean isContinuous() {
        int iOrdinal = this.b.ordinal();
        return (iOrdinal == 4 || iOrdinal == 5 || iOrdinal == 7) ? false : true;
    }

    public int numberOfInterpolatedValues() {
        int iOrdinal = this.b.ordinal();
        return (iOrdinal == 2 || iOrdinal == 3) ? 4 : 1;
    }

    public void setColorValue(int i) {
        this.f = i;
    }

    public void setFloatValue(float f) {
        this.d = f;
    }

    public void setIntValue(int i) {
        this.c = i;
    }

    public void setValue(float[] fArr) {
        switch (this.b.ordinal()) {
            case 0:
            case 7:
                this.c = (int) fArr[0];
                break;
            case 1:
                this.d = fArr[0];
                break;
            case 2:
            case 3:
                int iHsvToRgb = hsvToRgb(fArr[0], fArr[1], fArr[2]);
                this.f = iHsvToRgb;
                int i = iHsvToRgb & ViewCompat.MEASURED_SIZE_MASK;
                int i2 = (int) (fArr[3] * 255.0f);
                int i3 = (i2 & (~(i2 >> 31))) - 255;
                this.f = (((i3 & (i3 >> 31)) + p11.ACTION_MASK) << 24) | i;
                break;
            case 4:
                t31.b("Color does not have a single color to interpolate");
                break;
            case 5:
                this.e = ((double) fArr[0]) > 0.5d;
                break;
            case 6:
                this.d = fArr[0];
                break;
        }
    }

    public CustomAttribute(String str, AttributeType attributeType, Object obj, boolean z) {
        this.a = str;
        this.b = attributeType;
        setValue(obj);
    }

    public CustomAttribute(String str, AttributeType attributeType) {
        this.a = str;
        this.b = attributeType;
    }

    public void setStringValue(String str) {
    }

    public void setValue(Object obj) {
        switch (this.b.ordinal()) {
            case 0:
            case 7:
                this.c = ((Integer) obj).intValue();
                break;
            case 1:
                this.d = ((Float) obj).floatValue();
                break;
            case 2:
            case 3:
                this.f = ((Integer) obj).intValue();
                break;
            case 4:
                break;
            case 5:
                this.e = ((Boolean) obj).booleanValue();
                break;
            case 6:
                this.d = ((Float) obj).floatValue();
                break;
        }
    }
}
