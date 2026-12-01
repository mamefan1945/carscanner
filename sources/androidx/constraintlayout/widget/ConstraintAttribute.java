package androidx.constraintlayout.widget;

import android.content.Context;
import android.content.res.TypedArray;
import android.graphics.Color;
import android.graphics.drawable.ColorDrawable;
import android.graphics.drawable.Drawable;
import android.util.Log;
import android.util.TypedValue;
import android.util.Xml;
import android.view.View;
import androidx.core.view.ViewCompat;
import defpackage.b2;
import defpackage.gi1;
import defpackage.p11;
import defpackage.qf;
import defpackage.t31;
import java.lang.reflect.InvocationTargetException;
import java.lang.reflect.Method;
import java.util.HashMap;
import org.xmlpull.v1.XmlPullParser;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ConstraintAttribute {
    public final boolean a;
    public final String b;
    public final AttributeType c;
    public int d;
    public float e;
    public String f;
    public boolean g;
    public int h;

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

    public ConstraintAttribute(ConstraintAttribute constraintAttribute, Object obj) {
        this.a = false;
        this.b = constraintAttribute.b;
        this.c = constraintAttribute.c;
        setValue(obj);
    }

    public static HashMap<String, ConstraintAttribute> extractAttributes(HashMap<String, ConstraintAttribute> map, View view) {
        HashMap<String, ConstraintAttribute> map2 = new HashMap<>();
        Class<?> cls = view.getClass();
        for (String str : map.keySet()) {
            ConstraintAttribute constraintAttribute = map.get(str);
            try {
                if (str.equals("BackgroundColor")) {
                    map2.put(str, new ConstraintAttribute(constraintAttribute, Integer.valueOf(((ColorDrawable) view.getBackground()).getColor())));
                } else {
                    map2.put(str, new ConstraintAttribute(constraintAttribute, cls.getMethod("getMap" + str, null).invoke(view, null)));
                }
            } catch (IllegalAccessException e) {
                StringBuilder sbV = b2.v(" Custom Attribute \"", str, "\" not found on ");
                sbV.append(cls.getName());
                Log.e("TransitionLayout", sbV.toString(), e);
            } catch (NoSuchMethodException e2) {
                Log.e("TransitionLayout", cls.getName() + " must have a method " + str, e2);
            } catch (InvocationTargetException e3) {
                StringBuilder sbV2 = b2.v(" Custom Attribute \"", str, "\" not found on ");
                sbV2.append(cls.getName());
                Log.e("TransitionLayout", sbV2.toString(), e3);
            }
        }
        return map2;
    }

    public static void parse(Context context, XmlPullParser xmlPullParser, HashMap<String, ConstraintAttribute> map) {
        AttributeType attributeType;
        Object objValueOf;
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(Xml.asAttributeSet(xmlPullParser), gi1.CustomAttribute);
        int indexCount = typedArrayObtainStyledAttributes.getIndexCount();
        String string = null;
        Object objValueOf2 = null;
        AttributeType attributeType2 = null;
        boolean z = false;
        for (int i = 0; i < indexCount; i++) {
            int index = typedArrayObtainStyledAttributes.getIndex(i);
            if (index == gi1.CustomAttribute_attributeName) {
                string = typedArrayObtainStyledAttributes.getString(index);
                if (string != null && string.length() > 0) {
                    string = Character.toUpperCase(string.charAt(0)) + string.substring(1);
                }
            } else if (index == gi1.CustomAttribute_methodName) {
                string = typedArrayObtainStyledAttributes.getString(index);
                z = true;
            } else if (index == gi1.CustomAttribute_customBoolean) {
                objValueOf2 = Boolean.valueOf(typedArrayObtainStyledAttributes.getBoolean(index, false));
                attributeType2 = AttributeType.BOOLEAN_TYPE;
            } else {
                if (index == gi1.CustomAttribute_customColorValue) {
                    attributeType = AttributeType.COLOR_TYPE;
                    objValueOf = Integer.valueOf(typedArrayObtainStyledAttributes.getColor(index, 0));
                } else if (index == gi1.CustomAttribute_customColorDrawableValue) {
                    attributeType = AttributeType.COLOR_DRAWABLE_TYPE;
                    objValueOf = Integer.valueOf(typedArrayObtainStyledAttributes.getColor(index, 0));
                } else if (index == gi1.CustomAttribute_customPixelDimension) {
                    attributeType = AttributeType.DIMENSION_TYPE;
                    objValueOf = Float.valueOf(TypedValue.applyDimension(1, typedArrayObtainStyledAttributes.getDimension(index, qf.HUE_RED), context.getResources().getDisplayMetrics()));
                } else if (index == gi1.CustomAttribute_customDimension) {
                    attributeType = AttributeType.DIMENSION_TYPE;
                    objValueOf = Float.valueOf(typedArrayObtainStyledAttributes.getDimension(index, qf.HUE_RED));
                } else if (index == gi1.CustomAttribute_customFloatValue) {
                    attributeType = AttributeType.FLOAT_TYPE;
                    objValueOf = Float.valueOf(typedArrayObtainStyledAttributes.getFloat(index, Float.NaN));
                } else if (index == gi1.CustomAttribute_customIntegerValue) {
                    attributeType = AttributeType.INT_TYPE;
                    objValueOf = Integer.valueOf(typedArrayObtainStyledAttributes.getInteger(index, -1));
                } else if (index == gi1.CustomAttribute_customStringValue) {
                    attributeType = AttributeType.STRING_TYPE;
                    objValueOf = typedArrayObtainStyledAttributes.getString(index);
                } else if (index == gi1.CustomAttribute_customReference) {
                    attributeType = AttributeType.REFERENCE_TYPE;
                    int resourceId = typedArrayObtainStyledAttributes.getResourceId(index, -1);
                    if (resourceId == -1) {
                        resourceId = typedArrayObtainStyledAttributes.getInt(index, -1);
                    }
                    objValueOf = Integer.valueOf(resourceId);
                }
                Object obj = objValueOf;
                attributeType2 = attributeType;
                objValueOf2 = obj;
            }
        }
        if (string != null && objValueOf2 != null) {
            map.put(string, new ConstraintAttribute(string, attributeType2, objValueOf2, z));
        }
        typedArrayObtainStyledAttributes.recycle();
    }

    public static void setAttributes(View view, HashMap<String, ConstraintAttribute> map) {
        Class<?> cls = view.getClass();
        for (String str : map.keySet()) {
            ConstraintAttribute constraintAttribute = map.get(str);
            String strP = !constraintAttribute.a ? b2.p("set", str) : str;
            try {
                int iOrdinal = constraintAttribute.c.ordinal();
                Class<?> cls2 = Float.TYPE;
                Class<?> cls3 = Integer.TYPE;
                switch (iOrdinal) {
                    case 0:
                        cls.getMethod(strP, cls3).invoke(view, Integer.valueOf(constraintAttribute.d));
                        break;
                    case 1:
                        cls.getMethod(strP, cls2).invoke(view, Float.valueOf(constraintAttribute.e));
                        break;
                    case 2:
                        cls.getMethod(strP, cls3).invoke(view, Integer.valueOf(constraintAttribute.h));
                        break;
                    case 3:
                        Method method = cls.getMethod(strP, Drawable.class);
                        ColorDrawable colorDrawable = new ColorDrawable();
                        colorDrawable.setColor(constraintAttribute.h);
                        method.invoke(view, colorDrawable);
                        break;
                    case 4:
                        cls.getMethod(strP, CharSequence.class).invoke(view, constraintAttribute.f);
                        break;
                    case 5:
                        cls.getMethod(strP, Boolean.TYPE).invoke(view, Boolean.valueOf(constraintAttribute.g));
                        break;
                    case 6:
                        cls.getMethod(strP, cls2).invoke(view, Float.valueOf(constraintAttribute.e));
                        break;
                    case 7:
                        cls.getMethod(strP, cls3).invoke(view, Integer.valueOf(constraintAttribute.d));
                        break;
                }
            } catch (IllegalAccessException e) {
                StringBuilder sbV = b2.v(" Custom Attribute \"", str, "\" not found on ");
                sbV.append(cls.getName());
                Log.e("TransitionLayout", sbV.toString(), e);
            } catch (NoSuchMethodException e2) {
                Log.e("TransitionLayout", cls.getName() + " must have a method " + strP, e2);
            } catch (InvocationTargetException e3) {
                StringBuilder sbV2 = b2.v(" Custom Attribute \"", str, "\" not found on ");
                sbV2.append(cls.getName());
                Log.e("TransitionLayout", sbV2.toString(), e3);
            }
        }
    }

    public void applyCustom(View view) {
        Class<?> cls = view.getClass();
        boolean z = this.a;
        String str = this.b;
        String strP = !z ? b2.p("set", str) : str;
        try {
            int iOrdinal = this.c.ordinal();
            Class<?> cls2 = Integer.TYPE;
            Class<?> cls3 = Float.TYPE;
            switch (iOrdinal) {
                case 0:
                case 7:
                    cls.getMethod(strP, cls2).invoke(view, Integer.valueOf(this.d));
                    break;
                case 1:
                    cls.getMethod(strP, cls3).invoke(view, Float.valueOf(this.e));
                    break;
                case 2:
                    cls.getMethod(strP, cls2).invoke(view, Integer.valueOf(this.h));
                    break;
                case 3:
                    Method method = cls.getMethod(strP, Drawable.class);
                    ColorDrawable colorDrawable = new ColorDrawable();
                    colorDrawable.setColor(this.h);
                    method.invoke(view, colorDrawable);
                    break;
                case 4:
                    cls.getMethod(strP, CharSequence.class).invoke(view, this.f);
                    break;
                case 5:
                    cls.getMethod(strP, Boolean.TYPE).invoke(view, Boolean.valueOf(this.g));
                    break;
                case 6:
                    cls.getMethod(strP, cls3).invoke(view, Float.valueOf(this.e));
                    break;
            }
        } catch (IllegalAccessException e) {
            StringBuilder sbV = b2.v(" Custom Attribute \"", str, "\" not found on ");
            sbV.append(cls.getName());
            Log.e("TransitionLayout", sbV.toString(), e);
        } catch (NoSuchMethodException e2) {
            Log.e("TransitionLayout", cls.getName() + " must have a method " + strP, e2);
        } catch (InvocationTargetException e3) {
            StringBuilder sbV2 = b2.v(" Custom Attribute \"", str, "\" not found on ");
            sbV2.append(cls.getName());
            Log.e("TransitionLayout", sbV2.toString(), e3);
        }
    }

    public boolean diff(ConstraintAttribute constraintAttribute) {
        if (constraintAttribute != null) {
            AttributeType attributeType = constraintAttribute.c;
            AttributeType attributeType2 = this.c;
            if (attributeType2 == attributeType) {
                switch (attributeType2.ordinal()) {
                    case 0:
                    case 7:
                        if (this.d == constraintAttribute.d) {
                            return true;
                        }
                        break;
                    case 1:
                        return this.e == constraintAttribute.e;
                    case 2:
                    case 3:
                        return this.h == constraintAttribute.h;
                    case 4:
                        return this.d == constraintAttribute.d;
                    case 5:
                        return this.g == constraintAttribute.g;
                    case 6:
                        return this.e == constraintAttribute.e;
                    default:
                        return false;
                }
            }
        }
        return false;
    }

    public int getColorValue() {
        return this.h;
    }

    public float getFloatValue() {
        return this.e;
    }

    public int getIntegerValue() {
        return this.d;
    }

    public String getName() {
        return this.b;
    }

    public String getStringValue() {
        return this.f;
    }

    public AttributeType getType() {
        return this.c;
    }

    public float getValueToInterpolate() {
        switch (this.c.ordinal()) {
            case 0:
                return this.d;
            case 1:
            case 6:
                return this.e;
            case 2:
            case 3:
                t31.b("Color does not have a single color to interpolate");
                return qf.HUE_RED;
            case 4:
                t31.b("Cannot interpolate String");
                return qf.HUE_RED;
            case 5:
                if (this.g) {
                    return 1.0f;
                }
                return qf.HUE_RED;
            default:
                return Float.NaN;
        }
    }

    public void getValuesToInterpolate(float[] fArr) {
        switch (this.c.ordinal()) {
            case 0:
                fArr[0] = this.d;
                break;
            case 1:
                fArr[0] = this.e;
                break;
            case 2:
            case 3:
                int i = this.h;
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
                fArr[0] = this.g ? 1.0f : qf.HUE_RED;
                break;
            case 6:
                fArr[0] = this.e;
                break;
        }
    }

    public boolean isBooleanValue() {
        return this.g;
    }

    public boolean isContinuous() {
        int iOrdinal = this.c.ordinal();
        return (iOrdinal == 4 || iOrdinal == 5 || iOrdinal == 7) ? false : true;
    }

    public boolean isMethod() {
        return this.a;
    }

    public int numberOfInterpolatedValues() {
        int iOrdinal = this.c.ordinal();
        return (iOrdinal == 2 || iOrdinal == 3) ? 4 : 1;
    }

    public void setColorValue(int i) {
        this.h = i;
    }

    public void setFloatValue(float f) {
        this.e = f;
    }

    public void setIntValue(int i) {
        this.d = i;
    }

    public void setStringValue(String str) {
        this.f = str;
    }

    public void setValue(float[] fArr) {
        switch (this.c.ordinal()) {
            case 0:
            case 7:
                this.d = (int) fArr[0];
                break;
            case 1:
                this.e = fArr[0];
                break;
            case 2:
            case 3:
                int iHSVToColor = Color.HSVToColor(fArr);
                this.h = iHSVToColor;
                int i = iHSVToColor & ViewCompat.MEASURED_SIZE_MASK;
                int i2 = (int) (fArr[3] * 255.0f);
                int i3 = (i2 & (~(i2 >> 31))) - 255;
                this.h = (((i3 & (i3 >> 31)) + p11.ACTION_MASK) << 24) | i;
                break;
            case 4:
                t31.b("Color does not have a single color to interpolate");
                break;
            case 5:
                this.g = ((double) fArr[0]) > 0.5d;
                break;
            case 6:
                this.e = fArr[0];
                break;
        }
    }

    public ConstraintAttribute(String str, AttributeType attributeType, Object obj, boolean z) {
        this.b = str;
        this.c = attributeType;
        this.a = z;
        setValue(obj);
    }

    public ConstraintAttribute(String str, AttributeType attributeType) {
        this.a = false;
        this.b = str;
        this.c = attributeType;
    }

    public void setValue(Object obj) {
        switch (this.c.ordinal()) {
            case 0:
            case 7:
                this.d = ((Integer) obj).intValue();
                break;
            case 1:
                this.e = ((Float) obj).floatValue();
                break;
            case 2:
            case 3:
                this.h = ((Integer) obj).intValue();
                break;
            case 4:
                this.f = (String) obj;
                break;
            case 5:
                this.g = ((Boolean) obj).booleanValue();
                break;
            case 6:
                this.e = ((Float) obj).floatValue();
                break;
        }
    }
}
