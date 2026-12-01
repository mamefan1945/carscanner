package androidx.constraintlayout.core.state;

import androidx.constraintlayout.core.motion.CustomAttribute;
import androidx.constraintlayout.core.motion.CustomVariable;
import androidx.constraintlayout.core.motion.utils.TypedBundle;
import androidx.constraintlayout.core.motion.utils.TypedValues;
import androidx.constraintlayout.core.parser.CLElement;
import androidx.constraintlayout.core.parser.CLKey;
import androidx.constraintlayout.core.parser.CLNumber;
import androidx.constraintlayout.core.parser.CLObject;
import androidx.constraintlayout.core.widgets.ConstraintAnchor;
import androidx.constraintlayout.core.widgets.ConstraintWidget;
import defpackage.b2;
import defpackage.qf;
import defpackage.u42;
import java.util.HashMap;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class WidgetFrame {
    public static float phone_orientation = Float.NaN;
    public final HashMap a;
    public float alpha;
    public TypedBundle b;
    public int bottom;
    public float interpolatedPos;
    public int left;
    public String name;
    public float pivotX;
    public float pivotY;
    public int right;
    public float rotationX;
    public float rotationY;
    public float rotationZ;
    public float scaleX;
    public float scaleY;
    public int top;
    public float translationX;
    public float translationY;
    public float translationZ;
    public int visibility;
    public ConstraintWidget widget;

    public WidgetFrame(WidgetFrame widgetFrame) {
        this.widget = null;
        this.left = 0;
        this.top = 0;
        this.right = 0;
        this.bottom = 0;
        this.pivotX = Float.NaN;
        this.pivotY = Float.NaN;
        this.rotationX = Float.NaN;
        this.rotationY = Float.NaN;
        this.rotationZ = Float.NaN;
        this.translationX = Float.NaN;
        this.translationY = Float.NaN;
        this.translationZ = Float.NaN;
        this.scaleX = Float.NaN;
        this.scaleY = Float.NaN;
        this.alpha = Float.NaN;
        this.interpolatedPos = Float.NaN;
        this.visibility = 0;
        this.a = new HashMap();
        this.name = null;
        this.widget = widgetFrame.widget;
        this.left = widgetFrame.left;
        this.top = widgetFrame.top;
        this.right = widgetFrame.right;
        this.bottom = widgetFrame.bottom;
        updateAttributes(widgetFrame);
    }

    public static void a(StringBuilder sb, String str, float f) {
        if (Float.isNaN(f)) {
            return;
        }
        sb.append(str);
        sb.append(": ");
        sb.append(f);
        sb.append(",\n");
    }

    public static void b(StringBuilder sb, String str, int i) {
        sb.append(str);
        sb.append(": ");
        sb.append(i);
        sb.append(",\n");
    }

    public static void interpolate(int i, int i2, WidgetFrame widgetFrame, WidgetFrame widgetFrame2, WidgetFrame widgetFrame3, Transition transition, float f) {
        int i3;
        int i4;
        int i5;
        float f2;
        int i6;
        int i7;
        HashMap map;
        HashMap map2;
        int i8;
        int i9;
        float f3 = 100.0f * f;
        int i10 = (int) f3;
        int i11 = widgetFrame2.left;
        HashMap map3 = widgetFrame2.a;
        int i12 = widgetFrame2.top;
        int i13 = widgetFrame3.left;
        HashMap map4 = widgetFrame3.a;
        int i14 = widgetFrame3.top;
        int i15 = widgetFrame2.right - i11;
        int i16 = widgetFrame2.bottom - i12;
        int i17 = widgetFrame3.right - i13;
        int i18 = i11;
        int i19 = widgetFrame3.bottom - i14;
        float f4 = widgetFrame2.alpha;
        float f5 = widgetFrame3.alpha;
        int i20 = i13;
        if (widgetFrame2.visibility == 8) {
            i18 -= (int) (i17 / 2.0f);
            i4 = i12 - ((int) (i19 / 2.0f));
            if (Float.isNaN(f4)) {
                f4 = qf.HUE_RED;
            }
            i3 = i19;
        } else {
            i3 = i16;
            i17 = i17;
            i17 = i15;
            i4 = i12;
            i19 = i19;
        }
        if (widgetFrame3.visibility == 8) {
            i20 -= (int) (i17 / 2.0f);
            i14 -= (int) (i3 / 2.0f);
            if (Float.isNaN(f5)) {
                f5 = qf.HUE_RED;
            }
            i5 = i3;
        } else {
            i17 = i17;
            i5 = i19;
        }
        int i21 = i14;
        if (Float.isNaN(f4) && !Float.isNaN(f5)) {
            f4 = 1.0f;
        }
        if (!Float.isNaN(f4) && Float.isNaN(f5)) {
            f5 = 1.0f;
        }
        int i22 = i4;
        float f6 = widgetFrame2.visibility == 4 ? qf.HUE_RED : f4;
        HashMap map5 = map4;
        float f7 = widgetFrame3.visibility == 4 ? qf.HUE_RED : f5;
        ConstraintWidget constraintWidget = widgetFrame.widget;
        HashMap map6 = widgetFrame.a;
        if (constraintWidget == null || !transition.hasPositionKeyframes()) {
            f2 = f;
            i6 = i21;
            i7 = i22;
        } else {
            u42 u42VarFindPreviousPosition = transition.findPreviousPosition(widgetFrame.widget.stringId, i10);
            u42 u42VarFindNextPosition = transition.findNextPosition(widgetFrame.widget.stringId, i10);
            if (u42VarFindPreviousPosition == u42VarFindNextPosition) {
                u42VarFindNextPosition = null;
            }
            if (u42VarFindPreviousPosition != null) {
                i18 = (int) (u42VarFindPreviousPosition.b * i);
                int i23 = (int) (u42VarFindPreviousPosition.c * i2);
                i8 = u42VarFindPreviousPosition.a;
                i7 = i23;
            } else {
                i7 = i22;
                i8 = 0;
            }
            if (u42VarFindNextPosition != null) {
                int i24 = (int) (u42VarFindNextPosition.b * i);
                i6 = (int) (u42VarFindNextPosition.c * i2);
                i9 = u42VarFindNextPosition.a;
                i20 = i24;
            } else {
                i9 = 100;
                i6 = i21;
            }
            f2 = (f3 - i8) / (i9 - i8);
        }
        int i25 = i18;
        widgetFrame.widget = widgetFrame2.widget;
        int i26 = (int) (((i20 - i25) * f2) + i25);
        widgetFrame.left = i26;
        int i27 = (int) ((f2 * (i6 - i7)) + i7);
        widgetFrame.top = i27;
        float f8 = 1.0f - f;
        widgetFrame.right = i26 + ((int) ((i17 * f) + (i17 * f8)));
        widgetFrame.bottom = i27 + ((int) ((i5 * f) + (f8 * i3)));
        widgetFrame.pivotX = interpolate(widgetFrame2.pivotX, widgetFrame3.pivotX, 0.5f, f);
        widgetFrame.pivotY = interpolate(widgetFrame2.pivotY, widgetFrame3.pivotY, 0.5f, f);
        widgetFrame.rotationX = interpolate(widgetFrame2.rotationX, widgetFrame3.rotationX, qf.HUE_RED, f);
        widgetFrame.rotationY = interpolate(widgetFrame2.rotationY, widgetFrame3.rotationY, qf.HUE_RED, f);
        widgetFrame.rotationZ = interpolate(widgetFrame2.rotationZ, widgetFrame3.rotationZ, qf.HUE_RED, f);
        widgetFrame.scaleX = interpolate(widgetFrame2.scaleX, widgetFrame3.scaleX, 1.0f, f);
        widgetFrame.scaleY = interpolate(widgetFrame2.scaleY, widgetFrame3.scaleY, 1.0f, f);
        widgetFrame.translationX = interpolate(widgetFrame2.translationX, widgetFrame3.translationX, qf.HUE_RED, f);
        widgetFrame.translationY = interpolate(widgetFrame2.translationY, widgetFrame3.translationY, qf.HUE_RED, f);
        widgetFrame.translationZ = interpolate(widgetFrame2.translationZ, widgetFrame3.translationZ, qf.HUE_RED, f);
        widgetFrame.alpha = interpolate(f6, f7, 1.0f, f);
        Set<String> setKeySet = map5.keySet();
        map6.clear();
        for (String str : setKeySet) {
            HashMap map7 = map3;
            if (map7.containsKey(str)) {
                CustomVariable customVariable = (CustomVariable) map7.get(str);
                map = map5;
                CustomVariable customVariable2 = (CustomVariable) map.get(str);
                CustomVariable customVariable3 = new CustomVariable(customVariable);
                map2 = map6;
                map2.put(str, customVariable3);
                if (customVariable.numberOfInterpolatedValues() == 1) {
                    customVariable3.setValue(Float.valueOf(interpolate(customVariable.getValueToInterpolate(), customVariable2.getValueToInterpolate(), qf.HUE_RED, f)));
                } else {
                    int iNumberOfInterpolatedValues = customVariable.numberOfInterpolatedValues();
                    float[] fArr = new float[iNumberOfInterpolatedValues];
                    float[] fArr2 = new float[iNumberOfInterpolatedValues];
                    customVariable.getValuesToInterpolate(fArr);
                    customVariable2.getValuesToInterpolate(fArr2);
                    for (int i28 = 0; i28 < iNumberOfInterpolatedValues; i28++) {
                        fArr[i28] = interpolate(fArr[i28], fArr2[i28], qf.HUE_RED, f);
                        customVariable3.setValue(fArr);
                    }
                }
            } else {
                map = map5;
                map2 = map6;
            }
            map3 = map7;
            map5 = map;
            map6 = map2;
        }
    }

    public void addCustomColor(String str, int i) {
        setCustomAttribute(str, TypedValues.Custom.TYPE_COLOR, i);
    }

    public void addCustomFloat(String str, float f) {
        setCustomAttribute(str, TypedValues.Custom.TYPE_FLOAT, f);
    }

    public float centerX() {
        int i = this.left;
        return ((this.right - i) / 2.0f) + i;
    }

    public float centerY() {
        int i = this.top;
        return ((this.bottom - i) / 2.0f) + i;
    }

    public boolean containsCustom(String str) {
        return this.a.containsKey(str);
    }

    public CustomVariable getCustomAttribute(String str) {
        return (CustomVariable) this.a.get(str);
    }

    public Set<String> getCustomAttributeNames() {
        return this.a.keySet();
    }

    public int getCustomColor(String str) {
        HashMap map = this.a;
        if (map.containsKey(str)) {
            return ((CustomVariable) map.get(str)).getColorValue();
        }
        return -21880;
    }

    public float getCustomFloat(String str) {
        HashMap map = this.a;
        if (map.containsKey(str)) {
            return ((CustomVariable) map.get(str)).getFloatValue();
        }
        return Float.NaN;
    }

    public String getId() {
        ConstraintWidget constraintWidget = this.widget;
        return constraintWidget == null ? "unknown" : constraintWidget.stringId;
    }

    public TypedBundle getMotionProperties() {
        return this.b;
    }

    public int height() {
        return Math.max(0, this.bottom - this.top);
    }

    public boolean isDefaultTransform() {
        return Float.isNaN(this.rotationX) && Float.isNaN(this.rotationY) && Float.isNaN(this.rotationZ) && Float.isNaN(this.translationX) && Float.isNaN(this.translationY) && Float.isNaN(this.translationZ) && Float.isNaN(this.scaleX) && Float.isNaN(this.scaleY) && Float.isNaN(this.alpha);
    }

    public StringBuilder serialize(StringBuilder sb, boolean z) {
        sb.append("{\n");
        b(sb, "left", this.left);
        b(sb, "top", this.top);
        b(sb, "right", this.right);
        b(sb, "bottom", this.bottom);
        a(sb, "pivotX", this.pivotX);
        a(sb, "pivotY", this.pivotY);
        a(sb, "rotationX", this.rotationX);
        a(sb, "rotationY", this.rotationY);
        a(sb, "rotationZ", this.rotationZ);
        a(sb, "translationX", this.translationX);
        a(sb, "translationY", this.translationY);
        a(sb, "translationZ", this.translationZ);
        a(sb, "scaleX", this.scaleX);
        a(sb, "scaleY", this.scaleY);
        a(sb, "alpha", this.alpha);
        b(sb, "visibility", this.visibility);
        a(sb, "interpolatedPos", this.interpolatedPos);
        if (this.widget != null) {
            for (ConstraintAnchor.Type type : ConstraintAnchor.Type.values()) {
                ConstraintAnchor anchor = this.widget.getAnchor(type);
                if (anchor != null && anchor.mTarget != null) {
                    sb.append("Anchor");
                    sb.append(type.name());
                    sb.append(": ['");
                    String str = anchor.mTarget.getOwner().stringId;
                    if (str == null) {
                        str = "#PARENT";
                    }
                    sb.append(str);
                    sb.append("', '");
                    sb.append(anchor.mTarget.getType().name());
                    sb.append("', '");
                    sb.append(anchor.mMargin);
                    sb.append("'],\n");
                }
            }
        }
        if (z) {
            a(sb, "phone_orientation", phone_orientation);
        }
        if (z) {
            a(sb, "phone_orientation", phone_orientation);
        }
        HashMap map = this.a;
        if (map.size() != 0) {
            sb.append("custom : {\n");
            for (String str2 : map.keySet()) {
                CustomVariable customVariable = (CustomVariable) map.get(str2);
                sb.append(str2);
                sb.append(": ");
                switch (customVariable.getType()) {
                    case 900:
                        sb.append(customVariable.getIntegerValue());
                        sb.append(",\n");
                        break;
                    case TypedValues.Custom.TYPE_FLOAT /* 901 */:
                    case TypedValues.Custom.TYPE_DIMENSION /* 905 */:
                        sb.append(customVariable.getFloatValue());
                        sb.append(",\n");
                        break;
                    case TypedValues.Custom.TYPE_COLOR /* 902 */:
                        sb.append("'");
                        sb.append(CustomVariable.colorString(customVariable.getIntegerValue()));
                        sb.append("',\n");
                        break;
                    case TypedValues.Custom.TYPE_STRING /* 903 */:
                        sb.append("'");
                        sb.append(customVariable.getStringValue());
                        sb.append("',\n");
                        break;
                    case TypedValues.Custom.TYPE_BOOLEAN /* 904 */:
                        sb.append("'");
                        sb.append(customVariable.getBooleanValue());
                        sb.append("',\n");
                        break;
                }
            }
            sb.append("}\n");
        }
        sb.append("}\n");
        return sb;
    }

    public void setCustomAttribute(String str, int i, float f) {
        HashMap map = this.a;
        if (map.containsKey(str)) {
            ((CustomVariable) map.get(str)).setFloatValue(f);
        } else {
            map.put(str, new CustomVariable(str, i, f));
        }
    }

    public boolean setValue(String str, CLElement cLElement) {
        str.getClass();
        switch (str) {
            case "phone_orientation":
                phone_orientation = cLElement.getFloat();
                return true;
            case "bottom":
                this.bottom = cLElement.getInt();
                return true;
            case "custom":
                CLObject cLObject = (CLObject) cLElement;
                int size = cLObject.size();
                for (int i = 0; i < size; i++) {
                    CLElement value = ((CLKey) cLObject.get(i)).getValue();
                    String strContent = value.content();
                    if (strContent.matches("#[0-9a-fA-F]+")) {
                        setCustomAttribute(this.name, TypedValues.Custom.TYPE_COLOR, Integer.parseInt(strContent.substring(1), 16));
                    } else {
                        boolean z = value instanceof CLNumber;
                        String str2 = this.name;
                        if (z) {
                            setCustomAttribute(str2, TypedValues.Custom.TYPE_FLOAT, value.getFloat());
                        } else {
                            setCustomAttribute(str2, TypedValues.Custom.TYPE_STRING, strContent);
                        }
                    }
                }
                return true;
            case "rotationX":
                this.rotationX = cLElement.getFloat();
                return true;
            case "rotationY":
                this.rotationY = cLElement.getFloat();
                return true;
            case "rotationZ":
                this.rotationZ = cLElement.getFloat();
                return true;
            case "translationX":
                this.translationX = cLElement.getFloat();
                return true;
            case "translationY":
                this.translationY = cLElement.getFloat();
                return true;
            case "translationZ":
                this.translationZ = cLElement.getFloat();
                return true;
            case "pivotX":
                this.pivotX = cLElement.getFloat();
                return true;
            case "pivotY":
                this.pivotY = cLElement.getFloat();
                return true;
            case "scaleX":
                this.scaleX = cLElement.getFloat();
                return true;
            case "scaleY":
                this.scaleY = cLElement.getFloat();
                return true;
            case "top":
                this.top = cLElement.getInt();
                return true;
            case "left":
                this.left = cLElement.getInt();
                return true;
            case "alpha":
                this.alpha = cLElement.getFloat();
                return true;
            case "right":
                this.right = cLElement.getInt();
                return true;
            case "interpolatedPos":
                this.interpolatedPos = cLElement.getFloat();
                return true;
            default:
                return false;
        }
    }

    public WidgetFrame update() {
        ConstraintWidget constraintWidget = this.widget;
        if (constraintWidget != null) {
            this.left = constraintWidget.getLeft();
            this.top = this.widget.getTop();
            this.right = this.widget.getRight();
            this.bottom = this.widget.getBottom();
            updateAttributes(this.widget.frame);
        }
        return this;
    }

    public void updateAttributes(WidgetFrame widgetFrame) {
        if (widgetFrame == null) {
            return;
        }
        this.pivotX = widgetFrame.pivotX;
        this.pivotY = widgetFrame.pivotY;
        this.rotationX = widgetFrame.rotationX;
        this.rotationY = widgetFrame.rotationY;
        this.rotationZ = widgetFrame.rotationZ;
        this.translationX = widgetFrame.translationX;
        this.translationY = widgetFrame.translationY;
        this.translationZ = widgetFrame.translationZ;
        this.scaleX = widgetFrame.scaleX;
        this.scaleY = widgetFrame.scaleY;
        this.alpha = widgetFrame.alpha;
        this.visibility = widgetFrame.visibility;
        this.b = widgetFrame.b;
        HashMap map = this.a;
        map.clear();
        for (CustomVariable customVariable : widgetFrame.a.values()) {
            map.put(customVariable.getName(), customVariable.copy());
        }
    }

    public int width() {
        return Math.max(0, this.right - this.left);
    }

    public void setCustomAttribute(String str, int i, int i2) {
        HashMap map = this.a;
        if (map.containsKey(str)) {
            ((CustomVariable) map.get(str)).setIntValue(i2);
        } else {
            map.put(str, new CustomVariable(str, i, i2));
        }
    }

    public void setCustomAttribute(String str, int i, boolean z) {
        HashMap map = this.a;
        if (map.containsKey(str)) {
            ((CustomVariable) map.get(str)).setBooleanValue(z);
        } else {
            map.put(str, new CustomVariable(str, i, z));
        }
    }

    public void setCustomAttribute(String str, int i, String str2) {
        HashMap map = this.a;
        if (map.containsKey(str)) {
            ((CustomVariable) map.get(str)).setStringValue(str2);
        } else {
            map.put(str, new CustomVariable(str, i, str2));
        }
    }

    public WidgetFrame update(ConstraintWidget constraintWidget) {
        if (constraintWidget == null) {
            return this;
        }
        this.widget = constraintWidget;
        update();
        return this;
    }

    public void setCustomValue(CustomAttribute customAttribute, float[] fArr) {
    }

    public WidgetFrame(ConstraintWidget constraintWidget) {
        this.widget = null;
        this.left = 0;
        this.top = 0;
        this.right = 0;
        this.bottom = 0;
        this.pivotX = Float.NaN;
        this.pivotY = Float.NaN;
        this.rotationX = Float.NaN;
        this.rotationY = Float.NaN;
        this.rotationZ = Float.NaN;
        this.translationX = Float.NaN;
        this.translationY = Float.NaN;
        this.translationZ = Float.NaN;
        this.scaleX = Float.NaN;
        this.scaleY = Float.NaN;
        this.alpha = Float.NaN;
        this.interpolatedPos = Float.NaN;
        this.visibility = 0;
        this.a = new HashMap();
        this.name = null;
        this.widget = constraintWidget;
    }

    public WidgetFrame() {
        this.widget = null;
        this.left = 0;
        this.top = 0;
        this.right = 0;
        this.bottom = 0;
        this.pivotX = Float.NaN;
        this.pivotY = Float.NaN;
        this.rotationX = Float.NaN;
        this.rotationY = Float.NaN;
        this.rotationZ = Float.NaN;
        this.translationX = Float.NaN;
        this.translationY = Float.NaN;
        this.translationZ = Float.NaN;
        this.scaleX = Float.NaN;
        this.scaleY = Float.NaN;
        this.alpha = Float.NaN;
        this.interpolatedPos = Float.NaN;
        this.visibility = 0;
        this.a = new HashMap();
        this.name = null;
    }

    public StringBuilder serialize(StringBuilder sb) {
        return serialize(sb, false);
    }

    private static float interpolate(float f, float f2, float f3, float f4) {
        boolean zIsNaN = Float.isNaN(f);
        boolean zIsNaN2 = Float.isNaN(f2);
        if (zIsNaN && zIsNaN2) {
            return Float.NaN;
        }
        if (zIsNaN) {
            f = f3;
        }
        if (zIsNaN2) {
            f2 = f3;
        }
        return b2.g(f2, f, f4, f);
    }
}
