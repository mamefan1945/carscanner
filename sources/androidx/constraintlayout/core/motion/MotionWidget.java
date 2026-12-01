package androidx.constraintlayout.core.motion;

import androidx.constraintlayout.core.motion.utils.TypedValues;
import androidx.constraintlayout.core.state.WidgetFrame;
import androidx.constraintlayout.core.widgets.ConstraintWidget;
import defpackage.b2;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class MotionWidget implements TypedValues {
    public static final int FILL_PARENT = -1;
    public static final int GONE_UNSET = Integer.MIN_VALUE;
    public static final int INVISIBLE = 0;
    public static final int MATCH_CONSTRAINT = 0;
    public static final int MATCH_CONSTRAINT_WRAP = 1;
    public static final int MATCH_PARENT = -1;
    public static final int PARENT_ID = 0;
    public static final int ROTATE_LEFT_OF_PORTRATE = 4;
    public static final int ROTATE_NONE = 0;
    public static final int ROTATE_PORTRATE_OF_LEFT = 2;
    public static final int ROTATE_PORTRATE_OF_RIGHT = 1;
    public static final int ROTATE_RIGHT_OF_PORTRATE = 3;
    public static final int UNSET = -1;
    public static final int VISIBILITY_MODE_IGNORE = 1;
    public static final int VISIBILITY_MODE_NORMAL = 0;
    public static final int VISIBLE = 4;
    public static final int WRAP_CONTENT = -2;
    public WidgetFrame a;
    public final Motion b;
    public final PropertySet c;
    public float d;
    public float e;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Motion {
        public String mAnimateRelativeTo = null;
        public int mAnimateCircleAngleTo = 0;
        public String mTransitionEasing = null;
        public int mPathMotionArc = -1;
        public int mDrawPath = 0;
        public float mMotionStagger = Float.NaN;
        public int mPolarRelativeTo = -1;
        public float mPathRotate = Float.NaN;
        public float mQuantizeMotionPhase = Float.NaN;
        public int mQuantizeMotionSteps = -1;
        public String mQuantizeInterpolatorString = null;
        public int mQuantizeInterpolatorType = -3;
        public int mQuantizeInterpolatorID = -1;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class PropertySet {
        public int visibility = 4;
        public int mVisibilityMode = 0;
        public float alpha = 1.0f;
        public float mProgress = Float.NaN;
    }

    public MotionWidget(WidgetFrame widgetFrame) {
        this.a = new WidgetFrame();
        this.b = new Motion();
        this.c = new PropertySet();
        this.a = widgetFrame;
    }

    public MotionWidget findViewById(int i) {
        return null;
    }

    public float getAlpha() {
        return this.a.alpha;
    }

    public int getBottom() {
        return this.a.bottom;
    }

    public CustomVariable getCustomAttribute(String str) {
        return this.a.getCustomAttribute(str);
    }

    public Set<String> getCustomAttributeNames() {
        return this.a.getCustomAttributeNames();
    }

    public int getHeight() {
        WidgetFrame widgetFrame = this.a;
        return widgetFrame.bottom - widgetFrame.top;
    }

    @Override // androidx.constraintlayout.core.motion.utils.TypedValues
    public int getId(String str) {
        int iE = b2.e(str);
        if (iE != -1) {
            return iE;
        }
        switch (str) {
            case "AnimateCircleAngleTo":
                return TypedValues.MotionType.TYPE_ANIMATE_CIRCLEANGLE_TO;
            case "QuantizeMotionPhase":
                return TypedValues.MotionType.TYPE_QUANTIZE_MOTION_PHASE;
            case "QuantizeMotionSteps":
                return TypedValues.MotionType.TYPE_QUANTIZE_MOTIONSTEPS;
            case "PathRotate":
                return 601;
            case "QuantizeInterpolator":
                return TypedValues.MotionType.TYPE_QUANTIZE_INTERPOLATOR;
            case "DrawPath":
                return TypedValues.MotionType.TYPE_DRAW_PATH;
            case "Stagger":
                return 600;
            case "PolarRelativeTo":
                return TypedValues.MotionType.TYPE_POLAR_RELATIVETO;
            case "QuantizeInterpolatorType":
                return TypedValues.MotionType.TYPE_QUANTIZE_INTERPOLATOR_TYPE;
            case "QuantizeInterpolatorID":
                return TypedValues.MotionType.TYPE_QUANTIZE_INTERPOLATOR_ID;
            case "TransitionEasing":
                return TypedValues.MotionType.TYPE_EASING;
            case "AnimateRelativeTo":
                return TypedValues.MotionType.TYPE_ANIMATE_RELATIVE_TO;
            case "PathMotionArc":
                return TypedValues.MotionType.TYPE_PATHMOTION_ARC;
            default:
                return -1;
        }
    }

    public int getLeft() {
        return this.a.left;
    }

    public String getName() {
        return this.a.getId();
    }

    public MotionWidget getParent() {
        return null;
    }

    public float getPivotX() {
        return this.a.pivotX;
    }

    public float getPivotY() {
        return this.a.pivotY;
    }

    public int getRight() {
        return this.a.right;
    }

    public float getRotationX() {
        return this.a.rotationX;
    }

    public float getRotationY() {
        return this.a.rotationY;
    }

    public float getRotationZ() {
        return this.a.rotationZ;
    }

    public float getScaleX() {
        return this.a.scaleX;
    }

    public float getScaleY() {
        return this.a.scaleY;
    }

    public int getTop() {
        return this.a.top;
    }

    public float getTranslationX() {
        return this.a.translationX;
    }

    public float getTranslationY() {
        return this.a.translationY;
    }

    public float getTranslationZ() {
        return this.a.translationZ;
    }

    public float getValueAttributes(int i) {
        switch (i) {
            case 303:
                return this.a.alpha;
            case 304:
                return this.a.translationX;
            case 305:
                return this.a.translationY;
            case 306:
                return this.a.translationZ;
            case 307:
            default:
                return Float.NaN;
            case 308:
                return this.a.rotationX;
            case 309:
                return this.a.rotationY;
            case 310:
                return this.a.rotationZ;
            case 311:
                return this.a.scaleX;
            case 312:
                return this.a.scaleY;
            case 313:
                return this.a.pivotX;
            case 314:
                return this.a.pivotY;
            case 315:
                return this.d;
            case TypedValues.AttributesType.TYPE_PATH_ROTATE /* 316 */:
                return this.e;
        }
    }

    public int getVisibility() {
        return this.c.visibility;
    }

    public WidgetFrame getWidgetFrame() {
        return this.a;
    }

    public int getWidth() {
        WidgetFrame widgetFrame = this.a;
        return widgetFrame.right - widgetFrame.left;
    }

    public int getX() {
        return this.a.left;
    }

    public int getY() {
        return this.a.top;
    }

    public void layout(int i, int i2, int i3, int i4) {
        setBounds(i, i2, i3, i4);
    }

    public void setBounds(int i, int i2, int i3, int i4) {
        WidgetFrame widgetFrame = this.a;
        if (widgetFrame == null) {
            widgetFrame = new WidgetFrame((ConstraintWidget) null);
            this.a = widgetFrame;
        }
        widgetFrame.top = i2;
        widgetFrame.left = i;
        widgetFrame.right = i3;
        widgetFrame.bottom = i4;
    }

    public void setCustomAttribute(String str, int i, float f) {
        this.a.setCustomAttribute(str, i, f);
    }

    public void setInterpolatedValue(CustomAttribute customAttribute, float[] fArr) {
        this.a.setCustomAttribute(customAttribute.a, TypedValues.Custom.TYPE_FLOAT, fArr[0]);
    }

    public void setPivotX(float f) {
        this.a.pivotX = f;
    }

    public void setPivotY(float f) {
        this.a.pivotY = f;
    }

    public void setRotationX(float f) {
        this.a.rotationX = f;
    }

    public void setRotationY(float f) {
        this.a.rotationY = f;
    }

    public void setRotationZ(float f) {
        this.a.rotationZ = f;
    }

    public void setScaleX(float f) {
        this.a.scaleX = f;
    }

    public void setScaleY(float f) {
        this.a.scaleY = f;
    }

    public void setTranslationX(float f) {
        this.a.translationX = f;
    }

    public void setTranslationY(float f) {
        this.a.translationY = f;
    }

    public void setTranslationZ(float f) {
        this.a.translationZ = f;
    }

    @Override // androidx.constraintlayout.core.motion.utils.TypedValues
    public boolean setValue(int i, String str) {
        if (i != 605) {
            return setValueMotion(i, str);
        }
        this.b.mAnimateRelativeTo = str;
        return true;
    }

    public boolean setValueAttributes(int i, float f) {
        switch (i) {
            case 303:
                this.a.alpha = f;
                return true;
            case 304:
                this.a.translationX = f;
                return true;
            case 305:
                this.a.translationY = f;
                return true;
            case 306:
                this.a.translationZ = f;
                return true;
            case 307:
            default:
                return false;
            case 308:
                this.a.rotationX = f;
                return true;
            case 309:
                this.a.rotationY = f;
                return true;
            case 310:
                this.a.rotationZ = f;
                return true;
            case 311:
                this.a.scaleX = f;
                return true;
            case 312:
                this.a.scaleY = f;
                return true;
            case 313:
                this.a.pivotX = f;
                return true;
            case 314:
                this.a.pivotY = f;
                return true;
            case 315:
                this.d = f;
                return true;
            case TypedValues.AttributesType.TYPE_PATH_ROTATE /* 316 */:
                this.e = f;
                return true;
        }
    }

    public boolean setValueMotion(int i, int i2) {
        Motion motion = this.b;
        switch (i) {
            case TypedValues.MotionType.TYPE_ANIMATE_CIRCLEANGLE_TO /* 606 */:
                motion.mAnimateCircleAngleTo = i2;
                return true;
            case TypedValues.MotionType.TYPE_PATHMOTION_ARC /* 607 */:
                motion.mPathMotionArc = i2;
                return true;
            case TypedValues.MotionType.TYPE_DRAW_PATH /* 608 */:
                motion.mDrawPath = i2;
                return true;
            case TypedValues.MotionType.TYPE_POLAR_RELATIVETO /* 609 */:
                motion.mPolarRelativeTo = i2;
                return true;
            case TypedValues.MotionType.TYPE_QUANTIZE_MOTIONSTEPS /* 610 */:
                motion.mQuantizeMotionSteps = i2;
                return true;
            case TypedValues.MotionType.TYPE_QUANTIZE_INTERPOLATOR_TYPE /* 611 */:
                motion.mQuantizeInterpolatorType = i2;
                return true;
            case TypedValues.MotionType.TYPE_QUANTIZE_INTERPOLATOR_ID /* 612 */:
                motion.mQuantizeInterpolatorID = i2;
                return true;
            default:
                return false;
        }
    }

    public void setVisibility(int i) {
        this.c.visibility = i;
    }

    public final String toString() {
        return this.a.left + ", " + this.a.top + ", " + this.a.right + ", " + this.a.bottom;
    }

    public void updateMotion(TypedValues typedValues) {
        if (this.a.getMotionProperties() != null) {
            this.a.getMotionProperties().applyDelta(typedValues);
        }
    }

    public void setCustomAttribute(String str, int i, int i2) {
        this.a.setCustomAttribute(str, i, i2);
    }

    public void setCustomAttribute(String str, int i, boolean z) {
        this.a.setCustomAttribute(str, i, z);
    }

    public void setCustomAttribute(String str, int i, String str2) {
        this.a.setCustomAttribute(str, i, str2);
    }

    @Override // androidx.constraintlayout.core.motion.utils.TypedValues
    public boolean setValue(int i, int i2) {
        if (setValueAttributes(i, i2)) {
            return true;
        }
        return setValueMotion(i, i2);
    }

    @Override // androidx.constraintlayout.core.motion.utils.TypedValues
    public boolean setValue(int i, float f) {
        if (setValueAttributes(i, f)) {
            return true;
        }
        return setValueMotion(i, f);
    }

    @Override // androidx.constraintlayout.core.motion.utils.TypedValues
    public boolean setValue(int i, boolean z) {
        return false;
    }

    public MotionWidget() {
        this.a = new WidgetFrame();
        this.b = new Motion();
        this.c = new PropertySet();
    }

    public boolean setValueMotion(int i, String str) {
        Motion motion = this.b;
        if (i == 603) {
            motion.mTransitionEasing = str;
            return true;
        }
        if (i != 604) {
            return false;
        }
        motion.mQuantizeInterpolatorString = str;
        return true;
    }

    public boolean setValueMotion(int i, float f) {
        Motion motion = this.b;
        switch (i) {
            case 600:
                motion.mMotionStagger = f;
                return true;
            case 601:
                motion.mPathRotate = f;
                return true;
            case TypedValues.MotionType.TYPE_QUANTIZE_MOTION_PHASE /* 602 */:
                motion.mQuantizeMotionPhase = f;
                return true;
            default:
                return false;
        }
    }
}
