package androidx.constraintlayout.core.state;

import androidx.car.app.CarContext;
import androidx.constraintlayout.core.motion.utils.TypedBundle;
import androidx.constraintlayout.core.motion.utils.TypedValues;
import androidx.constraintlayout.core.parser.CLArray;
import androidx.constraintlayout.core.parser.CLElement;
import androidx.constraintlayout.core.parser.CLKey;
import androidx.constraintlayout.core.parser.CLNumber;
import androidx.constraintlayout.core.parser.CLObject;
import androidx.constraintlayout.core.parser.CLParser;
import androidx.constraintlayout.core.parser.CLParsingException;
import androidx.constraintlayout.core.parser.CLString;
import androidx.constraintlayout.core.state.helpers.BarrierReference;
import androidx.constraintlayout.core.state.helpers.ChainReference;
import androidx.constraintlayout.core.state.helpers.FlowReference;
import androidx.constraintlayout.core.state.helpers.GridReference;
import androidx.constraintlayout.core.state.helpers.GuidelineReference;
import androidx.core.view.accessibility.d;
import com.google.android.gms.measurement.api.AppMeasurementSdk;
import defpackage.b2;
import defpackage.kr;
import defpackage.lr;
import defpackage.mr;
import defpackage.nr;
import defpackage.qf;
import java.io.PrintStream;
import java.util.ArrayList;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ConstraintSetParser {

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class DesignElement {
        public String a;
        public String b;
        public HashMap c;

        public String getId() {
            return this.a;
        }

        public HashMap<String, String> getParams() {
            return this.c;
        }

        public String getType() {
            return this.b;
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class LayoutVariables {
        public final HashMap a = new HashMap();
        public final HashMap b = new HashMap();
        public final HashMap c = new HashMap();

        public final float a(CLElement cLElement) {
            if (!(cLElement instanceof CLString)) {
                return cLElement instanceof CLNumber ? ((CLNumber) cLElement).getFloat() : qf.HUE_RED;
            }
            String strContent = ((CLString) cLElement).content();
            HashMap map = this.b;
            if (map.containsKey(strContent)) {
                return ((lr) map.get(strContent)).value();
            }
            HashMap map2 = this.a;
            return map2.containsKey(strContent) ? ((Integer) map2.get(strContent)).floatValue() : qf.HUE_RED;
        }

        public void putOverride(String str, float f) {
            nr nrVar = new nr();
            nrVar.a = f;
            this.b.put(str, nrVar);
        }
    }

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class MotionLayoutDebugFlags {
        public static final MotionLayoutDebugFlags NONE;
        public static final MotionLayoutDebugFlags SHOW_ALL;
        public static final MotionLayoutDebugFlags UNKNOWN;
        public static final /* synthetic */ MotionLayoutDebugFlags[] a;

        static {
            MotionLayoutDebugFlags motionLayoutDebugFlags = new MotionLayoutDebugFlags("NONE", 0);
            NONE = motionLayoutDebugFlags;
            MotionLayoutDebugFlags motionLayoutDebugFlags2 = new MotionLayoutDebugFlags("SHOW_ALL", 1);
            SHOW_ALL = motionLayoutDebugFlags2;
            MotionLayoutDebugFlags motionLayoutDebugFlags3 = new MotionLayoutDebugFlags("UNKNOWN", 2);
            UNKNOWN = motionLayoutDebugFlags3;
            a = new MotionLayoutDebugFlags[]{motionLayoutDebugFlags, motionLayoutDebugFlags2, motionLayoutDebugFlags3};
        }

        public static MotionLayoutDebugFlags valueOf(String str) {
            return (MotionLayoutDebugFlags) Enum.valueOf(MotionLayoutDebugFlags.class, str);
        }

        public static MotionLayoutDebugFlags[] values() {
            return (MotionLayoutDebugFlags[]) a.clone();
        }
    }

    public static void a(CLObject cLObject, ConstraintReference constraintReference, LayoutVariables layoutVariables, State state, String str) throws CLParsingException {
        ArrayList<String> arrayListNames;
        str.getClass();
        int i = 6;
        byte b = 2;
        int i2 = 0;
        switch (str) {
            case "centerVertically":
                String string = cLObject.getString(str);
                boolean zEquals = string.equals("parent");
                Object obj = string;
                if (zEquals) {
                    obj = State.PARENT;
                }
                ConstraintReference constraintReferenceConstraints = state.constraints(obj);
                constraintReference.topToTop(constraintReferenceConstraints);
                constraintReference.bottomToBottom(constraintReferenceConstraints);
                break;
            case "center":
                String string2 = cLObject.getString(str);
                ConstraintReference constraintReferenceConstraints2 = string2.equals("parent") ? state.constraints(State.PARENT) : state.constraints(string2);
                constraintReference.startToStart(constraintReferenceConstraints2);
                constraintReference.endToEnd(constraintReferenceConstraints2);
                constraintReference.topToTop(constraintReferenceConstraints2);
                constraintReference.bottomToBottom(constraintReferenceConstraints2);
                break;
            case "custom":
                CLObject objectOrNull = cLObject.getObjectOrNull(str);
                if (objectOrNull != null && (arrayListNames = objectOrNull.names()) != null) {
                    int size = arrayListNames.size();
                    while (i2 < size) {
                        String str2 = arrayListNames.get(i2);
                        i2++;
                        String str3 = str2;
                        CLElement cLElement = objectOrNull.get(str3);
                        if (cLElement instanceof CLNumber) {
                            constraintReference.addCustomFloat(str3, cLElement.getFloat());
                        } else if (cLElement instanceof CLString) {
                            long jC = c(cLElement.content());
                            if (jC != -1) {
                                constraintReference.addCustomColor(str3, (int) jC);
                            }
                        }
                    }
                    break;
                }
                break;
            case "rotationX":
                constraintReference.rotationX(layoutVariables.a(cLObject.get(str)));
                break;
            case "rotationY":
                constraintReference.rotationY(layoutVariables.a(cLObject.get(str)));
                break;
            case "rotationZ":
                constraintReference.rotationZ(layoutVariables.a(cLObject.get(str)));
                break;
            case "translationX":
                layoutVariables.a(cLObject.get(str));
                constraintReference.translationX(state.a.a());
                break;
            case "translationY":
                layoutVariables.a(cLObject.get(str));
                constraintReference.translationY(state.a.a());
                break;
            case "translationZ":
                layoutVariables.a(cLObject.get(str));
                constraintReference.translationZ(state.a.a());
                break;
            case "height":
                constraintReference.setHeight(f(cLObject, str, state, state.a));
                break;
            case "motion":
                CLElement cLElement2 = cLObject.get(str);
                if (cLElement2 instanceof CLObject) {
                    CLObject cLObject2 = (CLObject) cLElement2;
                    TypedBundle typedBundle = new TypedBundle();
                    ArrayList<String> arrayListNames2 = cLObject2.names();
                    if (arrayListNames2 != null) {
                        int size2 = arrayListNames2.size();
                        int i3 = 0;
                        while (i3 < size2) {
                            String str4 = arrayListNames2.get(i3);
                            i3++;
                            String str5 = str4;
                            str5.getClass();
                            switch (str5) {
                                case "stagger":
                                    typedBundle.add(600, cLObject2.getFloat(str5));
                                    break;
                                case "easing":
                                    typedBundle.add(TypedValues.MotionType.TYPE_EASING, cLObject2.getString(str5));
                                    break;
                                case "quantize":
                                    CLElement cLElement3 = cLObject2.get(str5);
                                    if (cLElement3 instanceof CLArray) {
                                        CLArray cLArray = (CLArray) cLElement3;
                                        int size3 = cLArray.size();
                                        if (size3 > 0) {
                                            typedBundle.add(TypedValues.MotionType.TYPE_QUANTIZE_MOTIONSTEPS, cLArray.getInt(0));
                                            if (size3 > 1) {
                                                typedBundle.add(TypedValues.MotionType.TYPE_QUANTIZE_INTERPOLATOR_TYPE, cLArray.getString(1));
                                                if (size3 > 2) {
                                                    typedBundle.add(TypedValues.MotionType.TYPE_QUANTIZE_MOTION_PHASE, cLArray.getFloat(2));
                                                }
                                            }
                                        }
                                        break;
                                    } else {
                                        typedBundle.add(TypedValues.MotionType.TYPE_QUANTIZE_MOTIONSTEPS, cLObject2.getInt(str5));
                                        break;
                                    }
                                    break;
                                case "pathArc":
                                    String string3 = cLObject2.getString(str5);
                                    String[] strArr = {d.MATH_TAG_NONE_SCRIPT, "startVertical", "startHorizontal", "flip", "below", "above"};
                                    int i4 = 0;
                                    while (true) {
                                        if (i4 >= i) {
                                            i4 = -1;
                                        } else if (!strArr[i4].equals(string3)) {
                                            i4++;
                                            i = 6;
                                        }
                                    }
                                    if (i4 == -1) {
                                        System.err.println(cLObject2.getLine() + " pathArc = '" + string3 + "'");
                                        break;
                                    } else {
                                        typedBundle.add(TypedValues.MotionType.TYPE_PATHMOTION_ARC, i4);
                                        break;
                                    }
                                    break;
                                case "relativeTo":
                                    typedBundle.add(TypedValues.MotionType.TYPE_ANIMATE_RELATIVE_TO, cLObject2.getString(str5));
                                    break;
                            }
                            i = 6;
                        }
                        constraintReference.L = typedBundle;
                        break;
                    }
                }
                break;
            case "pivotX":
                constraintReference.pivotX(layoutVariables.a(cLObject.get(str)));
                break;
            case "pivotY":
                constraintReference.pivotY(layoutVariables.a(cLObject.get(str)));
                break;
            case "scaleX":
                constraintReference.scaleX(layoutVariables.a(cLObject.get(str)));
                break;
            case "scaleY":
                constraintReference.scaleY(layoutVariables.a(cLObject.get(str)));
                break;
            case "hRtlBias":
                float fA = layoutVariables.a(cLObject.get(str));
                if (state.isRtl()) {
                    fA = 1.0f - fA;
                }
                constraintReference.horizontalBias(fA);
                break;
            case "vWeight":
                constraintReference.setVerticalChainWeight(layoutVariables.a(cLObject.get(str)));
                break;
            case "alpha":
                constraintReference.alpha(layoutVariables.a(cLObject.get(str)));
                break;
            case "hBias":
                constraintReference.horizontalBias(layoutVariables.a(cLObject.get(str)));
                break;
            case "vBias":
                constraintReference.verticalBias(layoutVariables.a(cLObject.get(str)));
                break;
            case "width":
                constraintReference.setWidth(f(cLObject, str, state, state.a));
                break;
            case "hWeight":
                constraintReference.setHorizontalChainWeight(layoutVariables.a(cLObject.get(str)));
                break;
            case "centerHorizontally":
                String string4 = cLObject.getString(str);
                boolean zEquals2 = string4.equals("parent");
                Object obj2 = string4;
                if (zEquals2) {
                    obj2 = State.PARENT;
                }
                ConstraintReference constraintReferenceConstraints3 = state.constraints(obj2);
                constraintReference.startToStart(constraintReferenceConstraints3);
                constraintReference.endToEnd(constraintReferenceConstraints3);
                break;
            case "visibility":
                String string5 = cLObject.getString(str);
                string5.getClass();
                switch (string5.hashCode()) {
                    case -1901805651:
                        b = !string5.equals("invisible") ? (byte) -1 : (byte) 0;
                        break;
                    case 3178655:
                        b = !string5.equals("gone") ? (byte) -1 : (byte) 1;
                        break;
                    case 466743410:
                        if (!string5.equals("visible")) {
                            b = -1;
                        }
                        break;
                    default:
                        b = -1;
                        break;
                }
                switch (b) {
                    case 0:
                        constraintReference.visibility(4);
                        constraintReference.alpha(qf.HUE_RED);
                        break;
                    case 1:
                        constraintReference.visibility(8);
                        break;
                    case 2:
                        constraintReference.visibility(0);
                        break;
                }
                break;
            default:
                d(cLObject, constraintReference, layoutVariables, state, str);
                break;
        }
    }

    /* JADX WARN: Code duplicated, block: B:29:0x0085  */
    public static void b(int i, State state, LayoutVariables layoutVariables, CLArray cLArray) throws CLParsingException {
        String strContent;
        ChainReference chainReferenceHorizontalChain = i == 0 ? state.horizontalChain() : state.verticalChain();
        CLElement cLElement = cLArray.get(1);
        if (cLElement instanceof CLArray) {
            CLArray cLArray2 = (CLArray) cLElement;
            if (cLArray2.size() < 1) {
                return;
            }
            for (int i2 = 0; i2 < cLArray2.size(); i2++) {
                chainReferenceHorizontalChain.add(cLArray2.getString(i2));
            }
            if (cLArray.size() > 2) {
                CLElement cLElement2 = cLArray.get(2);
                if (cLElement2 instanceof CLObject) {
                    CLObject cLObject = (CLObject) cLElement2;
                    ArrayList<String> arrayListNames = cLObject.names();
                    int size = arrayListNames.size();
                    int i3 = 0;
                    while (i3 < size) {
                        String str = arrayListNames.get(i3);
                        i3++;
                        String str2 = str;
                        str2.getClass();
                        if (str2.equals("style")) {
                            CLElement cLElement3 = cLObject.get(str2);
                            if (cLElement3 instanceof CLArray) {
                                CLArray cLArray3 = (CLArray) cLElement3;
                                if (cLArray3.size() > 1) {
                                    strContent = cLArray3.getString(0);
                                    chainReferenceHorizontalChain.c(cLArray3.getFloat(1));
                                } else {
                                    strContent = cLElement3.content();
                                }
                            } else {
                                strContent = cLElement3.content();
                            }
                            strContent.getClass();
                            if (strContent.equals("packed")) {
                                chainReferenceHorizontalChain.style(State.Chain.PACKED);
                            } else if (strContent.equals("spread_inside")) {
                                chainReferenceHorizontalChain.style(State.Chain.SPREAD_INSIDE);
                            } else {
                                chainReferenceHorizontalChain.style(State.Chain.SPREAD);
                            }
                        } else {
                            d(cLObject, chainReferenceHorizontalChain, layoutVariables, state, str2);
                        }
                    }
                }
            }
        }
    }

    public static long c(String str) {
        if (!str.startsWith("#")) {
            return -1L;
        }
        String strSubstring = str.substring(1);
        if (strSubstring.length() == 6) {
            strSubstring = "FF".concat(strSubstring);
        }
        return Long.parseLong(strSubstring, 16);
    }

    /* JADX WARN: Can't fix incorrect switch cases order, some code will duplicate */
    /* JADX WARN: Code duplicated, block: B:106:0x0198  */
    /* JADX WARN: Code duplicated, block: B:128:0x01ee  */
    /* JADX WARN: Code duplicated, block: B:163:0x0264  */
    /* JADX WARN: Code duplicated, block: B:20:0x0083  */
    /* JADX WARN: Code duplicated, block: B:61:0x00ed  */
    /* JADX WARN: Code duplicated, block: B:82:0x0130  */
    /* JADX WARN: Failed to find 'out' block for switch in B:53:0x00d0. Please report as an issue. */
    /* JADX WARN: Failed to restore switch over string. Please report as a decompilation issue */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r16v0 */
    /* JADX WARN: Type inference failed for: r16v1 */
    /* JADX WARN: Type inference failed for: r16v2 */
    /* JADX WARN: Type inference failed for: r16v3 */
    /* JADX WARN: Type inference failed for: r16v4 */
    public static void d(CLObject cLObject, ConstraintReference constraintReference, LayoutVariables layoutVariables, State state, String str) throws CLParsingException {
        float fA;
        float fA2;
        boolean z;
        char c;
        boolean z2;
        boolean z3;
        ?? r16;
        boolean z4;
        boolean zIsRtl = state.isRtl();
        boolean z5 = !zIsRtl;
        CLArray arrayOrNull = cLObject.getArrayOrNull(str);
        if (arrayOrNull == null || arrayOrNull.size() <= 1) {
            String stringOrNull = cLObject.getStringOrNull(str);
            if (stringOrNull != null) {
                ConstraintReference constraintReferenceConstraints = stringOrNull.equals("parent") ? state.constraints(State.PARENT) : state.constraints(stringOrNull);
                str.getClass();
                switch (str) {
                    case "baseline":
                        state.baselineNeededFor(constraintReference.getKey());
                        state.baselineNeededFor(constraintReferenceConstraints.getKey());
                        constraintReference.baselineToBaseline(constraintReferenceConstraints);
                        break;
                    case "bottom":
                        constraintReference.bottomToBottom(constraintReferenceConstraints);
                        break;
                    case "end":
                        if (zIsRtl) {
                            constraintReference.leftToLeft(constraintReferenceConstraints);
                            break;
                        } else {
                            constraintReference.rightToRight(constraintReferenceConstraints);
                            break;
                        }
                        break;
                    case "top":
                        constraintReference.topToTop(constraintReferenceConstraints);
                        break;
                    case "start":
                        if (zIsRtl) {
                            constraintReference.rightToRight(constraintReferenceConstraints);
                            break;
                        } else {
                            constraintReference.leftToLeft(constraintReferenceConstraints);
                            break;
                        }
                        break;
                }
            }
            return;
        }
        String string = arrayOrNull.getString(0);
        String stringOrNull2 = arrayOrNull.getStringOrNull(1);
        int size = arrayOrNull.size();
        float fA3 = qf.HUE_RED;
        if (size > 2) {
            layoutVariables.a(arrayOrNull.getOrNull(2));
            fA = state.a.a();
        } else {
            fA = 0.0f;
        }
        if (arrayOrNull.size() > 3) {
            layoutVariables.a(arrayOrNull.getOrNull(3));
            fA2 = state.a.a();
        } else {
            fA2 = 0.0f;
        }
        ConstraintReference constraintReferenceConstraints2 = string.equals("parent") ? state.constraints(State.PARENT) : state.constraints(string);
        str.getClass();
        switch (str) {
            case "baseline":
                z = true;
                c = 2;
                stringOrNull2.getClass();
                switch (stringOrNull2) {
                    case "baseline":
                        state.baselineNeededFor(constraintReference.getKey());
                        state.baselineNeededFor(constraintReferenceConstraints2.getKey());
                        constraintReference.baselineToBaseline(constraintReferenceConstraints2);
                        break;
                    case "bottom":
                        state.baselineNeededFor(constraintReference.getKey());
                        constraintReference.baselineToBottom(constraintReferenceConstraints2);
                        break;
                    case "top":
                        state.baselineNeededFor(constraintReference.getKey());
                        constraintReference.baselineToTop(constraintReferenceConstraints2);
                        break;
                }
                z2 = z;
                z3 = false;
                break;
            case "circular":
                z = true;
                float fA4 = layoutVariables.a(arrayOrNull.get(1));
                c = 2;
                if (arrayOrNull.size() > 2) {
                    layoutVariables.a(arrayOrNull.getOrNull(2));
                    fA3 = state.a.a();
                }
                constraintReference.circularConstraint(constraintReferenceConstraints2, fA4, fA3);
                z2 = z;
                z3 = false;
                break;
            case "bottom":
                stringOrNull2.getClass();
                switch (stringOrNull2) {
                    case "baseline":
                        state.baselineNeededFor(constraintReferenceConstraints2.getKey());
                        constraintReference.E = State.Constraint.BOTTOM_TO_BASELINE;
                        constraintReference.x = constraintReferenceConstraints2;
                        break;
                    case "bottom":
                        constraintReference.bottomToBottom(constraintReferenceConstraints2);
                        break;
                    case "top":
                        constraintReference.bottomToTop(constraintReferenceConstraints2);
                        break;
                }
                z = true;
                c = 2;
                z2 = z;
                z3 = false;
                break;
            case "end":
                z2 = zIsRtl;
                z = true;
                c = 2;
                z3 = true;
                break;
            case "top":
                stringOrNull2.getClass();
                switch (stringOrNull2) {
                    case "baseline":
                        state.baselineNeededFor(constraintReferenceConstraints2.getKey());
                        constraintReference.E = State.Constraint.TOP_TO_BASELINE;
                        constraintReference.w = constraintReferenceConstraints2;
                        break;
                    case "bottom":
                        constraintReference.topToBottom(constraintReferenceConstraints2);
                        break;
                    case "top":
                        constraintReference.topToTop(constraintReferenceConstraints2);
                        break;
                }
                z = true;
                c = 2;
                z2 = z;
                z3 = false;
                break;
            case "left":
                z2 = true;
                z = true;
                c = 2;
                z3 = true;
                break;
            case "right":
                z2 = false;
                z = true;
                c = 2;
                z3 = true;
                break;
            case "start":
                z2 = z5;
                z = true;
                c = 2;
                z3 = true;
                break;
            default:
                z = true;
                c = 2;
                z2 = z;
                z3 = false;
                break;
        }
        if (z3) {
            stringOrNull2.getClass();
            switch (stringOrNull2.hashCode()) {
                case 100571:
                    if (!stringOrNull2.equals("end")) {
                        r16 = -1;
                    } else {
                        r16 = 0;
                    }
                    break;
                case 108511772:
                    if (!stringOrNull2.equals("right")) {
                        r16 = -1;
                    } else {
                        r16 = z;
                    }
                    break;
                case 109757538:
                    if (!stringOrNull2.equals("start")) {
                        r16 = -1;
                    } else {
                        r16 = c;
                    }
                    break;
                default:
                    r16 = -1;
                    break;
            }
            switch (r16) {
                case 0:
                    z4 = zIsRtl;
                    break;
                case 1:
                    z4 = false;
                    break;
                case 2:
                    z4 = z5;
                    break;
                default:
                    z4 = z;
                    break;
            }
            if (z2) {
                if (z4) {
                    constraintReference.leftToLeft(constraintReferenceConstraints2);
                } else {
                    constraintReference.leftToRight(constraintReferenceConstraints2);
                }
            } else if (z4) {
                constraintReference.rightToLeft(constraintReferenceConstraints2);
            } else {
                constraintReference.rightToRight(constraintReferenceConstraints2);
            }
        }
        constraintReference.margin(Float.valueOf(fA)).marginGone(Float.valueOf(fA2));
    }

    public static void e(CoreMotionScene coreMotionScene, CLObject cLObject) throws CLParsingException {
        ArrayList<String> arrayList;
        int i;
        int i2;
        ArrayList<String> arrayListNames = cLObject.names();
        if (arrayListNames == null) {
            return;
        }
        int size = arrayListNames.size();
        int i3 = 0;
        while (i3 < size) {
            String str = arrayListNames.get(i3);
            i3++;
            CLObject object = cLObject.getObject(str);
            String stringOrNull = object.getStringOrNull("Extends");
            if (stringOrNull == null || stringOrNull.isEmpty()) {
                arrayList = arrayListNames;
                i = size;
                object.toJSON();
                coreMotionScene.a();
                arrayListNames = arrayList;
                size = i;
            } else {
                String strB = coreMotionScene.b();
                if (strB != null) {
                    CLObject cLObject2 = CLParser.parse(strB);
                    ArrayList<String> arrayListNames2 = object.names();
                    if (arrayListNames2 != null) {
                        int size2 = arrayListNames2.size();
                        int i4 = 0;
                        while (i4 < size2) {
                            String str2 = arrayListNames2.get(i4);
                            i4++;
                            String str3 = str2;
                            CLElement cLElement = object.get(str3);
                            if (cLElement instanceof CLObject) {
                                CLObject cLObject3 = (CLObject) cLElement;
                                if (cLObject2.has(str3)) {
                                    CLObject object2 = cLObject2.getObject(str3);
                                    ArrayList<String> arrayListNames3 = cLObject3.names();
                                    int size3 = arrayListNames3.size();
                                    int i5 = 0;
                                    while (i5 < size3) {
                                        String str4 = arrayListNames3.get(i5);
                                        i5++;
                                        String str5 = str4;
                                        if (str5.equals("clear")) {
                                            CLArray array = cLObject3.getArray("clear");
                                            ArrayList<String> arrayList2 = arrayListNames;
                                            int i6 = 0;
                                            while (i6 < array.size()) {
                                                String stringOrNull2 = array.getStringOrNull(i6);
                                                if (stringOrNull2 != null) {
                                                    byte b = -1;
                                                    switch (stringOrNull2.hashCode()) {
                                                        case -1727069561:
                                                            i2 = size;
                                                            if (stringOrNull2.equals("transforms")) {
                                                                b = 0;
                                                            }
                                                            break;
                                                        case -1606703562:
                                                            i2 = size;
                                                            if (stringOrNull2.equals(CarContext.CONSTRAINT_SERVICE)) {
                                                                b = 1;
                                                            }
                                                            break;
                                                        case 414334925:
                                                            i2 = size;
                                                            if (stringOrNull2.equals("dimensions")) {
                                                                b = 2;
                                                            }
                                                            break;
                                                        default:
                                                            i2 = size;
                                                            break;
                                                    }
                                                    switch (b) {
                                                        case 0:
                                                            object2.remove("visibility");
                                                            object2.remove("alpha");
                                                            object2.remove("pivotX");
                                                            object2.remove("pivotY");
                                                            object2.remove("rotationX");
                                                            object2.remove("rotationY");
                                                            object2.remove("rotationZ");
                                                            object2.remove("scaleX");
                                                            object2.remove("scaleY");
                                                            object2.remove("translationX");
                                                            object2.remove("translationY");
                                                            break;
                                                        case 1:
                                                            object2.remove("start");
                                                            object2.remove("end");
                                                            object2.remove("top");
                                                            object2.remove("bottom");
                                                            object2.remove("baseline");
                                                            object2.remove("center");
                                                            object2.remove("centerHorizontally");
                                                            object2.remove("centerVertically");
                                                            break;
                                                        case 2:
                                                            object2.remove("width");
                                                            object2.remove("height");
                                                            break;
                                                        default:
                                                            object2.remove(stringOrNull2);
                                                            break;
                                                    }
                                                } else {
                                                    i2 = size;
                                                }
                                                i6++;
                                                size = i2;
                                            }
                                            arrayListNames = arrayList2;
                                        } else {
                                            object2.put(str5, cLObject3.get(str5));
                                        }
                                    }
                                } else {
                                    cLObject2.put(str3, cLObject3);
                                }
                            }
                            arrayListNames = arrayListNames;
                            size = size;
                        }
                        arrayList = arrayListNames;
                        i = size;
                        cLObject2.toJSON();
                        coreMotionScene.a();
                        arrayListNames = arrayList;
                        size = i;
                    }
                }
            }
        }
    }

    public static Dimension f(CLObject cLObject, String str, State state, CorePixelDp corePixelDp) throws CLParsingException {
        CLElement cLElement = cLObject.get(str);
        Dimension dimensionCreateFixed = Dimension.createFixed(0);
        if (cLElement instanceof CLString) {
            return g(cLElement.content());
        }
        if (cLElement instanceof CLNumber) {
            cLObject.getFloat(str);
            return Dimension.createFixed(state.convertDimension(Float.valueOf(corePixelDp.a())));
        }
        if (cLElement instanceof CLObject) {
            CLObject cLObject2 = (CLObject) cLElement;
            String stringOrNull = cLObject2.getStringOrNull(AppMeasurementSdk.ConditionalUserProperty.VALUE);
            if (stringOrNull != null) {
                dimensionCreateFixed = g(stringOrNull);
            }
            CLElement orNull = cLObject2.getOrNull("min");
            if (orNull != null) {
                if (orNull instanceof CLNumber) {
                    ((CLNumber) orNull).getFloat();
                    dimensionCreateFixed.min(state.convertDimension(Float.valueOf(corePixelDp.a())));
                } else if (orNull instanceof CLString) {
                    dimensionCreateFixed.min(Dimension.WRAP_DIMENSION);
                }
            }
            CLElement orNull2 = cLObject2.getOrNull("max");
            if (orNull2 != null) {
                if (orNull2 instanceof CLNumber) {
                    ((CLNumber) orNull2).getFloat();
                    dimensionCreateFixed.max(state.convertDimension(Float.valueOf(corePixelDp.a())));
                    return dimensionCreateFixed;
                }
                if (orNull2 instanceof CLString) {
                    dimensionCreateFixed.max(Dimension.WRAP_DIMENSION);
                }
            }
        }
        return dimensionCreateFixed;
    }

    public static Dimension g(String str) {
        Dimension dimensionCreateFixed = Dimension.createFixed(0);
        str.getClass();
        switch (str) {
            case "preferWrap":
                return Dimension.createSuggested(Dimension.WRAP_DIMENSION);
            case "parent":
                return Dimension.createParent();
            case "spread":
                return Dimension.createSuggested(Dimension.SPREAD_DIMENSION);
            case "wrap":
                return Dimension.createWrap();
            default:
                if (str.endsWith("%")) {
                    return Dimension.createPercent(0, Float.parseFloat(str.substring(0, str.indexOf(37))) / 100.0f).suggested(0);
                }
                return str.contains(":") ? Dimension.createRatio(str).suggested(Dimension.SPREAD_DIMENSION) : dimensionCreateFixed;
        }
    }

    public static void h(int i, State state, String str, CLObject cLObject) throws CLParsingException {
        float fA;
        ArrayList<String> arrayListNames = cLObject.names();
        if (arrayListNames == null) {
            return;
        }
        ConstraintReference constraintReferenceConstraints = state.constraints(str);
        if (i == 0) {
            state.horizontalGuideline(str);
        } else {
            state.verticalGuideline(str);
        }
        boolean z = !state.isRtl() || i == 0;
        GuidelineReference guidelineReference = (GuidelineReference) constraintReferenceConstraints.getFacade();
        int size = arrayListNames.size();
        float fA2 = qf.HUE_RED;
        boolean z2 = false;
        boolean z3 = true;
        int i2 = 0;
        while (i2 < size) {
            String str2 = arrayListNames.get(i2);
            i2++;
            String str3 = str2;
            str3.getClass();
            switch (str3) {
                case "percent":
                    CLArray arrayOrNull = cLObject.getArrayOrNull(str3);
                    if (arrayOrNull != null) {
                        if (arrayOrNull.size() > 1) {
                            String string = arrayOrNull.getString(0);
                            float f = arrayOrNull.getFloat(1);
                            string.getClass();
                            switch (string) {
                                case "end":
                                    z3 = !z;
                                    fA2 = f;
                                    break;
                                case "left":
                                    fA2 = f;
                                    z2 = true;
                                    z3 = true;
                                    break;
                                case "right":
                                    fA2 = f;
                                    z3 = false;
                                    break;
                                case "start":
                                    z3 = z;
                                    fA2 = f;
                                    break;
                                default:
                                    fA2 = f;
                                    break;
                            }
                        }
                        z2 = true;
                        break;
                    } else {
                        fA2 = cLObject.getFloat(str3);
                        z2 = true;
                        z3 = true;
                        break;
                    }
                    break;
                case "end":
                    cLObject.getFloat(str3);
                    fA = state.a.a();
                    z3 = !z;
                    fA2 = fA;
                    break;
                case "left":
                    cLObject.getFloat(str3);
                    fA2 = state.a.a();
                    z3 = true;
                    break;
                case "right":
                    cLObject.getFloat(str3);
                    fA2 = state.a.a();
                    z3 = false;
                    break;
                case "start":
                    cLObject.getFloat(str3);
                    fA = state.a.a();
                    z3 = z;
                    fA2 = fA;
                    break;
                default:
                    break;
            }
        }
        if (z2) {
            if (z3) {
                guidelineReference.percent(fA2);
                return;
            } else {
                guidelineReference.percent(1.0f - fA2);
                return;
            }
        }
        if (z3) {
            guidelineReference.start(Float.valueOf(fA2));
        } else {
            guidelineReference.end(Float.valueOf(fA2));
        }
    }

    public static void i(State state, LayoutVariables layoutVariables, String str, CLObject cLObject) throws CLParsingException {
        ConstraintReference constraintReferenceConstraints = state.constraints(str);
        if (constraintReferenceConstraints.getWidth() == null) {
            constraintReferenceConstraints.setWidth(Dimension.createWrap());
        }
        if (constraintReferenceConstraints.getHeight() == null) {
            constraintReferenceConstraints.setHeight(Dimension.createWrap());
        }
        ArrayList<String> arrayListNames = cLObject.names();
        if (arrayListNames == null) {
            return;
        }
        int size = arrayListNames.size();
        int i = 0;
        while (i < size) {
            String str2 = arrayListNames.get(i);
            i++;
            a(cLObject, constraintReferenceConstraints, layoutVariables, state, str2);
        }
    }

    public static void parseDesignElementsJSON(String str, ArrayList<DesignElement> arrayList) throws CLParsingException {
        CLObject cLObject = CLParser.parse(str);
        ArrayList<String> arrayListNames = cLObject.names();
        if (arrayListNames != null && arrayListNames.size() > 0) {
            String str2 = arrayListNames.get(0);
            CLElement cLElement = cLObject.get(str2);
            str2.getClass();
            if (str2.equals("Design") && (cLElement instanceof CLObject)) {
                CLObject cLObject2 = (CLObject) cLElement;
                ArrayList<String> arrayListNames2 = cLObject2.names();
                for (int i = 0; i < arrayListNames2.size(); i++) {
                    String str3 = arrayListNames2.get(i);
                    CLObject cLObject3 = (CLObject) cLObject2.get(str3);
                    System.out.printf(b2.q("element found ", str3, ""), new Object[0]);
                    String stringOrNull = cLObject3.getStringOrNull("type");
                    if (stringOrNull != null) {
                        HashMap map = new HashMap();
                        int size = cLObject3.size();
                        for (int i2 = 0; i2 < size; i2++) {
                            CLKey cLKey = (CLKey) cLObject3.get(i);
                            String strContent = cLKey.content();
                            String strContent2 = cLKey.getValue().content();
                            if (strContent2 != null) {
                                map.put(strContent, strContent2);
                            }
                        }
                        DesignElement designElement = new DesignElement();
                        designElement.a = str2;
                        designElement.b = stringOrNull;
                        designElement.c = map;
                        arrayList.add(designElement);
                    }
                }
            }
        }
    }

    public static void parseJSON(String str, Transition transition, int i) {
        CLObject objectOrNull;
        try {
            CLObject cLObject = CLParser.parse(str);
            ArrayList<String> arrayListNames = cLObject.names();
            if (arrayListNames == null) {
                return;
            }
            int size = arrayListNames.size();
            int i2 = 0;
            while (i2 < size) {
                String str2 = arrayListNames.get(i2);
                i2++;
                String str3 = str2;
                CLElement cLElement = cLObject.get(str3);
                if ((cLElement instanceof CLObject) && (objectOrNull = ((CLObject) cLElement).getObjectOrNull("custom")) != null) {
                    ArrayList<String> arrayListNames2 = objectOrNull.names();
                    int size2 = arrayListNames2.size();
                    int i3 = 0;
                    while (i3 < size2) {
                        String str4 = arrayListNames2.get(i3);
                        i3++;
                        String str5 = str4;
                        CLElement cLElement2 = objectOrNull.get(str5);
                        if (cLElement2 instanceof CLNumber) {
                            transition.addCustomFloat(i, str3, str5, cLElement2.getFloat());
                        } else if (cLElement2 instanceof CLString) {
                            long jC = c(cLElement2.content());
                            if (jC != -1) {
                                transition.addCustomColor(i, str3, str5, (int) jC);
                            }
                        }
                    }
                }
            }
        } catch (CLParsingException e) {
            System.err.println("Error parsing JSON " + e);
        }
    }

    public static void parseMotionSceneJSON(CoreMotionScene coreMotionScene, String str) {
        ArrayList<String> arrayListNames;
        try {
            CLObject cLObject = CLParser.parse(str);
            ArrayList<String> arrayListNames2 = cLObject.names();
            if (arrayListNames2 == null) {
                return;
            }
            int size = arrayListNames2.size();
            int i = 0;
            while (i < size) {
                String str2 = arrayListNames2.get(i);
                i++;
                String str3 = str2;
                CLElement cLElement = cLObject.get(str3);
                if (cLElement instanceof CLObject) {
                    CLObject cLObject2 = (CLObject) cLElement;
                    int iHashCode = str3.hashCode();
                    if (iHashCode != -2137403731) {
                        if (iHashCode != -241441378) {
                            if (iHashCode == 1101852654 && str3.equals("ConstraintSets")) {
                                e(coreMotionScene, cLObject2);
                            }
                        } else if (str3.equals(TypedValues.TransitionType.NAME) && (arrayListNames = cLObject2.names()) != null) {
                            int size2 = arrayListNames.size();
                            int i2 = 0;
                            while (i2 < size2) {
                                String str4 = arrayListNames.get(i2);
                                i2++;
                                cLObject2.getObject(str4).toJSON();
                                coreMotionScene.c();
                            }
                        }
                    } else if (str3.equals("Header") && cLObject2.getStringOrNull("export") != null) {
                        coreMotionScene.d();
                    }
                }
            }
        } catch (CLParsingException e) {
            System.err.println("Error parsing JSON " + e);
        }
    }

    /* JADX WARN: Can't fix incorrect switch cases order, some code will duplicate */
    /* JADX WARN: Code duplicated, block: B:195:0x0389  */
    /* JADX WARN: Code duplicated, block: B:212:0x03e9  */
    /* JADX WARN: Code duplicated, block: B:223:0x0453  */
    /* JADX WARN: Code duplicated, block: B:235:0x0498  */
    /* JADX WARN: Code duplicated, block: B:263:0x0511  */
    /* JADX WARN: Code duplicated, block: B:280:0x0574  */
    /* JADX WARN: Code duplicated, block: B:305:0x060c  */
    /* JADX WARN: Code duplicated, block: B:328:0x0675  */
    /* JADX WARN: Code duplicated, block: B:378:0x073e A[PHI: r16
  0x073e: PHI (r16v13 java.util.ArrayList<java.lang.String>) = 
  (r16v4 java.util.ArrayList<java.lang.String>)
  (r16v5 java.util.ArrayList<java.lang.String>)
  (r16v6 java.util.ArrayList<java.lang.String>)
  (r16v7 java.util.ArrayList<java.lang.String>)
  (r16v8 java.util.ArrayList<java.lang.String>)
  (r16v9 java.util.ArrayList<java.lang.String>)
  (r16v10 java.util.ArrayList<java.lang.String>)
  (r16v11 java.util.ArrayList<java.lang.String>)
  (r16v14 java.util.ArrayList<java.lang.String>)
 binds: [B:408:0x079b, B:404:0x0790, B:400:0x0785, B:396:0x077a, B:392:0x076f, B:388:0x0762, B:384:0x0755, B:380:0x0749, B:377:0x073c] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code duplicated, block: B:37:0x00a1  */
    /* JADX WARN: Code duplicated, block: B:423:0x07e0  */
    /* JADX WARN: Code duplicated, block: B:425:0x07e8  */
    /* JADX WARN: Code duplicated, block: B:427:0x07f0  */
    /* JADX WARN: Code duplicated, block: B:428:0x07f6  */
    /* JADX WARN: Code duplicated, block: B:470:0x0953  */
    /* JADX WARN: Code duplicated, block: B:583:0x0b14  */
    /* JADX WARN: Code duplicated, block: B:672:0x0d53  */
    /* JADX WARN: Code duplicated, block: B:691:0x0d7e  */
    /* JADX WARN: Code duplicated, block: B:91:0x0167 A[PHI: r30
  0x0167: PHI (r30v25 int) = 
  (r30v11 int)
  (r30v12 int)
  (r30v13 int)
  (r30v14 int)
  (r30v15 int)
  (r30v16 int)
  (r30v17 int)
  (r30v18 int)
  (r30v19 int)
  (r30v20 int)
  (r30v21 int)
  (r30v22 int)
  (r30v23 int)
  (r30v26 int)
 binds: [B:141:0x021c, B:137:0x020f, B:133:0x0202, B:129:0x01f5, B:125:0x01e8, B:121:0x01db, B:117:0x01ce, B:113:0x01be, B:109:0x01b0, B:105:0x01a0, B:101:0x0190, B:97:0x0182, B:93:0x0172, B:90:0x0165] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code duplicated, block: B:9:0x002b  */
    public static void populateState(CLObject cLObject, State state, LayoutVariables layoutVariables) throws CLParsingException {
        byte b;
        ArrayList<String> arrayList;
        int i;
        int i2;
        CLObject cLObject2;
        String stringOrNull;
        CLObject cLObject3;
        String stringOrNull2;
        CLObject cLObject4;
        ArrayList<String> arrayListNames;
        CLObject cLObject5;
        ArrayList<String> arrayListNames2;
        String str;
        byte b2;
        String strContent;
        int i3;
        ArrayList<String> arrayList2;
        byte b3;
        ChainReference chainReference;
        Object obj;
        ChainReference chainReference2;
        int i4;
        float f;
        float fA;
        float fA2;
        float f2;
        float fA3;
        String strContent2;
        String str2;
        boolean z;
        ArrayList<String> arrayList3;
        int i5;
        byte b4;
        String str3;
        Object obj2;
        Object obj3;
        String strContent3;
        String str4;
        String string;
        Float fValueOf;
        Float f3;
        Float fValueOf2;
        String strContent4;
        String str5;
        String string2;
        Float fValueOf3;
        Float f4;
        Float fValueOf4;
        float f5;
        float fA4;
        float f6;
        ArrayList<String> arrayListNames3 = cLObject.names();
        if (arrayListNames3 == null) {
            return;
        }
        int size = arrayListNames3.size();
        for (int i6 = 0; i6 < size; i6 = i2) {
            int i7 = i6 + 1;
            String str6 = arrayListNames3.get(i6);
            CLElement cLElement = cLObject.get(str6);
            str6.getClass();
            switch (str6) {
                case "Helpers":
                    b = 0;
                    break;
                case "Generate":
                    b = 1;
                    break;
                case "Variables":
                    b = 2;
                    break;
                default:
                    b = -1;
                    break;
            }
            String string3 = null;
            switch (b) {
                case 0:
                    arrayList = arrayListNames3;
                    i = size;
                    i2 = i7;
                    if (cLElement instanceof CLArray) {
                        CLArray cLArray = (CLArray) cLElement;
                        for (int i8 = 0; i8 < cLArray.size(); i8++) {
                            CLElement cLElement2 = cLArray.get(i8);
                            if (cLElement2 instanceof CLArray) {
                                CLArray cLArray2 = (CLArray) cLElement2;
                                if (cLArray2.size() > 1) {
                                    String string4 = cLArray2.getString(0);
                                    string4.getClass();
                                    switch (string4) {
                                        case "vGuideline":
                                            CLElement cLElement3 = cLArray2.get(1);
                                            if (!(cLElement3 instanceof CLObject) || (stringOrNull = (cLObject2 = (CLObject) cLElement3).getStringOrNull("id")) == null) {
                                                break;
                                            } else {
                                                h(1, state, stringOrNull, cLObject2);
                                                break;
                                            }
                                            break;
                                        case "hChain":
                                            b(0, state, layoutVariables, cLArray2);
                                            break;
                                        case "vChain":
                                            b(1, state, layoutVariables, cLArray2);
                                            break;
                                        case "hGuideline":
                                            CLElement cLElement4 = cLArray2.get(1);
                                            if ((cLElement4 instanceof CLObject) && (stringOrNull2 = (cLObject3 = (CLObject) cLElement4).getStringOrNull("id")) != null) {
                                                h(0, state, stringOrNull2, cLObject3);
                                            }
                                            break;
                                        default:
                                            break;
                                    }
                                }
                            }
                        }
                    }
                    break;
                case 1:
                    arrayList = arrayListNames3;
                    i = size;
                    i2 = i7;
                    if ((cLElement instanceof CLObject) && (arrayListNames = (cLObject4 = (CLObject) cLElement).names()) != null) {
                        int size2 = arrayListNames.size();
                        int i9 = 0;
                        while (i9 < size2) {
                            String str7 = arrayListNames.get(i9);
                            i9++;
                            String str8 = str7;
                            CLElement cLElement5 = cLObject4.get(str8);
                            HashMap map = layoutVariables.c;
                            ArrayList arrayList4 = map.containsKey(str8) ? (ArrayList) map.get(str8) : null;
                            if (arrayList4 != null && (cLElement5 instanceof CLObject)) {
                                int size3 = arrayList4.size();
                                int i10 = 0;
                                while (i10 < size3) {
                                    Object obj4 = arrayList4.get(i10);
                                    i10++;
                                    i(state, layoutVariables, (String) obj4, (CLObject) cLElement5);
                                }
                            }
                        }
                    }
                    break;
                case 2:
                    arrayList = arrayListNames3;
                    i = size;
                    i2 = i7;
                    if ((cLElement instanceof CLObject) && (arrayListNames2 = (cLObject5 = (CLObject) cLElement).names()) != null) {
                        int size4 = arrayListNames2.size();
                        int i11 = 0;
                        while (i11 < size4) {
                            String str9 = arrayListNames2.get(i11);
                            i11++;
                            String str10 = str9;
                            CLElement cLElement6 = cLObject5.get(str10);
                            if (cLElement6 instanceof CLNumber) {
                                layoutVariables.a.put(str10, Integer.valueOf(cLElement6.getInt()));
                            } else if (cLElement6 instanceof CLObject) {
                                CLObject cLObject6 = (CLObject) cLElement6;
                                if (cLObject6.has(TypedValues.TransitionType.S_FROM) && cLObject6.has(TypedValues.TransitionType.S_TO)) {
                                    float fA5 = layoutVariables.a(cLObject6.get(TypedValues.TransitionType.S_FROM));
                                    float fA6 = layoutVariables.a(cLObject6.get(TypedValues.TransitionType.S_TO));
                                    String stringOrNull3 = cLObject6.getStringOrNull("prefix");
                                    String stringOrNull4 = cLObject6.getStringOrNull("postfix");
                                    HashMap map2 = layoutVariables.b;
                                    if (!map2.containsKey(str10) || !(map2.get(str10) instanceof nr)) {
                                        kr krVar = new kr();
                                        krVar.a = false;
                                        krVar.d = qf.HUE_RED;
                                        if (stringOrNull3 == null) {
                                            stringOrNull3 = "";
                                        }
                                        krVar.b = stringOrNull3;
                                        if (stringOrNull4 == null) {
                                            stringOrNull4 = "";
                                        }
                                        krVar.c = stringOrNull4;
                                        krVar.e = fA6;
                                        map2.put(str10, krVar);
                                        HashMap map3 = layoutVariables.c;
                                        ArrayList arrayList5 = new ArrayList();
                                        int i12 = (int) fA5;
                                        int i13 = (int) fA6;
                                        int i14 = i12;
                                        while (i12 <= i13) {
                                            arrayList5.add(krVar.b + i14 + krVar.c);
                                            i14++;
                                            i12++;
                                        }
                                        map3.put(str10, arrayList5);
                                    }
                                } else if (cLObject6.has(TypedValues.TransitionType.S_FROM) && cLObject6.has("step")) {
                                    float fA7 = layoutVariables.a(cLObject6.get(TypedValues.TransitionType.S_FROM));
                                    float fA8 = layoutVariables.a(cLObject6.get("step"));
                                    HashMap map4 = layoutVariables.b;
                                    if (!map4.containsKey(str10) || !(map4.get(str10) instanceof nr)) {
                                        mr mrVar = new mr();
                                        mrVar.a = fA8;
                                        mrVar.b = fA7;
                                        map4.put(str10, mrVar);
                                    }
                                } else if (cLObject6.has("ids")) {
                                    CLArray array = cLObject6.getArray("ids");
                                    ArrayList arrayList6 = new ArrayList();
                                    for (int i15 = 0; i15 < array.size(); i15++) {
                                        arrayList6.add(array.getString(i15));
                                    }
                                    layoutVariables.c.put(str10, arrayList6);
                                } else if (cLObject6.has("tag")) {
                                    layoutVariables.c.put(str10, state.getIdsForTag(cLObject6.getString("tag")));
                                }
                            }
                        }
                    }
                    break;
                default:
                    if (!(cLElement instanceof CLObject)) {
                        arrayList = arrayListNames3;
                        i = size;
                        i2 = i7;
                        if (cLElement instanceof CLNumber) {
                            layoutVariables.a.put(str6, Integer.valueOf(cLElement.getInt()));
                        }
                        break;
                    } else {
                        CLObject cLObject7 = (CLObject) cLElement;
                        ArrayList<String> arrayListNames4 = cLObject7.names();
                        int size5 = arrayListNames4.size();
                        arrayList = arrayListNames3;
                        int i16 = 0;
                        while (true) {
                            str = "type";
                            if (i16 < size5) {
                                String str11 = arrayListNames4.get(i16);
                                i16++;
                                ArrayList<String> arrayList7 = arrayListNames4;
                                if (str11.equals("type")) {
                                    string3 = cLObject7.getString("type");
                                } else {
                                    arrayListNames4 = arrayList7;
                                }
                            }
                        }
                        String str12 = string3;
                        if (str12 == null) {
                            i = size;
                            i2 = i7;
                            i(state, layoutVariables, str6, cLObject7);
                            break;
                        } else {
                            String str13 = "hFlow";
                            i = size;
                            switch (str12) {
                                case "vGuideline":
                                    b2 = 0;
                                    break;
                                case "column":
                                    b2 = 1;
                                    break;
                                case "hChain":
                                    b2 = 2;
                                    break;
                                case "vChain":
                                    b2 = 3;
                                    break;
                                case "barrier":
                                    b2 = 4;
                                    break;
                                case "row":
                                    b2 = 5;
                                    break;
                                case "grid":
                                    b2 = 6;
                                    break;
                                case "hFlow":
                                    b2 = 7;
                                    break;
                                case "vFlow":
                                    b2 = 8;
                                    break;
                                case "hGuideline":
                                    b2 = 9;
                                    break;
                                default:
                                    b2 = -1;
                                    break;
                            }
                            i2 = i7;
                            switch (b2) {
                                case 0:
                                    h(1, state, str6, cLObject7);
                                    break;
                                case 1:
                                case 5:
                                case 6:
                                    GridReference grid = state.getGrid(str6, str12);
                                    ArrayList<String> arrayListNames5 = cLObject7.names();
                                    int size6 = arrayListNames5.size();
                                    int i17 = 0;
                                    while (i17 < size6) {
                                        int i18 = i17 + 1;
                                        String str14 = arrayListNames5.get(i17);
                                        str14.getClass();
                                        switch (str14) {
                                            case "orientation":
                                                grid.setOrientation(cLObject7.get(str14).getInt());
                                                break;
                                            case "padding":
                                                CLElement cLElement7 = cLObject7.get(str14);
                                                if (cLElement7 instanceof CLArray) {
                                                    CLArray cLArray3 = (CLArray) cLElement7;
                                                    if (cLArray3.size() > 1) {
                                                        cLArray3.getInt(0);
                                                        cLArray3.getInt(1);
                                                        if (cLArray3.size() > 2) {
                                                            cLArray3.getInt(2);
                                                            try {
                                                                try {
                                                                    ((CLArray) cLElement7).getInt(3);
                                                                    break;
                                                                } catch (ArrayIndexOutOfBoundsException unused) {
                                                                }
                                                            } catch (ArrayIndexOutOfBoundsException unused2) {
                                                            }
                                                        }
                                                    } else {
                                                        cLElement7.getInt();
                                                    }
                                                } else {
                                                    cLElement7.getInt();
                                                }
                                                grid.setPaddingStart(Math.round(state.a.a()));
                                                grid.setPaddingTop(Math.round(state.a.a()));
                                                grid.setPaddingEnd(Math.round(state.a.a()));
                                                grid.setPaddingBottom(Math.round(state.a.a()));
                                                break;
                                            case "contains":
                                                CLArray arrayOrNull = cLObject7.getArrayOrNull(str14);
                                                if (arrayOrNull != null) {
                                                    for (int i19 = 0; i19 < arrayOrNull.size(); i19++) {
                                                        grid.add(state.constraints(arrayOrNull.get(i19).content()));
                                                    }
                                                }
                                                break;
                                            case "hGap":
                                                cLObject7.get(str14).getFloat();
                                                grid.setHorizontalGaps(state.a.a());
                                                break;
                                            case "rows":
                                                int i20 = cLObject7.get(str14).getInt();
                                                if (i20 > 0) {
                                                    grid.setRowsSet(i20);
                                                }
                                                break;
                                            case "vGap":
                                                cLObject7.get(str14).getFloat();
                                                grid.setVerticalGaps(state.a.a());
                                                break;
                                            case "flags":
                                                try {
                                                    CLElement cLElement8 = cLObject7.get(str14);
                                                    if (cLElement8 instanceof CLNumber) {
                                                        i3 = cLElement8.getInt();
                                                        strContent = "";
                                                    } else {
                                                        strContent = cLElement8.content();
                                                        i3 = 0;
                                                    }
                                                } catch (Exception e) {
                                                    System.err.println("Error parsing grid flags " + e);
                                                    strContent = "";
                                                }
                                                if (strContent == null || strContent.isEmpty()) {
                                                    grid.setFlags(i3);
                                                } else {
                                                    grid.setFlags(strContent);
                                                }
                                                break;
                                            case "skips":
                                                String strContent5 = cLObject7.get(str14).content();
                                                if (strContent5 != null && strContent5.contains(":")) {
                                                    grid.setSkips(strContent5);
                                                }
                                                break;
                                            case "spans":
                                                String strContent6 = cLObject7.get(str14).content();
                                                if (strContent6 != null && strContent6.contains(":")) {
                                                    grid.setSpans(strContent6);
                                                }
                                                break;
                                            case "rowWeights":
                                                String strContent7 = cLObject7.get(str14).content();
                                                if (strContent7 != null && strContent7.contains(",")) {
                                                    grid.setRowWeights(strContent7);
                                                }
                                                break;
                                            case "columns":
                                                int i21 = cLObject7.get(str14).getInt();
                                                if (i21 > 0) {
                                                    grid.setColumnsSet(i21);
                                                }
                                                break;
                                            case "columnWeights":
                                                String strContent8 = cLObject7.get(str14).content();
                                                if (strContent8 != null && strContent8.contains(",")) {
                                                    grid.setColumnWeights(strContent8);
                                                }
                                                break;
                                            default:
                                                a(cLObject7, state.constraints(str6), layoutVariables, state, str14);
                                                break;
                                        }
                                        i17 = i18;
                                    }
                                    break;
                                case 2:
                                case 3:
                                    Object obj5 = "end";
                                    ChainReference chainReferenceHorizontalChain = str12.charAt(0) == 'h' ? state.horizontalChain() : state.verticalChain();
                                    chainReferenceHorizontalChain.setKey(str6);
                                    ArrayList<String> arrayListNames6 = cLObject7.names();
                                    int size7 = arrayListNames6.size();
                                    int i22 = 0;
                                    while (i22 < size7) {
                                        String str15 = arrayListNames6.get(i22);
                                        i22++;
                                        String str16 = str15;
                                        str16.getClass();
                                        switch (str16.hashCode()) {
                                            case -1383228885:
                                                arrayList2 = arrayListNames6;
                                                if (str16.equals("bottom")) {
                                                    b3 = 0;
                                                } else {
                                                    b3 = -1;
                                                }
                                                break;
                                            case -567445985:
                                                arrayList2 = arrayListNames6;
                                                if (str16.equals("contains")) {
                                                    b3 = 1;
                                                } else {
                                                    b3 = -1;
                                                }
                                                break;
                                            case 100571:
                                                arrayList2 = arrayListNames6;
                                                if (str16.equals(obj5)) {
                                                    b3 = 2;
                                                } else {
                                                    b3 = -1;
                                                }
                                                break;
                                            case 115029:
                                                arrayList2 = arrayListNames6;
                                                if (str16.equals("top")) {
                                                    b3 = 3;
                                                } else {
                                                    b3 = -1;
                                                }
                                                break;
                                            case 3317767:
                                                arrayList2 = arrayListNames6;
                                                if (str16.equals("left")) {
                                                    b3 = 4;
                                                } else {
                                                    b3 = -1;
                                                }
                                                break;
                                            case 108511772:
                                                arrayList2 = arrayListNames6;
                                                if (str16.equals("right")) {
                                                    b3 = 5;
                                                } else {
                                                    b3 = -1;
                                                }
                                                break;
                                            case 109757538:
                                                arrayList2 = arrayListNames6;
                                                if (str16.equals("start")) {
                                                    b3 = 6;
                                                } else {
                                                    b3 = -1;
                                                }
                                                break;
                                            case 109780401:
                                                arrayList2 = arrayListNames6;
                                                if (str16.equals("style")) {
                                                    b3 = 7;
                                                } else {
                                                    b3 = -1;
                                                }
                                                break;
                                            default:
                                                arrayList2 = arrayListNames6;
                                                b3 = -1;
                                                break;
                                        }
                                        switch (b3) {
                                            case 0:
                                            case 2:
                                            case 3:
                                            case 4:
                                            case 5:
                                            case 6:
                                                chainReference = chainReferenceHorizontalChain;
                                                obj = obj5;
                                                d(cLObject7, chainReference, layoutVariables, state, str16);
                                                chainReferenceHorizontalChain = chainReference;
                                                arrayListNames6 = arrayList2;
                                                obj5 = obj;
                                                break;
                                            case 1:
                                                obj = obj5;
                                                CLElement cLElement9 = cLObject7.get(str16);
                                                if (cLElement9 instanceof CLArray) {
                                                    CLArray cLArray4 = (CLArray) cLElement9;
                                                    if (cLArray4.size() >= 1) {
                                                        int i23 = 0;
                                                        while (i23 < cLArray4.size()) {
                                                            CLElement cLElement10 = cLArray4.get(i23);
                                                            ChainReference chainReference3 = chainReferenceHorizontalChain;
                                                            if (cLElement10 instanceof CLArray) {
                                                                CLArray cLArray5 = (CLArray) cLElement10;
                                                                if (cLArray5.size() > 0) {
                                                                    String strContent9 = cLArray5.get(0).content();
                                                                    int size8 = cLArray5.size();
                                                                    if (size8 != 2) {
                                                                        if (size8 != 3) {
                                                                            if (size8 == 4) {
                                                                                float f7 = cLArray5.getFloat(1);
                                                                                cLArray5.getFloat(2);
                                                                                float fA9 = state.a.a();
                                                                                cLArray5.getFloat(3);
                                                                                fA = fA9;
                                                                                fA2 = state.a.a();
                                                                                f = f7;
                                                                                f2 = Float.NaN;
                                                                            } else if (size8 != 6) {
                                                                                f = Float.NaN;
                                                                                fA = Float.NaN;
                                                                                fA2 = Float.NaN;
                                                                                f2 = Float.NaN;
                                                                            } else {
                                                                                float f8 = cLArray5.getFloat(1);
                                                                                cLArray5.getFloat(2);
                                                                                float fA10 = state.a.a();
                                                                                cLArray5.getFloat(3);
                                                                                float fA11 = state.a.a();
                                                                                cLArray5.getFloat(4);
                                                                                float fA12 = state.a.a();
                                                                                cLArray5.getFloat(5);
                                                                                fA2 = fA11;
                                                                                fA3 = state.a.a();
                                                                                f2 = fA12;
                                                                                fA = fA10;
                                                                                f = f8;
                                                                            }
                                                                            fA3 = f2;
                                                                        } else {
                                                                            float f9 = cLArray5.getFloat(1);
                                                                            cLArray5.getFloat(2);
                                                                            fA = state.a.a();
                                                                            fA2 = fA;
                                                                            f = f9;
                                                                            f2 = Float.NaN;
                                                                        }
                                                                        chainReference3.addChainElement(strContent9, f, fA, fA2, f2, fA3);
                                                                    } else {
                                                                        f = cLArray5.getFloat(1);
                                                                        fA = Float.NaN;
                                                                        fA2 = Float.NaN;
                                                                        f2 = Float.NaN;
                                                                    }
                                                                    fA3 = f2;
                                                                    chainReference3.addChainElement(strContent9, f, fA, fA2, f2, fA3);
                                                                }
                                                                chainReference2 = chainReference3;
                                                                i4 = i23;
                                                            } else {
                                                                int i24 = i23;
                                                                cLArray4 = cLArray4;
                                                                chainReference2 = chainReference3;
                                                                i4 = i24;
                                                                chainReference2.add(cLElement10.content());
                                                            }
                                                            ChainReference chainReference4 = chainReference2;
                                                            i23 = i4 + 1;
                                                            chainReferenceHorizontalChain = chainReference4;
                                                            cLArray4 = cLArray4;
                                                        }
                                                        chainReference = chainReferenceHorizontalChain;
                                                        chainReferenceHorizontalChain = chainReference;
                                                        arrayListNames6 = arrayList2;
                                                        obj5 = obj;
                                                        break;
                                                    }
                                                }
                                                PrintStream printStream = System.err;
                                                StringBuilder sbU = b2.u(str6, " contains should be an array \"");
                                                sbU.append(cLElement9.content());
                                                sbU.append("\"");
                                                printStream.println(sbU.toString());
                                                break;
                                            case 7:
                                                CLElement cLElement11 = cLObject7.get(str16);
                                                if (cLElement11 instanceof CLArray) {
                                                    CLArray cLArray6 = (CLArray) cLElement11;
                                                    obj = obj5;
                                                    if (cLArray6.size() > 1) {
                                                        strContent2 = cLArray6.getString(0);
                                                        chainReferenceHorizontalChain.c(cLArray6.getFloat(1));
                                                    }
                                                    str2 = strContent2;
                                                    str2.getClass();
                                                    if (!str2.equals("packed")) {
                                                        chainReferenceHorizontalChain.style(State.Chain.PACKED);
                                                    } else if (str2.equals("spread_inside")) {
                                                        chainReferenceHorizontalChain.style(State.Chain.SPREAD_INSIDE);
                                                    } else {
                                                        chainReferenceHorizontalChain.style(State.Chain.SPREAD);
                                                    }
                                                    chainReference = chainReferenceHorizontalChain;
                                                    chainReferenceHorizontalChain = chainReference;
                                                    arrayListNames6 = arrayList2;
                                                    obj5 = obj;
                                                } else {
                                                    obj = obj5;
                                                }
                                                strContent2 = cLElement11.content();
                                                str2 = strContent2;
                                                str2.getClass();
                                                if (!str2.equals("packed")) {
                                                    chainReferenceHorizontalChain.style(State.Chain.PACKED);
                                                } else if (str2.equals("spread_inside")) {
                                                    chainReferenceHorizontalChain.style(State.Chain.SPREAD);
                                                } else {
                                                    chainReferenceHorizontalChain.style(State.Chain.SPREAD_INSIDE);
                                                }
                                                chainReference = chainReferenceHorizontalChain;
                                                chainReferenceHorizontalChain = chainReference;
                                                arrayListNames6 = arrayList2;
                                                obj5 = obj;
                                                break;
                                            default:
                                                chainReference = chainReferenceHorizontalChain;
                                                obj = obj5;
                                                chainReferenceHorizontalChain = chainReference;
                                                arrayListNames6 = arrayList2;
                                                obj5 = obj;
                                                break;
                                        }
                                    }
                                    break;
                                case 4:
                                    boolean zIsRtl = state.isRtl();
                                    BarrierReference barrierReferenceBarrier = state.barrier(str6, State.Direction.END);
                                    ArrayList<String> arrayListNames7 = cLObject7.names();
                                    if (arrayListNames7 != null) {
                                        int size9 = arrayListNames7.size();
                                        int i25 = 0;
                                        while (i25 < size9) {
                                            String str17 = arrayListNames7.get(i25);
                                            i25++;
                                            String str18 = str17;
                                            str18.getClass();
                                            switch (str18) {
                                                case "margin":
                                                    z = zIsRtl;
                                                    arrayList3 = arrayListNames7;
                                                    if (!Float.isNaN(cLObject7.getFloatOrNaN(str18))) {
                                                        barrierReferenceBarrier.margin(Float.valueOf(state.a.a()));
                                                        break;
                                                    } else {
                                                        break;
                                                    }
                                                    break;
                                                case "direction":
                                                    z = zIsRtl;
                                                    arrayList3 = arrayListNames7;
                                                    String string5 = cLObject7.getString(str18);
                                                    string5.getClass();
                                                    switch (string5) {
                                                        case "bottom":
                                                            barrierReferenceBarrier.setBarrierDirection(State.Direction.BOTTOM);
                                                            break;
                                                        case "end":
                                                            if (!z) {
                                                                barrierReferenceBarrier.setBarrierDirection(State.Direction.RIGHT);
                                                                break;
                                                            } else {
                                                                barrierReferenceBarrier.setBarrierDirection(State.Direction.LEFT);
                                                                break;
                                                            }
                                                            break;
                                                        case "top":
                                                            barrierReferenceBarrier.setBarrierDirection(State.Direction.TOP);
                                                            break;
                                                        case "left":
                                                            barrierReferenceBarrier.setBarrierDirection(State.Direction.LEFT);
                                                            break;
                                                        case "right":
                                                            barrierReferenceBarrier.setBarrierDirection(State.Direction.RIGHT);
                                                            break;
                                                        case "start":
                                                            if (!z) {
                                                                barrierReferenceBarrier.setBarrierDirection(State.Direction.LEFT);
                                                                break;
                                                            } else {
                                                                barrierReferenceBarrier.setBarrierDirection(State.Direction.RIGHT);
                                                                break;
                                                            }
                                                            break;
                                                    }
                                                    break;
                                                case "contains":
                                                    CLArray arrayOrNull2 = cLObject7.getArrayOrNull(str18);
                                                    if (arrayOrNull2 != null) {
                                                        int i26 = 0;
                                                        while (i26 < arrayOrNull2.size()) {
                                                            barrierReferenceBarrier.add(state.constraints(arrayOrNull2.get(i26).content()));
                                                            i26++;
                                                            arrayListNames7 = arrayListNames7;
                                                            zIsRtl = zIsRtl;
                                                        }
                                                        break;
                                                    }
                                                default:
                                                    z = zIsRtl;
                                                    arrayList3 = arrayListNames7;
                                                    break;
                                            }
                                            arrayListNames7 = arrayList3;
                                            zIsRtl = z;
                                        }
                                    }
                                    break;
                                case 7:
                                case 8:
                                    Float fValueOf5 = Float.valueOf(0.5f);
                                    FlowReference flow = state.getFlow(str6, str12.charAt(0) == 'v');
                                    ArrayList<String> arrayListNames8 = cLObject7.names();
                                    Object obj6 = "start";
                                    int size10 = arrayListNames8.size();
                                    Object obj7 = "end";
                                    int i27 = 0;
                                    while (i27 < size10) {
                                        String str19 = arrayListNames8.get(i27);
                                        i27++;
                                        ArrayList<String> arrayList8 = arrayListNames8;
                                        String str20 = str19;
                                        str20.getClass();
                                        switch (str20.hashCode()) {
                                            case -1254185091:
                                                i5 = size10;
                                                if (str20.equals("hAlign")) {
                                                    b4 = 0;
                                                } else {
                                                    b4 = -1;
                                                }
                                                break;
                                            case -1237307863:
                                                i5 = size10;
                                                if (str20.equals("hStyle")) {
                                                    b4 = 1;
                                                } else {
                                                    b4 = -1;
                                                }
                                                break;
                                            case -1198076529:
                                                i5 = size10;
                                                if (str20.equals("hFlowBias")) {
                                                    b4 = 2;
                                                } else {
                                                    b4 = -1;
                                                }
                                                break;
                                            case -853376977:
                                                i5 = size10;
                                                if (str20.equals("vAlign")) {
                                                    b4 = 3;
                                                } else {
                                                    b4 = -1;
                                                }
                                                break;
                                            case -836499749:
                                                i5 = size10;
                                                if (str20.equals("vStyle")) {
                                                    b4 = 4;
                                                } else {
                                                    b4 = -1;
                                                }
                                                break;
                                            case -806339567:
                                                i5 = size10;
                                                if (str20.equals("padding")) {
                                                    b4 = 5;
                                                } else {
                                                    b4 = -1;
                                                }
                                                break;
                                            case -732635235:
                                                i5 = size10;
                                                if (str20.equals("vFlowBias")) {
                                                    b4 = 6;
                                                } else {
                                                    b4 = -1;
                                                }
                                                break;
                                            case -567445985:
                                                i5 = size10;
                                                if (str20.equals("contains")) {
                                                    b4 = 7;
                                                } else {
                                                    b4 = -1;
                                                }
                                                break;
                                            case -488900360:
                                                i5 = size10;
                                                if (str20.equals("maxElement")) {
                                                    b4 = 8;
                                                } else {
                                                    b4 = -1;
                                                }
                                                break;
                                            case 3169614:
                                                i5 = size10;
                                                if (str20.equals("hGap")) {
                                                    b4 = 9;
                                                } else {
                                                    b4 = -1;
                                                }
                                                break;
                                            case 3575610:
                                                i5 = size10;
                                                if (str20.equals(str)) {
                                                    b4 = 10;
                                                } else {
                                                    b4 = -1;
                                                }
                                                break;
                                            case 3586688:
                                                i5 = size10;
                                                if (str20.equals("vGap")) {
                                                    b4 = 11;
                                                } else {
                                                    b4 = -1;
                                                }
                                                break;
                                            case 3657802:
                                                i5 = size10;
                                                if (str20.equals("wrap")) {
                                                    b4 = 12;
                                                } else {
                                                    b4 = -1;
                                                }
                                                break;
                                            default:
                                                i5 = size10;
                                                b4 = -1;
                                                break;
                                        }
                                        switch (b4) {
                                            case 0:
                                                str = str;
                                                str3 = str13;
                                                String strContent10 = cLObject7.get(str20).content();
                                                strContent10.getClass();
                                                obj2 = obj7;
                                                if (strContent10.equals(obj2)) {
                                                    obj3 = obj6;
                                                    flow.setHorizontalAlign(1);
                                                } else {
                                                    obj3 = obj6;
                                                    if (strContent10.equals(obj3)) {
                                                        flow.setHorizontalAlign(0);
                                                    } else {
                                                        flow.setHorizontalAlign(2);
                                                    }
                                                }
                                                obj7 = obj2;
                                                obj6 = obj3;
                                                size10 = i5;
                                                arrayListNames8 = arrayList8;
                                                str = str;
                                                str13 = str3;
                                                break;
                                            case 1:
                                                str = str;
                                                str3 = str13;
                                                CLElement cLElement12 = cLObject7.get(str20);
                                                if (cLElement12 instanceof CLArray) {
                                                    CLArray cLArray7 = (CLArray) cLElement12;
                                                    if (cLArray7.size() > 1) {
                                                        String string6 = cLArray7.getString(0);
                                                        strContent3 = cLArray7.getString(1);
                                                        string = cLArray7.size() > 2 ? cLArray7.getString(2) : "";
                                                        str4 = string6;
                                                    } else {
                                                        strContent3 = cLElement12.content();
                                                        str4 = "";
                                                        string = str4;
                                                    }
                                                } else {
                                                    strContent3 = cLElement12.content();
                                                    str4 = "";
                                                    string = str4;
                                                }
                                                if (!strContent3.equals("")) {
                                                    flow.setHorizontalStyle(State.Chain.getValueByString(strContent3));
                                                }
                                                if (!str4.equals("")) {
                                                    flow.setFirstHorizontalStyle(State.Chain.getValueByString(str4));
                                                }
                                                if (!string.equals("")) {
                                                    flow.setLastHorizontalStyle(State.Chain.getValueByString(string));
                                                }
                                                obj3 = obj6;
                                                obj2 = obj7;
                                                obj7 = obj2;
                                                obj6 = obj3;
                                                size10 = i5;
                                                arrayListNames8 = arrayList8;
                                                str = str;
                                                str13 = str3;
                                                break;
                                            case 2:
                                                str = str;
                                                str3 = str13;
                                                CLElement cLElement13 = cLObject7.get(str20);
                                                if (cLElement13 instanceof CLArray) {
                                                    CLArray cLArray8 = (CLArray) cLElement13;
                                                    if (cLArray8.size() > 1) {
                                                        Float fValueOf6 = Float.valueOf(cLArray8.getFloat(0));
                                                        fValueOf = Float.valueOf(cLArray8.getFloat(1));
                                                        fValueOf2 = cLArray8.size() > 2 ? Float.valueOf(cLArray8.getFloat(2)) : fValueOf5;
                                                        f3 = fValueOf6;
                                                    } else {
                                                        fValueOf = Float.valueOf(cLElement13.getFloat());
                                                        f3 = fValueOf5;
                                                        fValueOf2 = f3;
                                                    }
                                                } else {
                                                    fValueOf = Float.valueOf(cLElement13.getFloat());
                                                    f3 = fValueOf5;
                                                    fValueOf2 = f3;
                                                }
                                                flow.horizontalBias(fValueOf.floatValue());
                                                if (f3.floatValue() != 0.5f) {
                                                    flow.setFirstHorizontalBias(f3.floatValue());
                                                }
                                                if (fValueOf2.floatValue() != 0.5f) {
                                                    flow.setLastHorizontalBias(fValueOf2.floatValue());
                                                }
                                                obj3 = obj6;
                                                obj2 = obj7;
                                                obj7 = obj2;
                                                obj6 = obj3;
                                                size10 = i5;
                                                arrayListNames8 = arrayList8;
                                                str = str;
                                                str13 = str3;
                                                break;
                                            case 3:
                                                str = str;
                                                str3 = str13;
                                                String strContent11 = cLObject7.get(str20).content();
                                                strContent11.getClass();
                                                switch (strContent11) {
                                                    case "baseline":
                                                        flow.setVerticalAlign(3);
                                                        break;
                                                    case "bottom":
                                                        flow.setVerticalAlign(1);
                                                        break;
                                                    case "top":
                                                        flow.setVerticalAlign(0);
                                                        break;
                                                    default:
                                                        flow.setVerticalAlign(2);
                                                        break;
                                                }
                                                obj3 = obj6;
                                                obj2 = obj7;
                                                obj7 = obj2;
                                                obj6 = obj3;
                                                size10 = i5;
                                                arrayListNames8 = arrayList8;
                                                str = str;
                                                str13 = str3;
                                                break;
                                            case 4:
                                                str = str;
                                                str3 = str13;
                                                CLElement cLElement14 = cLObject7.get(str20);
                                                if (cLElement14 instanceof CLArray) {
                                                    CLArray cLArray9 = (CLArray) cLElement14;
                                                    if (cLArray9.size() > 1) {
                                                        String string7 = cLArray9.getString(0);
                                                        strContent4 = cLArray9.getString(1);
                                                        string2 = cLArray9.size() > 2 ? cLArray9.getString(2) : "";
                                                        str5 = string7;
                                                    } else {
                                                        strContent4 = cLElement14.content();
                                                        str5 = "";
                                                        string2 = str5;
                                                    }
                                                } else {
                                                    strContent4 = cLElement14.content();
                                                    str5 = "";
                                                    string2 = str5;
                                                }
                                                if (!strContent4.equals("")) {
                                                    flow.setVerticalStyle(State.Chain.getValueByString(strContent4));
                                                }
                                                if (!str5.equals("")) {
                                                    flow.setFirstVerticalStyle(State.Chain.getValueByString(str5));
                                                }
                                                if (!string2.equals("")) {
                                                    flow.setLastVerticalStyle(State.Chain.getValueByString(string2));
                                                }
                                                obj3 = obj6;
                                                obj2 = obj7;
                                                obj7 = obj2;
                                                obj6 = obj3;
                                                size10 = i5;
                                                arrayListNames8 = arrayList8;
                                                str = str;
                                                str13 = str3;
                                                break;
                                            case 5:
                                                str = str;
                                                str3 = str13;
                                                CLElement cLElement15 = cLObject7.get(str20);
                                                if (cLElement15 instanceof CLArray) {
                                                    CLArray cLArray10 = (CLArray) cLElement15;
                                                    if (cLArray10.size() > 1) {
                                                        cLArray10.getInt(0);
                                                        cLArray10.getInt(1);
                                                        if (cLArray10.size() > 2) {
                                                            cLArray10.getInt(2);
                                                            try {
                                                                ((CLArray) cLElement15).getInt(3);
                                                                break;
                                                            } catch (ArrayIndexOutOfBoundsException unused3) {
                                                            }
                                                        }
                                                    } else {
                                                        cLElement15.getInt();
                                                    }
                                                } else {
                                                    cLElement15.getInt();
                                                }
                                                flow.setPaddingLeft(Math.round(state.a.a()));
                                                flow.setPaddingTop(Math.round(state.a.a()));
                                                flow.setPaddingRight(Math.round(state.a.a()));
                                                flow.setPaddingBottom(Math.round(state.a.a()));
                                                obj3 = obj6;
                                                obj2 = obj7;
                                                obj7 = obj2;
                                                obj6 = obj3;
                                                size10 = i5;
                                                arrayListNames8 = arrayList8;
                                                str = str;
                                                str13 = str3;
                                                break;
                                            case 6:
                                                str = str;
                                                str3 = str13;
                                                CLElement cLElement16 = cLObject7.get(str20);
                                                if (cLElement16 instanceof CLArray) {
                                                    CLArray cLArray11 = (CLArray) cLElement16;
                                                    if (cLArray11.size() > 1) {
                                                        Float fValueOf7 = Float.valueOf(cLArray11.getFloat(0));
                                                        fValueOf3 = Float.valueOf(cLArray11.getFloat(1));
                                                        fValueOf4 = cLArray11.size() > 2 ? Float.valueOf(cLArray11.getFloat(2)) : fValueOf5;
                                                        f4 = fValueOf7;
                                                    } else {
                                                        fValueOf3 = Float.valueOf(cLElement16.getFloat());
                                                        f4 = fValueOf5;
                                                        fValueOf4 = f4;
                                                    }
                                                } else {
                                                    fValueOf3 = Float.valueOf(cLElement16.getFloat());
                                                    f4 = fValueOf5;
                                                    fValueOf4 = f4;
                                                }
                                                try {
                                                    flow.verticalBias(fValueOf3.floatValue());
                                                    if (f4.floatValue() != 0.5f) {
                                                        flow.setFirstVerticalBias(f4.floatValue());
                                                    }
                                                    if (fValueOf4.floatValue() != 0.5f) {
                                                        flow.setLastVerticalBias(fValueOf4.floatValue());
                                                    }
                                                } catch (NumberFormatException unused4) {
                                                }
                                                obj3 = obj6;
                                                obj2 = obj7;
                                                obj7 = obj2;
                                                obj6 = obj3;
                                                size10 = i5;
                                                arrayListNames8 = arrayList8;
                                                str = str;
                                                str13 = str3;
                                                break;
                                            case 7:
                                                CLElement cLElement17 = cLObject7.get(str20);
                                                if (cLElement17 instanceof CLArray) {
                                                    CLArray cLArray12 = (CLArray) cLElement17;
                                                    if (cLArray12.size() >= 1) {
                                                        int i28 = 0;
                                                        while (i28 < cLArray12.size()) {
                                                            CLElement cLElement18 = cLArray12.get(i28);
                                                            int i29 = i28;
                                                            if (cLElement18 instanceof CLArray) {
                                                                CLArray cLArray13 = (CLArray) cLElement18;
                                                                if (cLArray13.size() > 0) {
                                                                    String strContent12 = cLArray13.get(0).content();
                                                                    int size11 = cLArray13.size();
                                                                    if (size11 != 2) {
                                                                        if (size11 == 3) {
                                                                            float f10 = cLArray13.getFloat(1);
                                                                            cLArray13.getFloat(2);
                                                                            fA4 = state.a.a();
                                                                            f5 = f10;
                                                                        } else if (size11 != 4) {
                                                                            fA4 = Float.NaN;
                                                                            f5 = Float.NaN;
                                                                            f6 = Float.NaN;
                                                                        } else {
                                                                            float f11 = cLArray13.getFloat(1);
                                                                            cLArray13.getFloat(2);
                                                                            float fA13 = state.a.a();
                                                                            cLArray13.getFloat(3);
                                                                            fA4 = state.a.a();
                                                                            f5 = f11;
                                                                            f6 = fA13;
                                                                        }
                                                                        flow.addFlowElement(strContent12, f5, f6, fA4);
                                                                    } else {
                                                                        f5 = cLArray13.getFloat(1);
                                                                        fA4 = Float.NaN;
                                                                    }
                                                                    f6 = fA4;
                                                                    flow.addFlowElement(strContent12, f5, f6, fA4);
                                                                }
                                                            } else {
                                                                flow.add(cLElement18.content());
                                                            }
                                                            i28 = i29 + 1;
                                                            cLArray12 = cLArray12;
                                                            str13 = str13;
                                                        }
                                                        str3 = str13;
                                                        obj3 = obj6;
                                                        obj2 = obj7;
                                                        obj7 = obj2;
                                                        obj6 = obj3;
                                                        size10 = i5;
                                                        arrayListNames8 = arrayList8;
                                                        str = str;
                                                        str13 = str3;
                                                        break;
                                                    }
                                                }
                                                PrintStream printStream2 = System.err;
                                                StringBuilder sbU2 = b2.u(str6, " contains should be an array \"");
                                                sbU2.append(cLElement17.content());
                                                sbU2.append("\"");
                                                printStream2.println(sbU2.toString());
                                                break;
                                            case 8:
                                                flow.setMaxElementsWrap(cLObject7.get(str20).getInt());
                                                str3 = str13;
                                                obj3 = obj6;
                                                obj2 = obj7;
                                                obj7 = obj2;
                                                obj6 = obj3;
                                                size10 = i5;
                                                arrayListNames8 = arrayList8;
                                                str = str;
                                                str13 = str3;
                                                break;
                                            case 9:
                                                flow.setHorizontalGap(cLObject7.get(str20).getInt());
                                                str3 = str13;
                                                obj3 = obj6;
                                                obj2 = obj7;
                                                obj7 = obj2;
                                                obj6 = obj3;
                                                size10 = i5;
                                                arrayListNames8 = arrayList8;
                                                str = str;
                                                str13 = str3;
                                                break;
                                            case 10:
                                                if (cLObject7.get(str20).content().equals(str13)) {
                                                    flow.setOrientation(0);
                                                } else {
                                                    flow.setOrientation(1);
                                                }
                                                str3 = str13;
                                                obj3 = obj6;
                                                obj2 = obj7;
                                                obj7 = obj2;
                                                obj6 = obj3;
                                                size10 = i5;
                                                arrayListNames8 = arrayList8;
                                                str = str;
                                                str13 = str3;
                                                break;
                                            case 11:
                                                flow.setVerticalGap(cLObject7.get(str20).getInt());
                                                str3 = str13;
                                                obj3 = obj6;
                                                obj2 = obj7;
                                                obj7 = obj2;
                                                obj6 = obj3;
                                                size10 = i5;
                                                arrayListNames8 = arrayList8;
                                                str = str;
                                                str13 = str3;
                                                break;
                                            case 12:
                                                flow.setWrapMode(State.Wrap.getValueByString(cLObject7.get(str20).content()));
                                                str3 = str13;
                                                obj3 = obj6;
                                                obj2 = obj7;
                                                obj7 = obj2;
                                                obj6 = obj3;
                                                size10 = i5;
                                                arrayListNames8 = arrayList8;
                                                str = str;
                                                str13 = str3;
                                                break;
                                            default:
                                                a(cLObject7, state.constraints(str6), layoutVariables, state, str20);
                                                str3 = str13;
                                                obj3 = obj6;
                                                obj2 = obj7;
                                                obj7 = obj2;
                                                obj6 = obj3;
                                                size10 = i5;
                                                arrayListNames8 = arrayList8;
                                                str = str;
                                                str13 = str3;
                                                break;
                                        }
                                    }
                                    break;
                                case 9:
                                    h(0, state, str6, cLObject7);
                                    break;
                            }
                        }
                    }
                    break;
            }
            arrayListNames3 = arrayList;
            size = i;
        }
    }

    public static void parseJSON(String str, State state, LayoutVariables layoutVariables) {
        try {
            populateState(CLParser.parse(str), state, layoutVariables);
        } catch (CLParsingException e) {
            System.err.println("Error parsing JSON " + e);
        }
    }
}
