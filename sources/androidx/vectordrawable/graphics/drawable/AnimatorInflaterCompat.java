package androidx.vectordrawable.graphics.drawable;

import android.animation.Animator;
import android.animation.AnimatorInflater;
import android.animation.AnimatorSet;
import android.animation.Keyframe;
import android.animation.ObjectAnimator;
import android.animation.PropertyValuesHolder;
import android.animation.ValueAnimator;
import android.content.Context;
import android.content.res.Resources;
import android.content.res.TypedArray;
import android.content.res.XmlResourceParser;
import android.graphics.Path;
import android.graphics.PathMeasure;
import android.os.Build;
import android.util.AttributeSet;
import android.util.TypedValue;
import android.util.Xml;
import android.view.InflateException;
import androidx.constraintlayout.core.motion.utils.TypedValues;
import com.google.android.gms.measurement.api.AppMeasurementSdk;
import defpackage.dx0;
import defpackage.e72;
import defpackage.l7;
import defpackage.my1;
import defpackage.qf;
import defpackage.ra1;
import defpackage.s6;
import defpackage.sa1;
import java.io.IOException;
import java.util.ArrayList;
import org.xmlpull.v1.XmlPullParser;
import org.xmlpull.v1.XmlPullParserException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class AnimatorInflaterCompat {
    private AnimatorInflaterCompat() {
    }

    /* JADX WARN: Code duplicated, block: B:198:0x038e  */
    public static Animator a(Context context, Resources resources, Resources.Theme theme, XmlPullParser xmlPullParser, AttributeSet attributeSet, AnimatorSet animatorSet, int i, float f) throws XmlPullParserException, IOException {
        int i2;
        PropertyValuesHolder[] propertyValuesHolderArr;
        int i3;
        int i4;
        String str;
        int i5;
        int i6;
        PropertyValuesHolder propertyValuesHolderB;
        int size;
        int i7;
        Keyframe keyframeOfFloat;
        ValueAnimator valueAnimatorLoadAnimator;
        int depth = xmlPullParser.getDepth();
        Animator animator = null;
        ArrayList arrayList = null;
        while (true) {
            int next = xmlPullParser.next();
            int i8 = 3;
            int i9 = 0;
            if (next == 3 && xmlPullParser.getDepth() <= depth) {
                break;
            }
            int i10 = 1;
            if (next == 1) {
                break;
            }
            int i11 = 2;
            if (next == 2) {
                String name = xmlPullParser.getName();
                if (name.equals("objectAnimator")) {
                    valueAnimatorLoadAnimator = new ObjectAnimator();
                    loadAnimator(context, resources, theme, attributeSet, valueAnimatorLoadAnimator, f, xmlPullParser);
                } else {
                    if (name.equals("animator")) {
                        valueAnimatorLoadAnimator = loadAnimator(context, resources, theme, attributeSet, null, f, xmlPullParser);
                    } else {
                        Resources resources2 = resources;
                        Resources.Theme theme2 = theme;
                        XmlPullParser xmlPullParser2 = xmlPullParser;
                        if (name.equals("set")) {
                            AnimatorSet animatorSet2 = new AnimatorSet();
                            TypedArray typedArrayE = e72.e(resources2, theme2, attributeSet, s6.STYLEABLE_ANIMATOR_SET);
                            a(context, resources2, theme2, xmlPullParser2, attributeSet, animatorSet2, xmlPullParser2.getAttributeValue("http://schemas.android.com/apk/res/android", "ordering") != null ? typedArrayE.getInt(0, 0) : 0, f);
                            animator = animatorSet2;
                            typedArrayE.recycle();
                            i2 = depth;
                        } else {
                            String str2 = "propertyValuesHolder";
                            if (!name.equals("propertyValuesHolder")) {
                                my1.o(xmlPullParser.getName(), "Unknown animator name: ");
                                return null;
                            }
                            AttributeSet attributeSetAsAttributeSet = Xml.asAttributeSet(xmlPullParser2);
                            ArrayList arrayList2 = null;
                            while (true) {
                                int eventType = xmlPullParser2.getEventType();
                                if (eventType == i8 || eventType == i10) {
                                    break;
                                }
                                if (eventType != i11) {
                                    xmlPullParser2.next();
                                } else {
                                    if (xmlPullParser2.getName().equals(str2)) {
                                        TypedArray typedArrayE2 = e72.e(resources2, theme2, attributeSetAsAttributeSet, s6.STYLEABLE_PROPERTY_VALUES_HOLDER);
                                        String strC = e72.c(typedArrayE2, xmlPullParser2, "propertyName", i8);
                                        int i12 = xmlPullParser2.getAttributeValue("http://schemas.android.com/apk/res/android", "valueType") != null ? typedArrayE2.getInt(i11, 4) : 4;
                                        int i13 = i12;
                                        ArrayList arrayList3 = null;
                                        while (true) {
                                            int next2 = xmlPullParser2.next();
                                            i4 = depth;
                                            if (next2 == 3 || next2 == 1) {
                                                break;
                                            }
                                            if (xmlPullParser2.getName().equals("keyframe")) {
                                                if (i13 == 4) {
                                                    TypedArray typedArrayE3 = e72.e(resources2, theme2, Xml.asAttributeSet(xmlPullParser2), s6.STYLEABLE_KEYFRAME);
                                                    TypedValue typedValuePeekValue = !e72.d(xmlPullParser2, AppMeasurementSdk.ConditionalUserProperty.VALUE) ? null : typedArrayE3.peekValue(0);
                                                    int i14 = (typedValuePeekValue == null || !c(typedValuePeekValue.type)) ? 0 : 3;
                                                    typedArrayE3.recycle();
                                                    i13 = i14;
                                                }
                                                TypedArray typedArrayE4 = e72.e(resources2, theme2, Xml.asAttributeSet(xmlPullParser2), s6.STYLEABLE_KEYFRAME);
                                                float f2 = e72.d(xmlPullParser2, "fraction") ? typedArrayE4.getFloat(3, -1.0f) : -1.0f;
                                                TypedValue typedValuePeekValue2 = !e72.d(xmlPullParser2, AppMeasurementSdk.ConditionalUserProperty.VALUE) ? null : typedArrayE4.peekValue(0);
                                                boolean z = typedValuePeekValue2 != null;
                                                int i15 = i13 == 4 ? (z && c(typedValuePeekValue2.type)) ? 3 : 0 : i13;
                                                if (!z) {
                                                    keyframeOfFloat = i15 == 0 ? Keyframe.ofFloat(f2) : Keyframe.ofInt(f2);
                                                } else if (i15 == 0) {
                                                    keyframeOfFloat = Keyframe.ofFloat(f2, xmlPullParser2.getAttributeValue("http://schemas.android.com/apk/res/android", AppMeasurementSdk.ConditionalUserProperty.VALUE) != null ? typedArrayE4.getFloat(0, qf.HUE_RED) : qf.HUE_RED);
                                                } else if (i15 == 1 || i15 == 3) {
                                                    keyframeOfFloat = Keyframe.ofInt(f2, xmlPullParser2.getAttributeValue("http://schemas.android.com/apk/res/android", AppMeasurementSdk.ConditionalUserProperty.VALUE) != null ? typedArrayE4.getInt(0, 0) : 0);
                                                } else {
                                                    keyframeOfFloat = null;
                                                }
                                                int resourceId = xmlPullParser2.getAttributeValue("http://schemas.android.com/apk/res/android", "interpolator") != null ? typedArrayE4.getResourceId(1, 0) : 0;
                                                if (resourceId > 0) {
                                                    keyframeOfFloat.setInterpolator(AnimationUtilsCompat.loadInterpolator(context, resourceId));
                                                }
                                                typedArrayE4.recycle();
                                                if (keyframeOfFloat != null) {
                                                    if (arrayList3 == null) {
                                                        arrayList3 = new ArrayList();
                                                    }
                                                    arrayList3.add(keyframeOfFloat);
                                                }
                                                xmlPullParser2.next();
                                            }
                                            resources2 = resources;
                                            theme2 = theme;
                                            depth = i4;
                                            str2 = str2;
                                        }
                                        str = str2;
                                        if (arrayList3 == null || (size = arrayList3.size()) <= 0) {
                                            i5 = 3;
                                            propertyValuesHolderB = null;
                                        } else {
                                            Keyframe keyframe = (Keyframe) arrayList3.get(0);
                                            Keyframe keyframe2 = (Keyframe) arrayList3.get(size - 1);
                                            float fraction = keyframe2.getFraction();
                                            int i16 = size;
                                            Class cls = Integer.TYPE;
                                            Class cls2 = Float.TYPE;
                                            if (fraction < 1.0f) {
                                                if (fraction < qf.HUE_RED) {
                                                    keyframe2.setFraction(1.0f);
                                                } else {
                                                    arrayList3.add(arrayList3.size(), keyframe2.getType() == cls2 ? Keyframe.ofFloat(1.0f) : keyframe2.getType() == cls ? Keyframe.ofInt(1.0f) : Keyframe.ofObject(1.0f));
                                                    i16++;
                                                }
                                            }
                                            float fraction2 = keyframe.getFraction();
                                            if (fraction2 != qf.HUE_RED) {
                                                if (fraction2 < qf.HUE_RED) {
                                                    keyframe.setFraction(qf.HUE_RED);
                                                } else {
                                                    arrayList3.add(0, keyframe.getType() == cls2 ? Keyframe.ofFloat(qf.HUE_RED) : keyframe.getType() == cls ? Keyframe.ofInt(qf.HUE_RED) : Keyframe.ofObject(qf.HUE_RED));
                                                    i16++;
                                                }
                                            }
                                            int i17 = i16;
                                            Keyframe[] keyframeArr = new Keyframe[i17];
                                            arrayList3.toArray(keyframeArr);
                                            int i18 = 0;
                                            while (i18 < i17) {
                                                Keyframe keyframe3 = keyframeArr[i18];
                                                if (keyframe3.getFraction() >= qf.HUE_RED) {
                                                    i7 = i17;
                                                } else if (i18 == 0) {
                                                    keyframe3.setFraction(qf.HUE_RED);
                                                    i7 = i17;
                                                } else {
                                                    int i19 = i17 - 1;
                                                    if (i18 == i19) {
                                                        keyframe3.setFraction(1.0f);
                                                        i7 = i17;
                                                    } else {
                                                        int i20 = i18;
                                                        for (int i21 = i18 + 1; i21 < i19 && keyframeArr[i21].getFraction() < qf.HUE_RED; i21++) {
                                                            i20 = i21;
                                                        }
                                                        float fraction3 = (keyframeArr[i20 + 1].getFraction() - keyframeArr[i18 - 1].getFraction()) / ((i20 - i18) + 2);
                                                        int i22 = i18;
                                                        while (i22 <= i20) {
                                                            keyframeArr[i22].setFraction(keyframeArr[i22 - 1].getFraction() + fraction3);
                                                            i22++;
                                                            i17 = i17;
                                                        }
                                                        i7 = i17;
                                                    }
                                                }
                                                i18++;
                                                i17 = i7;
                                            }
                                            propertyValuesHolderB = PropertyValuesHolder.ofKeyframe(strC, keyframeArr);
                                            i5 = 3;
                                            if (i13 == 3) {
                                                propertyValuesHolderB.setEvaluator(ArgbEvaluator.getInstance());
                                            }
                                        }
                                        i3 = 1;
                                        i6 = 0;
                                        if (propertyValuesHolderB == null) {
                                            propertyValuesHolderB = b(typedArrayE2, i12, 0, 1, strC);
                                        }
                                        if (propertyValuesHolderB != null) {
                                            if (arrayList2 == null) {
                                                arrayList2 = new ArrayList();
                                            }
                                            arrayList2.add(propertyValuesHolderB);
                                        }
                                        typedArrayE2.recycle();
                                    } else {
                                        i3 = i10;
                                        i4 = depth;
                                        str = str2;
                                        i5 = i8;
                                        i6 = i9;
                                    }
                                    xmlPullParser.next();
                                    resources2 = resources;
                                    xmlPullParser2 = xmlPullParser;
                                    i10 = i3;
                                    i8 = i5;
                                    i9 = i6;
                                    i11 = i11;
                                    attributeSetAsAttributeSet = attributeSetAsAttributeSet;
                                    depth = i4;
                                    str2 = str;
                                    theme2 = theme;
                                }
                            }
                            int i23 = i10;
                            i2 = depth;
                            int i24 = i9;
                            if (arrayList2 != null) {
                                int size2 = arrayList2.size();
                                propertyValuesHolderArr = new PropertyValuesHolder[size2];
                                for (int i25 = i24; i25 < size2; i25++) {
                                    propertyValuesHolderArr[i25] = (PropertyValuesHolder) arrayList2.get(i25);
                                }
                            } else {
                                propertyValuesHolderArr = null;
                            }
                            if (propertyValuesHolderArr != null && (animator instanceof ValueAnimator)) {
                                ((ValueAnimator) animator).setValues(propertyValuesHolderArr);
                            }
                            i9 = i23;
                        }
                    }
                    if (animatorSet != null && i9 == 0) {
                        if (arrayList == null) {
                            arrayList = new ArrayList();
                        }
                        arrayList.add(animator);
                    }
                    depth = i2;
                }
                animator = valueAnimatorLoadAnimator;
                i2 = depth;
                if (animatorSet != null) {
                    if (arrayList == null) {
                        arrayList = new ArrayList();
                    }
                    arrayList.add(animator);
                }
                depth = i2;
            }
        }
        int i26 = 0;
        if (animatorSet != null && arrayList != null) {
            Animator[] animatorArr = new Animator[arrayList.size()];
            int size3 = arrayList.size();
            int i27 = 0;
            while (i26 < size3) {
                Object obj = arrayList.get(i26);
                i26++;
                animatorArr[i27] = (Animator) obj;
                i27++;
            }
            if (i == 0) {
                animatorSet.playTogether(animatorArr);
                return animator;
            }
            animatorSet.playSequentially(animatorArr);
        }
        return animator;
    }

    public static PropertyValuesHolder b(TypedArray typedArray, int i, int i2, int i3, String str) {
        int color;
        int color2;
        int color3;
        PropertyValuesHolder propertyValuesHolderOfFloat;
        TypedValue typedValuePeekValue = typedArray.peekValue(i2);
        byte b = 0;
        boolean z = typedValuePeekValue != null;
        int i4 = z ? typedValuePeekValue.type : 0;
        TypedValue typedValuePeekValue2 = typedArray.peekValue(i3);
        boolean z2 = typedValuePeekValue2 != null;
        int i5 = z2 ? typedValuePeekValue2.type : 0;
        if (i == 4) {
            i = ((z && c(i4)) || (z2 && c(i5))) ? 3 : 0;
        }
        boolean z3 = i == 0;
        PropertyValuesHolder propertyValuesHolderOfInt = null;
        if (i == 2) {
            String string = typedArray.getString(i2);
            String string2 = typedArray.getString(i3);
            ra1[] ra1VarArrC = sa1.c(string);
            ra1[] ra1VarArrC2 = sa1.c(string2);
            if (ra1VarArrC != null || ra1VarArrC2 != null) {
                if (ra1VarArrC != null) {
                    l7 l7Var = new l7(b);
                    if (ra1VarArrC2 == null) {
                        return PropertyValuesHolder.ofObject(str, l7Var, ra1VarArrC);
                    }
                    if (sa1.a(ra1VarArrC, ra1VarArrC2)) {
                        return PropertyValuesHolder.ofObject(str, l7Var, ra1VarArrC, ra1VarArrC2);
                    }
                    throw new InflateException(" Can't morph from " + string + " to " + string2);
                }
                if (ra1VarArrC2 != null) {
                    return PropertyValuesHolder.ofObject(str, new l7(b), ra1VarArrC2);
                }
            }
            return null;
        }
        ArgbEvaluator argbEvaluator = i == 3 ? ArgbEvaluator.getInstance() : null;
        if (z3) {
            if (z) {
                float dimension = i4 == 5 ? typedArray.getDimension(i2, qf.HUE_RED) : typedArray.getFloat(i2, qf.HUE_RED);
                if (z2) {
                    propertyValuesHolderOfFloat = PropertyValuesHolder.ofFloat(str, dimension, i5 == 5 ? typedArray.getDimension(i3, qf.HUE_RED) : typedArray.getFloat(i3, qf.HUE_RED));
                } else {
                    propertyValuesHolderOfFloat = PropertyValuesHolder.ofFloat(str, dimension);
                }
            } else {
                propertyValuesHolderOfFloat = PropertyValuesHolder.ofFloat(str, i5 == 5 ? typedArray.getDimension(i3, qf.HUE_RED) : typedArray.getFloat(i3, qf.HUE_RED));
            }
            propertyValuesHolderOfInt = propertyValuesHolderOfFloat;
        } else if (z) {
            if (i4 == 5) {
                color2 = (int) typedArray.getDimension(i2, qf.HUE_RED);
            } else {
                color2 = c(i4) ? typedArray.getColor(i2, 0) : typedArray.getInt(i2, 0);
            }
            if (z2) {
                if (i5 == 5) {
                    color3 = (int) typedArray.getDimension(i3, qf.HUE_RED);
                } else {
                    color3 = c(i5) ? typedArray.getColor(i3, 0) : typedArray.getInt(i3, 0);
                }
                propertyValuesHolderOfInt = PropertyValuesHolder.ofInt(str, color2, color3);
            } else {
                propertyValuesHolderOfInt = PropertyValuesHolder.ofInt(str, color2);
            }
        } else if (z2) {
            if (i5 == 5) {
                color = (int) typedArray.getDimension(i3, qf.HUE_RED);
            } else {
                color = c(i5) ? typedArray.getColor(i3, 0) : typedArray.getInt(i3, 0);
            }
            propertyValuesHolderOfInt = PropertyValuesHolder.ofInt(str, color);
        }
        if (propertyValuesHolderOfInt != null && argbEvaluator != null) {
            propertyValuesHolderOfInt.setEvaluator(argbEvaluator);
        }
        return propertyValuesHolderOfInt;
    }

    public static boolean c(int i) {
        return i >= 28 && i <= 31;
    }

    private static ValueAnimator loadAnimator(Context context, Resources resources, Resources.Theme theme, AttributeSet attributeSet, ValueAnimator valueAnimator, float f, XmlPullParser xmlPullParser) {
        int i;
        TypedArray typedArrayE = e72.e(resources, theme, attributeSet, s6.STYLEABLE_ANIMATOR);
        TypedArray typedArrayE2 = e72.e(resources, theme, attributeSet, s6.STYLEABLE_PROPERTY_ANIMATOR);
        ValueAnimator valueAnimator2 = valueAnimator == null ? new ValueAnimator() : valueAnimator;
        long jB = e72.b(typedArrayE, xmlPullParser, TypedValues.TransitionType.S_DURATION, 1, dx0.DEFAULT_FADE_ANIM_DURATION);
        long j = !e72.d(xmlPullParser, "startOffset") ? 0 : typedArrayE.getInt(2, 0);
        int i2 = !e72.d(xmlPullParser, "valueType") ? 4 : typedArrayE.getInt(7, 4);
        if (xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "valueFrom") != null && xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "valueTo") != null) {
            if (i2 == 4) {
                TypedValue typedValuePeekValue = typedArrayE.peekValue(5);
                boolean z = typedValuePeekValue != null;
                int i3 = z ? typedValuePeekValue.type : 0;
                TypedValue typedValuePeekValue2 = typedArrayE.peekValue(6);
                boolean z2 = typedValuePeekValue2 != null;
                i2 = ((z && c(i3)) || (z2 && c(z2 ? typedValuePeekValue2.type : 0))) ? 3 : 0;
            }
            PropertyValuesHolder propertyValuesHolderB = b(typedArrayE, i2, 5, 6, "");
            if (propertyValuesHolderB != null) {
                valueAnimator2.setValues(propertyValuesHolderB);
            }
        }
        valueAnimator2.setDuration(jB);
        valueAnimator2.setStartDelay(j);
        valueAnimator2.setRepeatCount(!e72.d(xmlPullParser, "repeatCount") ? 0 : typedArrayE.getInt(3, 0));
        valueAnimator2.setRepeatMode(!e72.d(xmlPullParser, "repeatMode") ? 1 : typedArrayE.getInt(4, 1));
        if (typedArrayE2 != null) {
            ObjectAnimator objectAnimator = (ObjectAnimator) valueAnimator2;
            String strC = e72.c(typedArrayE2, xmlPullParser, "pathData", 1);
            if (strC != null) {
                String strC2 = e72.c(typedArrayE2, xmlPullParser, "propertyXName", 2);
                String strC3 = e72.c(typedArrayE2, xmlPullParser, "propertyYName", 3);
                if (strC2 == null && strC3 == null) {
                    throw new InflateException(typedArrayE2.getPositionDescription() + " propertyXName or propertyYName is needed for PathData");
                }
                Path pathD = sa1.d(strC);
                float f2 = 0.5f * f;
                PathMeasure pathMeasure = new PathMeasure(pathD, false);
                ArrayList arrayList = new ArrayList();
                arrayList.add(Float.valueOf(qf.HUE_RED));
                float length = 0.0f;
                do {
                    length += pathMeasure.getLength();
                    arrayList.add(Float.valueOf(length));
                } while (pathMeasure.nextContour());
                PathMeasure pathMeasure2 = new PathMeasure(pathD, false);
                int iMin = Math.min(100, ((int) (length / f2)) + 1);
                float[] fArr = new float[iMin];
                float[] fArr2 = new float[iMin];
                float[] fArr3 = new float[2];
                float f3 = length / (iMin - 1);
                int i4 = 0;
                float f4 = qf.HUE_RED;
                int i5 = 0;
                while (true) {
                    if (i5 >= iMin) {
                        break;
                    }
                    int i6 = iMin;
                    pathMeasure2.getPosTan(f4 - ((Float) arrayList.get(i4)).floatValue(), fArr3, null);
                    fArr[i5] = fArr3[0];
                    fArr2[i5] = fArr3[1];
                    float f5 = f4 + f3;
                    int i7 = i4 + 1;
                    f4 = f5;
                    if (i7 < arrayList.size() && f4 > ((Float) arrayList.get(i7)).floatValue()) {
                        pathMeasure2.nextContour();
                        i4 = i7;
                    }
                    i5++;
                    iMin = i6;
                }
                PropertyValuesHolder propertyValuesHolderOfFloat = strC2 != null ? PropertyValuesHolder.ofFloat(strC2, fArr) : null;
                PropertyValuesHolder propertyValuesHolderOfFloat2 = strC3 != null ? PropertyValuesHolder.ofFloat(strC3, fArr2) : null;
                if (propertyValuesHolderOfFloat == null) {
                    objectAnimator.setValues(propertyValuesHolderOfFloat2);
                } else if (propertyValuesHolderOfFloat2 == null) {
                    objectAnimator.setValues(propertyValuesHolderOfFloat);
                } else {
                    objectAnimator.setValues(propertyValuesHolderOfFloat, propertyValuesHolderOfFloat2);
                }
                i = 0;
            } else {
                i = 0;
                objectAnimator.setPropertyName(e72.c(typedArrayE2, xmlPullParser, "propertyName", 0));
            }
        } else {
            i = 0;
        }
        int resourceId = !e72.d(xmlPullParser, "interpolator") ? i : typedArrayE.getResourceId(i, i);
        if (resourceId > 0) {
            valueAnimator2.setInterpolator(AnimationUtilsCompat.loadInterpolator(context, resourceId));
        }
        typedArrayE.recycle();
        if (typedArrayE2 != null) {
            typedArrayE2.recycle();
        }
        return valueAnimator2;
    }

    public static Animator loadAnimator(Context context, Resources resources, Resources.Theme theme, int i) {
        return loadAnimator(context, resources, theme, i, 1.0f);
    }

    public static Animator loadAnimator(Context context, Resources resources, Resources.Theme theme, int i, float f) throws Throwable {
        XmlPullParserException xmlPullParserException;
        IOException iOException;
        Throwable th;
        XmlResourceParser xmlResourceParser = null;
        try {
            try {
                XmlResourceParser animation = resources.getAnimation(i);
                try {
                    Animator animatorA = a(context, resources, theme, animation, Xml.asAttributeSet(animation), null, 0, f);
                    animation.close();
                    return animatorA;
                } catch (IOException e) {
                    iOException = e;
                    Resources.NotFoundException notFoundException = new Resources.NotFoundException("Can't load animation resource ID #0x" + Integer.toHexString(i));
                    notFoundException.initCause(iOException);
                    throw notFoundException;
                } catch (XmlPullParserException e2) {
                    xmlPullParserException = e2;
                    Resources.NotFoundException notFoundException2 = new Resources.NotFoundException("Can't load animation resource ID #0x" + Integer.toHexString(i));
                    notFoundException2.initCause(xmlPullParserException);
                    throw notFoundException2;
                } catch (Throwable th2) {
                    th = th2;
                    xmlResourceParser = animation;
                    if (xmlResourceParser != null) {
                        xmlResourceParser.close();
                        throw th;
                    }
                    throw th;
                }
            } catch (IOException e3) {
                iOException = e3;
            } catch (XmlPullParserException e4) {
                xmlPullParserException = e4;
            }
        } catch (Throwable th3) {
            th = th3;
        }
    }

    public static Animator loadAnimator(Context context, int i) {
        if (Build.VERSION.SDK_INT >= 24) {
            return AnimatorInflater.loadAnimator(context, i);
        }
        return loadAnimator(context, context.getResources(), context.getTheme(), i);
    }
}
