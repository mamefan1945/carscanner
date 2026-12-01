package androidx.constraintlayout.core.motion.key;

import androidx.constraintlayout.core.motion.MotionWidget;
import androidx.constraintlayout.core.motion.utils.FloatRect;
import androidx.constraintlayout.core.motion.utils.SplineSet;
import androidx.constraintlayout.core.motion.utils.TypedValues;
import defpackage.qf;
import java.util.HashMap;
import java.util.HashSet;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class MotionKeyPosition extends MotionKey {
    protected static final float SELECTION_SLOPE = 20.0f;
    public static final int TYPE_CARTESIAN = 0;
    public static final int TYPE_PATH = 1;
    public static final int TYPE_SCREEN = 2;
    public float a;
    public float mAltPercentX;
    public float mAltPercentY;
    public int mCurveFit;
    public int mDrawPath;
    public int mPathMotionArc;
    public float mPercentHeight;
    public float mPercentWidth;
    public float mPercentX;
    public float mPercentY;
    public int mPositionType;
    public String mTransitionEasing;

    public MotionKeyPosition() {
        int i = MotionKey.UNSET;
        this.mCurveFit = i;
        this.mTransitionEasing = null;
        this.mPathMotionArc = i;
        this.mDrawPath = 0;
        this.mPercentWidth = Float.NaN;
        this.mPercentHeight = Float.NaN;
        this.mPercentX = Float.NaN;
        this.mPercentY = Float.NaN;
        this.mAltPercentX = Float.NaN;
        this.mAltPercentY = Float.NaN;
        this.mPositionType = 0;
        this.a = Float.NaN;
        this.mType = 2;
    }

    @Override // androidx.constraintlayout.core.motion.key.MotionKey
    /* JADX INFO: renamed from: clone */
    public MotionKey mo1clone() {
        MotionKeyPosition motionKeyPosition = new MotionKeyPosition();
        motionKeyPosition.copy(this);
        return motionKeyPosition;
    }

    @Override // androidx.constraintlayout.core.motion.key.MotionKey
    public final MotionKey copy(MotionKey motionKey) {
        super.copy(motionKey);
        MotionKeyPosition motionKeyPosition = (MotionKeyPosition) motionKey;
        this.mTransitionEasing = motionKeyPosition.mTransitionEasing;
        this.mPathMotionArc = motionKeyPosition.mPathMotionArc;
        this.mDrawPath = motionKeyPosition.mDrawPath;
        this.mPercentWidth = motionKeyPosition.mPercentWidth;
        this.mPercentHeight = Float.NaN;
        this.mPercentX = motionKeyPosition.mPercentX;
        this.mPercentY = motionKeyPosition.mPercentY;
        this.mAltPercentX = motionKeyPosition.mAltPercentX;
        this.mAltPercentY = motionKeyPosition.mAltPercentY;
        this.a = motionKeyPosition.a;
        return this;
    }

    @Override // androidx.constraintlayout.core.motion.key.MotionKey, androidx.constraintlayout.core.motion.utils.TypedValues
    public int getId(String str) {
        str.getClass();
        switch (str) {
            case "transitionEasing":
                return TypedValues.PositionType.TYPE_TRANSITION_EASING;
            case "percentWidth":
                return TypedValues.PositionType.TYPE_PERCENT_WIDTH;
            case "percentHeight":
                return TypedValues.PositionType.TYPE_PERCENT_HEIGHT;
            case "drawPath":
                return TypedValues.PositionType.TYPE_DRAWPATH;
            case "sizePercent":
                return TypedValues.PositionType.TYPE_SIZE_PERCENT;
            case "percentX":
                return TypedValues.PositionType.TYPE_PERCENT_X;
            case "percentY":
                return TypedValues.PositionType.TYPE_PERCENT_Y;
            default:
                return -1;
        }
    }

    public boolean intersects(int i, int i2, FloatRect floatRect, FloatRect floatRect2, float f, float f2) {
        float f3;
        float fCenterX = floatRect.centerX();
        float fCenterY = floatRect.centerY();
        float fCenterX2 = floatRect2.centerX();
        float fCenterY2 = floatRect2.centerY();
        int i3 = this.mPositionType;
        float f4 = this.mPercentX;
        if (i3 != 1) {
            float f5 = qf.HUE_RED;
            if (i3 != 2) {
                float f6 = fCenterX2 - fCenterX;
                float f7 = fCenterY2 - fCenterY;
                float f8 = Float.isNaN(f4) ? 0.0f : this.mPercentX;
                float f9 = Float.isNaN(this.mAltPercentY) ? 0.0f : this.mAltPercentY;
                float f10 = Float.isNaN(this.mPercentY) ? 0.0f : this.mPercentY;
                if (!Float.isNaN(this.mAltPercentX)) {
                    f5 = this.mAltPercentX;
                }
                f3 = (int) ((f5 * f7) + (f8 * f6) + fCenterX);
                this.a = (int) ((f7 * f10) + (f6 * f9) + fCenterY);
            } else {
                f3 = (i * f4) + qf.HUE_RED;
                this.a = (i2 * f4) + qf.HUE_RED;
            }
        } else {
            float f11 = fCenterX2 - fCenterX;
            float f12 = fCenterY2 - fCenterY;
            float f13 = (f11 * f4) + fCenterX;
            float f14 = this.mPercentY;
            f3 = ((-f12) * f14) + f13;
            this.a = (f11 * f14) + (f12 * f4) + fCenterY;
        }
        return Math.abs(f - f3) < SELECTION_SLOPE && Math.abs(f2 - this.a) < SELECTION_SLOPE;
    }

    public void positionAttributes(MotionWidget motionWidget, FloatRect floatRect, FloatRect floatRect2, float f, float f2, String[] strArr, float[] fArr) {
        int i = this.mPositionType;
        if (i == 1) {
            float fCenterX = floatRect.centerX();
            float fCenterY = floatRect.centerY();
            float fCenterX2 = floatRect2.centerX() - fCenterX;
            float fCenterY2 = floatRect2.centerY() - fCenterY;
            float fHypot = (float) Math.hypot(fCenterX2, fCenterY2);
            if (fHypot < 1.0E-4d) {
                System.out.println("distance ~ 0");
                fArr[0] = 0.0f;
                fArr[1] = 0.0f;
                return;
            }
            float f3 = fCenterX2 / fHypot;
            float f4 = fCenterY2 / fHypot;
            float f5 = f2 - fCenterY;
            float f6 = f - fCenterX;
            float f7 = ((f3 * f5) - (f6 * f4)) / fHypot;
            float f8 = ((f4 * f5) + (f3 * f6)) / fHypot;
            String str = strArr[0];
            if (str != null) {
                if ("percentX".equals(str)) {
                    fArr[0] = f8;
                    fArr[1] = f7;
                    return;
                }
                return;
            }
            strArr[0] = "percentX";
            strArr[1] = "percentY";
            fArr[0] = f8;
            fArr[1] = f7;
            return;
        }
        if (i != 2) {
            float fCenterX3 = floatRect.centerX();
            float fCenterY3 = floatRect.centerY();
            float fCenterX4 = floatRect2.centerX() - fCenterX3;
            float fCenterY4 = floatRect2.centerY() - fCenterY3;
            String str2 = strArr[0];
            if (str2 == null) {
                strArr[0] = "percentX";
                fArr[0] = (f - fCenterX3) / fCenterX4;
                strArr[1] = "percentY";
                fArr[1] = (f2 - fCenterY3) / fCenterY4;
                return;
            }
            if ("percentX".equals(str2)) {
                fArr[0] = (f - fCenterX3) / fCenterX4;
                fArr[1] = (f2 - fCenterY3) / fCenterY4;
                return;
            } else {
                fArr[1] = (f - fCenterX3) / fCenterX4;
                fArr[0] = (f2 - fCenterY3) / fCenterY4;
                return;
            }
        }
        floatRect.centerX();
        floatRect.centerY();
        floatRect2.centerX();
        floatRect2.centerY();
        MotionWidget parent = motionWidget.getParent();
        int width = parent.getWidth();
        int height = parent.getHeight();
        String str3 = strArr[0];
        if (str3 == null) {
            strArr[0] = "percentX";
            fArr[0] = f / width;
            strArr[1] = "percentY";
            fArr[1] = f2 / height;
            return;
        }
        if ("percentX".equals(str3)) {
            fArr[0] = f / width;
            fArr[1] = f2 / height;
        } else {
            fArr[1] = f / width;
            fArr[0] = f2 / height;
        }
    }

    @Override // androidx.constraintlayout.core.motion.key.MotionKey, androidx.constraintlayout.core.motion.utils.TypedValues
    public final boolean setValue(int i, float f) {
        switch (i) {
            case TypedValues.PositionType.TYPE_PERCENT_WIDTH /* 503 */:
                this.mPercentWidth = f;
                return true;
            case TypedValues.PositionType.TYPE_PERCENT_HEIGHT /* 504 */:
                this.mPercentHeight = f;
                return true;
            case TypedValues.PositionType.TYPE_SIZE_PERCENT /* 505 */:
                this.mPercentWidth = f;
                this.mPercentHeight = f;
                return true;
            case TypedValues.PositionType.TYPE_PERCENT_X /* 506 */:
                this.mPercentX = f;
                return true;
            case TypedValues.PositionType.TYPE_PERCENT_Y /* 507 */:
                this.mPercentY = f;
                return true;
            default:
                return super.setValue(i, f);
        }
    }

    @Override // androidx.constraintlayout.core.motion.key.MotionKey
    public void addValues(HashMap<String, SplineSet> map) {
    }

    @Override // androidx.constraintlayout.core.motion.key.MotionKey
    public void getAttributeNames(HashSet<String> hashSet) {
    }

    @Override // androidx.constraintlayout.core.motion.key.MotionKey, androidx.constraintlayout.core.motion.utils.TypedValues
    public final boolean setValue(int i, int i2) {
        if (i == 100) {
            this.mFramePosition = i2;
            return true;
        }
        if (i == 508) {
            this.mCurveFit = i2;
            return true;
        }
        if (i != 510) {
            return super.setValue(i, i2);
        }
        this.mPositionType = i2;
        return true;
    }

    @Override // androidx.constraintlayout.core.motion.key.MotionKey, androidx.constraintlayout.core.motion.utils.TypedValues
    public final boolean setValue(int i, String str) {
        if (i != 501) {
            return super.setValue(i, str);
        }
        this.mTransitionEasing = str.toString();
        return true;
    }
}
