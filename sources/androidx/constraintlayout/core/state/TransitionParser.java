package androidx.constraintlayout.core.state;

import androidx.constraintlayout.core.motion.CustomVariable;
import androidx.constraintlayout.core.motion.utils.TypedBundle;
import androidx.constraintlayout.core.motion.utils.TypedValues;
import androidx.constraintlayout.core.parser.CLArray;
import androidx.constraintlayout.core.parser.CLElement;
import androidx.constraintlayout.core.parser.CLKey;
import androidx.constraintlayout.core.parser.CLNumber;
import androidx.constraintlayout.core.parser.CLObject;
import androidx.constraintlayout.core.parser.CLParsingException;
import androidx.core.view.accessibility.d;
import defpackage.b2;
import defpackage.qf;
import defpackage.v42;
import java.lang.reflect.Array;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class TransitionParser {
    public static int a(String str, String... strArr) {
        for (int i = 0; i < strArr.length; i++) {
            if (strArr[i].equals(str)) {
                return i;
            }
        }
        return 0;
    }

    public static void parse(CLObject cLObject, Transition transition) throws CLParsingException {
        boolean z;
        transition.h = null;
        transition.c.clear();
        String stringOrNull = cLObject.getStringOrNull(TypedValues.TransitionType.S_PATH_MOTION_ARC);
        TypedBundle typedBundle = new TypedBundle();
        boolean z2 = true;
        if (stringOrNull != null) {
            switch (stringOrNull) {
                case "startVertical":
                    typedBundle.add(509, 1);
                    break;
                case "startHorizontal":
                    typedBundle.add(509, 2);
                    break;
                case "flip":
                    typedBundle.add(509, 3);
                    break;
                case "none":
                    typedBundle.add(509, 0);
                    break;
                case "above":
                    typedBundle.add(509, 5);
                    break;
                case "below":
                    typedBundle.add(509, 4);
                    break;
            }
            z = true;
        } else {
            z = false;
        }
        String stringOrNull2 = cLObject.getStringOrNull("interpolator");
        if (stringOrNull2 != null) {
            typedBundle.add(TypedValues.TransitionType.TYPE_INTERPOLATOR, stringOrNull2);
            z = true;
        }
        float floatOrNaN = cLObject.getFloatOrNaN(TypedValues.TransitionType.S_STAGGERED);
        if (Float.isNaN(floatOrNaN)) {
            z2 = z;
        } else {
            typedBundle.add(TypedValues.TransitionType.TYPE_STAGGERED, floatOrNaN);
        }
        if (z2) {
            transition.setTransitionProperties(typedBundle);
        }
        CLObject objectOrNull = cLObject.getObjectOrNull("onSwipe");
        if (objectOrNull != null) {
            String stringOrNull3 = objectOrNull.getStringOrNull("anchor");
            int iA = a(objectOrNull.getStringOrNull("side"), v42.SIDES);
            int iA2 = a(objectOrNull.getStringOrNull("direction"), v42.DIRECTIONS);
            float floatOrNaN2 = objectOrNull.getFloatOrNaN("scale");
            float floatOrNaN3 = objectOrNull.getFloatOrNaN("threshold");
            float floatOrNaN4 = objectOrNull.getFloatOrNaN("maxVelocity");
            float floatOrNaN5 = objectOrNull.getFloatOrNaN("maxAccel");
            String stringOrNull4 = objectOrNull.getStringOrNull("limitBounds");
            int iA3 = a(objectOrNull.getStringOrNull("mode"), v42.MODE);
            int iA4 = a(objectOrNull.getStringOrNull("touchUp"), v42.TOUCH_UP);
            float floatOrNaN6 = objectOrNull.getFloatOrNaN("springMass");
            float floatOrNaN7 = objectOrNull.getFloatOrNaN("springStiffness");
            float floatOrNaN8 = objectOrNull.getFloatOrNaN("springDamping");
            float floatOrNaN9 = objectOrNull.getFloatOrNaN("stopThreshold");
            int iA5 = a(objectOrNull.getStringOrNull("springBoundary"), v42.BOUNDARY);
            objectOrNull.getStringOrNull("around");
            v42 v42Var = new v42();
            v42Var.f = 1.0f;
            v42Var.g = 0;
            v42Var.h = 4.0f;
            v42Var.i = 1.2f;
            v42Var.j = 0;
            v42Var.k = 1.0f;
            v42Var.l = 400.0f;
            v42Var.m = 10.0f;
            v42Var.n = 0.01f;
            v42Var.o = qf.HUE_RED;
            v42Var.p = 0;
            transition.h = v42Var;
            v42Var.a = stringOrNull3;
            v42Var.b = iA;
            v42Var.e = iA2;
            if (!Float.isNaN(floatOrNaN2)) {
                v42Var.f = floatOrNaN2;
            }
            Float.isNaN(floatOrNaN3);
            if (!Float.isNaN(floatOrNaN4)) {
                v42Var.h = floatOrNaN4;
            }
            if (!Float.isNaN(floatOrNaN5)) {
                v42Var.i = floatOrNaN5;
            }
            v42Var.d = stringOrNull4;
            v42Var.g = iA3;
            v42Var.j = iA4;
            if (!Float.isNaN(floatOrNaN6)) {
                v42Var.k = floatOrNaN6;
            }
            if (!Float.isNaN(floatOrNaN7)) {
                v42Var.l = floatOrNaN7;
            }
            if (!Float.isNaN(floatOrNaN8)) {
                v42Var.m = floatOrNaN8;
            }
            if (!Float.isNaN(floatOrNaN9)) {
                v42Var.n = floatOrNaN9;
            }
            v42Var.p = iA5;
        }
        parseKeyFrames(cLObject, transition);
    }

    /* JADX WARN: Code duplicated, block: B:233:0x0591  */
    /* JADX WARN: Code duplicated, block: B:235:0x0598  */
    /* JADX WARN: Code duplicated, block: B:237:0x059f  */
    /* JADX WARN: Code duplicated, block: B:299:0x05a4 A[SYNTHETIC] */
    public static void parseKeyFrames(CLObject cLObject, Transition transition) throws CLParsingException {
        String str;
        String str2;
        String str3;
        int i;
        int i2;
        String str4;
        String str5;
        String str6;
        String str7;
        CustomVariable[][] customVariableArr;
        int i3;
        String str8;
        int i4;
        CLObject objectOrNull = cLObject.getObjectOrNull("KeyFrames");
        if (objectOrNull == null) {
            return;
        }
        CLArray arrayOrNull = objectOrNull.getArrayOrNull("KeyPositions");
        String str9 = "curveFit";
        String str10 = "transitionEasing";
        String str11 = "frames";
        String str12 = TypedValues.AttributesType.S_TARGET;
        if (arrayOrNull != null) {
            int i5 = 0;
            while (i5 < arrayOrNull.size()) {
                CLElement cLElement = arrayOrNull.get(i5);
                if (cLElement instanceof CLObject) {
                    CLObject cLObject2 = (CLObject) cLElement;
                    TypedBundle typedBundle = new TypedBundle();
                    CLArray array = cLObject2.getArray(str12);
                    CLArray array2 = cLObject2.getArray(str11);
                    CLArray arrayOrNull2 = cLObject2.getArrayOrNull("percentX");
                    CLArray arrayOrNull3 = cLObject2.getArrayOrNull("percentY");
                    CLArray arrayOrNull4 = cLObject2.getArrayOrNull("percentWidth");
                    CLArray arrayOrNull5 = cLObject2.getArrayOrNull("percentHeight");
                    String stringOrNull = cLObject2.getStringOrNull(TypedValues.TransitionType.S_PATH_MOTION_ARC);
                    String stringOrNull2 = cLObject2.getStringOrNull(str10);
                    String stringOrNull3 = cLObject2.getStringOrNull(str9);
                    String stringOrNull4 = cLObject2.getStringOrNull("type");
                    if (stringOrNull4 == null) {
                        stringOrNull4 = "parentRelative";
                    }
                    if ((arrayOrNull2 == null || array2.size() == arrayOrNull2.size()) && (arrayOrNull3 == null || array2.size() == arrayOrNull3.size())) {
                        int i6 = 0;
                        while (i6 < array.size()) {
                            String string = array.getString(i6);
                            int i7 = i6;
                            CLArray cLArray = array;
                            int iA = a(stringOrNull4, "deltaRelative", "pathRelative", "parentRelative");
                            typedBundle.clear();
                            typedBundle.add(TypedValues.PositionType.TYPE_POSITION_TYPE, iA);
                            if (stringOrNull3 != null) {
                                String[] strArr = {"spline", "linear"};
                                for (int i8 = 0; i8 < 2; i8++) {
                                    if (strArr[i8].equals(stringOrNull3)) {
                                        typedBundle.add(TypedValues.PositionType.TYPE_CURVE_FIT, i8);
                                    }
                                }
                            }
                            typedBundle.addIfNotNull(TypedValues.PositionType.TYPE_TRANSITION_EASING, stringOrNull2);
                            if (stringOrNull != null) {
                                String[] strArr2 = {d.MATH_TAG_NONE_SCRIPT, "startVertical", "startHorizontal", "flip", "below", "above"};
                                for (int i9 = 0; i9 < 6; i9++) {
                                    if (strArr2[i9].equals(stringOrNull)) {
                                        typedBundle.add(509, i9);
                                    }
                                }
                            }
                            int i10 = 0;
                            while (i10 < array2.size()) {
                                CLArray cLArray2 = array2;
                                typedBundle.add(100, array2.getInt(i10));
                                if (arrayOrNull2 != null) {
                                    typedBundle.add(TypedValues.PositionType.TYPE_PERCENT_X, arrayOrNull2.getFloat(i10));
                                }
                                if (arrayOrNull3 != null) {
                                    typedBundle.add(TypedValues.PositionType.TYPE_PERCENT_Y, arrayOrNull3.getFloat(i10));
                                }
                                if (arrayOrNull4 != null) {
                                    typedBundle.add(TypedValues.PositionType.TYPE_PERCENT_WIDTH, arrayOrNull4.getFloat(i10));
                                }
                                if (arrayOrNull5 != null) {
                                    typedBundle.add(TypedValues.PositionType.TYPE_PERCENT_HEIGHT, arrayOrNull5.getFloat(i10));
                                }
                                transition.addKeyPosition(string, typedBundle);
                                i10++;
                                array2 = cLArray2;
                            }
                            i6 = i7 + 1;
                            array = cLArray;
                        }
                    }
                }
                i5++;
                arrayOrNull = arrayOrNull;
                str11 = str11;
                str12 = str12;
                str10 = str10;
                str9 = str9;
                objectOrNull = objectOrNull;
            }
        }
        CLObject cLObject3 = objectOrNull;
        String str13 = str9;
        String str14 = str10;
        String str15 = str11;
        String str16 = str12;
        int i11 = 0;
        CLArray arrayOrNull6 = cLObject3.getArrayOrNull(TypedValues.AttributesType.NAME);
        if (arrayOrNull6 != null) {
            int i12 = 0;
            while (i12 < arrayOrNull6.size()) {
                CLElement cLElement2 = arrayOrNull6.get(i12);
                if (cLElement2 instanceof CLObject) {
                    CLObject cLObject4 = (CLObject) cLElement2;
                    str5 = str16;
                    CLArray arrayOrNull7 = cLObject4.getArrayOrNull(str5);
                    if (arrayOrNull7 == null) {
                        str4 = str15;
                    } else {
                        str4 = str15;
                        CLArray arrayOrNull8 = cLObject4.getArrayOrNull(str4);
                        if (arrayOrNull8 != null) {
                            String str17 = str14;
                            String stringOrNull5 = cLObject4.getStringOrNull(str17);
                            String[] strArr3 = {"scaleX", "scaleY", "translationX", "translationY", "translationZ", "rotationX", "rotationY", "rotationZ", "alpha"};
                            int[] iArr = {311, 312, 304, 305, 306, 308, 309, 310, 303};
                            arrayOrNull6 = arrayOrNull6;
                            boolean[] zArr = {false, false, true, true, true, false, false, false, false};
                            int size = arrayOrNull8.size();
                            TypedBundle[] typedBundleArr = new TypedBundle[size];
                            for (int i13 = i11; i13 < arrayOrNull8.size(); i13++) {
                                typedBundleArr[i13] = new TypedBundle();
                            }
                            int i14 = i11;
                            while (i14 < 9) {
                                String str18 = strArr3[i14];
                                int i15 = i14;
                                int i16 = iArr[i15];
                                boolean z = zArr[i15];
                                int i17 = i12;
                                CLArray arrayOrNull9 = cLObject4.getArrayOrNull(str18);
                                String[] strArr4 = strArr3;
                                if (arrayOrNull9 != null && arrayOrNull9.size() != size) {
                                    throw new CLParsingException(b2.q("incorrect size for ", str18, " array, not matching targets array!"), cLObject4);
                                }
                                if (arrayOrNull9 != null) {
                                    int i18 = i11;
                                    while (i18 < size) {
                                        float fA = arrayOrNull9.getFloat(i18);
                                        if (z) {
                                            fA = transition.i.a();
                                        }
                                        int i19 = i18;
                                        typedBundleArr[i19].add(i16, fA);
                                        i18 = i19 + 1;
                                    }
                                } else {
                                    float floatOrNaN = cLObject4.getFloatOrNaN(str18);
                                    if (!Float.isNaN(floatOrNaN)) {
                                        if (z) {
                                            floatOrNaN = transition.i.a();
                                        }
                                        for (int i20 = i11; i20 < size; i20++) {
                                            typedBundleArr[i20].add(i16, floatOrNaN);
                                        }
                                    }
                                }
                                i14 = i15 + 1;
                                i12 = i17;
                                strArr3 = strArr4;
                            }
                            i12 = i12;
                            CLElement orNull = cLObject4.getOrNull("custom");
                            if (orNull == null || !(orNull instanceof CLObject)) {
                                str6 = str17;
                                customVariableArr = null;
                            } else {
                                CLObject cLObject5 = (CLObject) orNull;
                                int size2 = cLObject5.size();
                                int size3 = arrayOrNull8.size();
                                int[] iArr2 = new int[2];
                                iArr2[1] = size2;
                                iArr2[i11] = size3;
                                customVariableArr = (CustomVariable[][]) Array.newInstance((Class<?>) CustomVariable.class, iArr2);
                                int i21 = i11;
                                while (i21 < size2) {
                                    CLKey cLKey = (CLKey) cLObject5.get(i21);
                                    CLObject cLObject6 = cLObject5;
                                    String strContent = cLKey.content();
                                    CustomVariable[][] customVariableArr2 = customVariableArr;
                                    if (cLKey.getValue() instanceof CLArray) {
                                        CLArray cLArray3 = (CLArray) cLKey.getValue();
                                        i3 = size2;
                                        int size4 = cLArray3.size();
                                        if (size4 != size || size4 <= 0) {
                                            str8 = str17;
                                            i4 = i21;
                                        } else {
                                            i4 = i21;
                                            if (cLArray3.get(i11) instanceof CLNumber) {
                                                int i22 = 0;
                                                while (i22 < size) {
                                                    customVariableArr2[i22][i4] = new CustomVariable(strContent, TypedValues.Custom.TYPE_FLOAT, cLArray3.get(i22).getFloat());
                                                    i22++;
                                                    str17 = str17;
                                                }
                                                str8 = str17;
                                            } else {
                                                str8 = str17;
                                                int i23 = 0;
                                                while (i23 < size) {
                                                    CLArray cLArray4 = cLArray3;
                                                    int i24 = i23;
                                                    long jC = ConstraintSetParser.c(cLArray3.get(i23).content());
                                                    if (jC != -1) {
                                                        customVariableArr2[i24][i4] = new CustomVariable(strContent, TypedValues.Custom.TYPE_COLOR, (int) jC);
                                                    }
                                                    i23 = i24 + 1;
                                                    cLArray3 = cLArray4;
                                                }
                                            }
                                        }
                                    } else {
                                        i3 = size2;
                                        str8 = str17;
                                        i4 = i21;
                                        CLElement value = cLKey.getValue();
                                        if (value instanceof CLNumber) {
                                            float f = value.getFloat();
                                            for (int i25 = 0; i25 < size; i25++) {
                                                customVariableArr2[i25][i4] = new CustomVariable(strContent, TypedValues.Custom.TYPE_FLOAT, f);
                                            }
                                        } else {
                                            long jC2 = ConstraintSetParser.c(value.content());
                                            if (jC2 != -1) {
                                                int i26 = 0;
                                                while (i26 < size) {
                                                    customVariableArr2[i26][i4] = new CustomVariable(strContent, TypedValues.Custom.TYPE_COLOR, (int) jC2);
                                                    i26++;
                                                    jC2 = jC2;
                                                }
                                            }
                                        }
                                    }
                                    i21 = i4 + 1;
                                    cLObject5 = cLObject6;
                                    customVariableArr = customVariableArr2;
                                    size2 = i3;
                                    str17 = str8;
                                    i11 = 0;
                                }
                                str6 = str17;
                            }
                            str7 = str13;
                            String stringOrNull6 = cLObject4.getStringOrNull(str7);
                            int i27 = 0;
                            while (i27 < arrayOrNull7.size()) {
                                int i28 = 0;
                                while (i28 < size) {
                                    String string2 = arrayOrNull7.getString(i27);
                                    CustomVariable[][] customVariableArr3 = customVariableArr;
                                    TypedBundle typedBundle2 = typedBundleArr[i28];
                                    if (stringOrNull6 != null) {
                                        typedBundle2.add(TypedValues.PositionType.TYPE_CURVE_FIT, a(stringOrNull6, "spline", "linear"));
                                    }
                                    typedBundle2.addIfNotNull(TypedValues.PositionType.TYPE_TRANSITION_EASING, stringOrNull5);
                                    typedBundle2.add(100, arrayOrNull8.getInt(i28));
                                    transition.addKeyAttribute(string2, typedBundle2, customVariableArr3 != null ? customVariableArr3[i28] : null);
                                    i28++;
                                    customVariableArr = customVariableArr3;
                                    i27 = i27;
                                    stringOrNull6 = stringOrNull6;
                                }
                                i27++;
                            }
                        }
                        i12++;
                        str13 = str7;
                        str16 = str5;
                        str15 = str4;
                        arrayOrNull6 = arrayOrNull6;
                        str14 = str6;
                        i11 = 0;
                    }
                } else {
                    str4 = str15;
                    str5 = str16;
                }
                str6 = str14;
                str7 = str13;
                i12++;
                str13 = str7;
                str16 = str5;
                str15 = str4;
                arrayOrNull6 = arrayOrNull6;
                str14 = str6;
                i11 = 0;
            }
        }
        String str19 = str15;
        String str20 = str16;
        String str21 = str14;
        String str22 = str13;
        int i29 = 1;
        CLArray arrayOrNull10 = cLObject3.getArrayOrNull("KeyCycles");
        if (arrayOrNull10 != null) {
            int i30 = 0;
            while (i30 < arrayOrNull10.size()) {
                CLElement cLElement3 = arrayOrNull10.get(i30);
                if (cLElement3 instanceof CLObject) {
                    CLObject cLObject7 = (CLObject) cLElement3;
                    CLArray array3 = cLObject7.getArray(str20);
                    CLArray array4 = cLObject7.getArray(str19);
                    String str23 = str21;
                    String stringOrNull7 = cLObject7.getStringOrNull(str23);
                    String[] strArr5 = {"scaleX", "scaleY", "translationX", "translationY", "translationZ", "rotationX", "rotationY", "rotationZ", "alpha", TypedValues.CycleType.S_WAVE_PERIOD, TypedValues.CycleType.S_WAVE_OFFSET, TypedValues.CycleType.S_WAVE_PHASE};
                    int[] iArr3 = {311, 312, 304, 305, 306, 308, 309, 310, TypedValues.CycleType.TYPE_ALPHA, TypedValues.CycleType.TYPE_WAVE_PERIOD, TypedValues.CycleType.TYPE_WAVE_OFFSET, TypedValues.CycleType.TYPE_WAVE_PHASE};
                    int[] iArr4 = {0, 0, 1, 1, 1, 0, 0, 0, 0, 0, 2, 0};
                    int size5 = array4.size();
                    TypedBundle[] typedBundleArr2 = new TypedBundle[size5];
                    for (int i31 = 0; i31 < size5; i31++) {
                        typedBundleArr2[i31] = new TypedBundle();
                    }
                    int i32 = 0;
                    boolean z2 = false;
                    while (i32 < 12) {
                        if (cLObject7.has(strArr5[i32])) {
                            i2 = i32;
                            if (iArr4[i32] == i29) {
                                z2 = true;
                            }
                        } else {
                            i2 = i32;
                        }
                        i32 = i2 + 1;
                        i29 = 1;
                    }
                    int i33 = 0;
                    for (int i34 = 12; i33 < i34; i34 = 12) {
                        String str24 = strArr5[i33];
                        int i35 = i33;
                        int i36 = iArr3[i35];
                        String str25 = str20;
                        int i37 = iArr4[i35];
                        String str26 = str19;
                        CLArray arrayOrNull11 = cLObject7.getArrayOrNull(str24);
                        String str27 = str23;
                        if (arrayOrNull11 != null && arrayOrNull11.size() != size5) {
                            throw new CLParsingException("incorrect size for $attrName array, not matching targets array!", cLObject7);
                        }
                        if (arrayOrNull11 != null) {
                            int i38 = 0;
                            while (i38 < size5) {
                                float fA2 = arrayOrNull11.getFloat(i38);
                                int i39 = i38;
                                if (i37 == 1) {
                                    fA2 = transition.i.a();
                                } else if (i37 == 2 && z2) {
                                    fA2 = transition.i.a();
                                }
                                typedBundleArr2[i39].add(i36, fA2);
                                i38 = i39 + 1;
                            }
                        } else {
                            float floatOrNaN2 = cLObject7.getFloatOrNaN(str24);
                            if (!Float.isNaN(floatOrNaN2)) {
                                if (i37 == 1) {
                                    floatOrNaN2 = transition.i.a();
                                } else if (i37 == 2 && z2) {
                                    floatOrNaN2 = transition.i.a();
                                }
                                for (int i40 = 0; i40 < size5; i40++) {
                                    typedBundleArr2[i40].add(i36, floatOrNaN2);
                                }
                            }
                            i33 = i35 + 1;
                            str20 = str25;
                            str19 = str26;
                            str23 = str27;
                        }
                        i33 = i35 + 1;
                        str20 = str25;
                        str19 = str26;
                        str23 = str27;
                    }
                    str = str20;
                    str2 = str19;
                    str21 = str23;
                    String stringOrNull8 = cLObject7.getStringOrNull(str22);
                    String stringOrNull9 = cLObject7.getStringOrNull("easing");
                    String stringOrNull10 = cLObject7.getStringOrNull("waveShape");
                    String stringOrNull11 = cLObject7.getStringOrNull(TypedValues.CycleType.S_CUSTOM_WAVE_SHAPE);
                    int i41 = 0;
                    while (i41 < array3.size()) {
                        int i42 = 0;
                        while (i42 < size5) {
                            String string3 = array3.getString(i41);
                            TypedBundle typedBundle3 = typedBundleArr2[i42];
                            if (stringOrNull8 != null) {
                                str3 = str22;
                                if (stringOrNull8.equals("linear")) {
                                    typedBundle3.add(TypedValues.CycleType.TYPE_CURVE_FIT, 1);
                                } else {
                                    if (stringOrNull8.equals("spline")) {
                                        typedBundle3.add(TypedValues.CycleType.TYPE_CURVE_FIT, 0);
                                    }
                                    i = TypedValues.PositionType.TYPE_TRANSITION_EASING;
                                }
                                typedBundle3.addIfNotNull(i, stringOrNull7);
                                if (stringOrNull9 != null) {
                                    typedBundle3.add(TypedValues.CycleType.TYPE_EASING, stringOrNull9);
                                }
                                if (stringOrNull10 != null) {
                                    typedBundle3.add(TypedValues.CycleType.TYPE_WAVE_SHAPE, stringOrNull10);
                                }
                                if (stringOrNull11 != null) {
                                    typedBundle3.add(TypedValues.CycleType.TYPE_CUSTOM_WAVE_SHAPE, stringOrNull11);
                                }
                                typedBundle3.add(100, array4.getInt(i42));
                                transition.addKeyCycle(string3, typedBundle3);
                                i42++;
                                stringOrNull8 = stringOrNull8;
                                str22 = str3;
                            } else {
                                str3 = str22;
                            }
                            i = TypedValues.PositionType.TYPE_TRANSITION_EASING;
                            typedBundle3.addIfNotNull(i, stringOrNull7);
                            if (stringOrNull9 != null) {
                                typedBundle3.add(TypedValues.CycleType.TYPE_EASING, stringOrNull9);
                            }
                            if (stringOrNull10 != null) {
                                typedBundle3.add(TypedValues.CycleType.TYPE_WAVE_SHAPE, stringOrNull10);
                            }
                            if (stringOrNull11 != null) {
                                typedBundle3.add(TypedValues.CycleType.TYPE_CUSTOM_WAVE_SHAPE, stringOrNull11);
                            }
                            typedBundle3.add(100, array4.getInt(i42));
                            transition.addKeyCycle(string3, typedBundle3);
                            i42++;
                            stringOrNull8 = stringOrNull8;
                            str22 = str3;
                        }
                        i41++;
                        stringOrNull8 = stringOrNull8;
                    }
                } else {
                    str = str20;
                    str2 = str19;
                }
                i30++;
                arrayOrNull10 = arrayOrNull10;
                str22 = str22;
                str20 = str;
                str19 = str2;
                i29 = 1;
            }
        }
    }

    @Deprecated
    public static void parse(CLObject cLObject, Transition transition, CorePixelDp corePixelDp) throws CLParsingException {
        parse(cLObject, transition);
    }
}
