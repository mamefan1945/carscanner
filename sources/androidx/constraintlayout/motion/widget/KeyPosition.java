package androidx.constraintlayout.motion.widget;

import android.content.Context;
import android.content.res.TypedArray;
import android.graphics.RectF;
import android.util.AttributeSet;
import android.util.Log;
import android.util.SparseIntArray;
import android.view.View;
import android.view.ViewGroup;
import androidx.constraintlayout.core.motion.utils.Easing;
import androidx.constraintlayout.core.motion.utils.TypedValues;
import androidx.constraintlayout.motion.utils.ViewSpline;
import defpackage.aq0;
import defpackage.gi1;
import defpackage.qf;
import defpackage.zp0;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class KeyPosition extends aq0 {
    public static final String DRAWPATH = "drawPath";
    public static final String PERCENT_HEIGHT = "percentHeight";
    public static final String PERCENT_WIDTH = "percentWidth";
    public static final String PERCENT_X = "percentX";
    public static final String PERCENT_Y = "percentY";
    public static final String SIZE_PERCENT = "sizePercent";
    public static final String TRANSITION_EASING = "transitionEasing";
    public static final int TYPE_AXIS = 3;
    public static final int TYPE_CARTESIAN = 0;
    public static final int TYPE_PATH = 1;
    public static final int TYPE_SCREEN = 2;
    public String f;
    public int g;
    public int h;
    public float i;
    public float j;
    public float k;
    public float l;
    public float m;
    public float n;
    public int o;
    public float p;

    public KeyPosition() {
        this.e = Key.UNSET;
        this.f = null;
        this.g = Key.UNSET;
        this.h = 0;
        this.i = Float.NaN;
        this.j = Float.NaN;
        this.k = Float.NaN;
        this.l = Float.NaN;
        this.m = Float.NaN;
        this.n = Float.NaN;
        this.o = 0;
        this.p = Float.NaN;
        this.mType = 2;
    }

    @Override // androidx.constraintlayout.motion.widget.Key
    /* JADX INFO: renamed from: clone */
    public Key mo3clone() {
        KeyPosition keyPosition = new KeyPosition();
        keyPosition.copy(this);
        return keyPosition;
    }

    @Override // androidx.constraintlayout.motion.widget.Key
    public final Key copy(Key key) {
        super.copy(key);
        KeyPosition keyPosition = (KeyPosition) key;
        this.f = keyPosition.f;
        this.g = keyPosition.g;
        this.h = keyPosition.h;
        this.i = keyPosition.i;
        this.j = Float.NaN;
        this.k = keyPosition.k;
        this.l = keyPosition.l;
        this.m = keyPosition.m;
        this.n = keyPosition.n;
        this.p = keyPosition.p;
        return this;
    }

    @Override // defpackage.aq0
    public boolean intersects(int i, int i2, RectF rectF, RectF rectF2, float f, float f2) {
        float f3;
        float fCenterX = rectF.centerX();
        float fCenterY = rectF.centerY();
        float fCenterX2 = rectF2.centerX();
        float fCenterY2 = rectF2.centerY();
        int i3 = this.o;
        float f4 = this.k;
        if (i3 != 1) {
            float f5 = qf.HUE_RED;
            if (i3 != 2) {
                float f6 = fCenterX2 - fCenterX;
                float f7 = fCenterY2 - fCenterY;
                float f8 = Float.isNaN(f4) ? 0.0f : this.k;
                float f9 = Float.isNaN(this.n) ? 0.0f : this.n;
                float f10 = Float.isNaN(this.l) ? 0.0f : this.l;
                if (!Float.isNaN(this.m)) {
                    f5 = this.m;
                }
                f3 = (int) ((f5 * f7) + (f8 * f6) + fCenterX);
                this.p = (int) ((f7 * f10) + (f6 * f9) + fCenterY);
            } else {
                f3 = (i * f4) + qf.HUE_RED;
                this.p = (i2 * f4) + qf.HUE_RED;
            }
        } else {
            float f11 = fCenterX2 - fCenterX;
            float f12 = fCenterY2 - fCenterY;
            float f13 = (f11 * f4) + fCenterX;
            float f14 = this.l;
            f3 = ((-f12) * f14) + f13;
            this.p = (f11 * f14) + (f12 * f4) + fCenterY;
        }
        return Math.abs(f - f3) < 20.0f && Math.abs(f2 - this.p) < 20.0f;
    }

    @Override // androidx.constraintlayout.motion.widget.Key
    public void load(Context context, AttributeSet attributeSet) {
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, gi1.KeyPosition);
        SparseIntArray sparseIntArray = zp0.a;
        int indexCount = typedArrayObtainStyledAttributes.getIndexCount();
        for (int i = 0; i < indexCount; i++) {
            int index = typedArrayObtainStyledAttributes.getIndex(i);
            SparseIntArray sparseIntArray2 = zp0.a;
            switch (sparseIntArray2.get(index)) {
                case 1:
                    if (MotionLayout.IS_IN_EDIT_MODE) {
                        int resourceId = typedArrayObtainStyledAttributes.getResourceId(index, this.b);
                        this.b = resourceId;
                        if (resourceId == -1) {
                            this.c = typedArrayObtainStyledAttributes.getString(index);
                        }
                    } else if (typedArrayObtainStyledAttributes.peekValue(index).type == 3) {
                        this.c = typedArrayObtainStyledAttributes.getString(index);
                    } else {
                        this.b = typedArrayObtainStyledAttributes.getResourceId(index, this.b);
                    }
                    break;
                case 2:
                    this.a = typedArrayObtainStyledAttributes.getInt(index, this.a);
                    break;
                case 3:
                    if (typedArrayObtainStyledAttributes.peekValue(index).type == 3) {
                        this.f = typedArrayObtainStyledAttributes.getString(index);
                    } else {
                        this.f = Easing.NAMED_EASING[typedArrayObtainStyledAttributes.getInteger(index, 0)];
                    }
                    break;
                case 4:
                    this.e = typedArrayObtainStyledAttributes.getInteger(index, this.e);
                    break;
                case 5:
                    this.h = typedArrayObtainStyledAttributes.getInt(index, this.h);
                    break;
                case 6:
                    this.k = typedArrayObtainStyledAttributes.getFloat(index, this.k);
                    break;
                case 7:
                    this.l = typedArrayObtainStyledAttributes.getFloat(index, this.l);
                    break;
                case 8:
                    float f = typedArrayObtainStyledAttributes.getFloat(index, this.j);
                    this.i = f;
                    this.j = f;
                    break;
                case 9:
                    this.o = typedArrayObtainStyledAttributes.getInt(index, this.o);
                    break;
                case 10:
                    this.g = typedArrayObtainStyledAttributes.getInt(index, this.g);
                    break;
                case 11:
                    this.i = typedArrayObtainStyledAttributes.getFloat(index, this.i);
                    break;
                case 12:
                    this.j = typedArrayObtainStyledAttributes.getFloat(index, this.j);
                    break;
                default:
                    Log.e(TypedValues.PositionType.NAME, "unused attribute 0x" + Integer.toHexString(index) + "   " + sparseIntArray2.get(index));
                    break;
            }
        }
        if (this.a == -1) {
            Log.e(TypedValues.PositionType.NAME, "no frame position");
        }
    }

    @Override // defpackage.aq0
    public void positionAttributes(View view, RectF rectF, RectF rectF2, float f, float f2, String[] strArr, float[] fArr) {
        int i = this.o;
        if (i == 1) {
            float fCenterX = rectF.centerX();
            float fCenterY = rectF.centerY();
            float fCenterX2 = rectF2.centerX() - fCenterX;
            float fCenterY2 = rectF2.centerY() - fCenterY;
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
        if (i == 2) {
            rectF.centerX();
            rectF.centerY();
            rectF2.centerX();
            rectF2.centerY();
            ViewGroup viewGroup = (ViewGroup) view.getParent();
            int width = viewGroup.getWidth();
            int height = viewGroup.getHeight();
            String str2 = strArr[0];
            if (str2 == null) {
                strArr[0] = "percentX";
                fArr[0] = f / width;
                strArr[1] = "percentY";
                fArr[1] = f2 / height;
                return;
            }
            if ("percentX".equals(str2)) {
                fArr[0] = f / width;
                fArr[1] = f2 / height;
                return;
            } else {
                fArr[1] = f / width;
                fArr[0] = f2 / height;
                return;
            }
        }
        if (i != 3) {
            float fCenterX3 = rectF.centerX();
            float fCenterY3 = rectF.centerY();
            float fCenterX4 = rectF2.centerX() - fCenterX3;
            float fCenterY4 = rectF2.centerY() - fCenterY3;
            String str3 = strArr[0];
            if (str3 == null) {
                strArr[0] = "percentX";
                fArr[0] = (f - fCenterX3) / fCenterX4;
                strArr[1] = "percentY";
                fArr[1] = (f2 - fCenterY3) / fCenterY4;
                return;
            }
            if ("percentX".equals(str3)) {
                fArr[0] = (f - fCenterX3) / fCenterX4;
                fArr[1] = (f2 - fCenterY3) / fCenterY4;
                return;
            } else {
                fArr[1] = (f - fCenterX3) / fCenterX4;
                fArr[0] = (f2 - fCenterY3) / fCenterY4;
                return;
            }
        }
        float fCenterX5 = rectF.centerX();
        float fCenterY5 = rectF.centerY();
        float fCenterX6 = rectF2.centerX();
        float fCenterY6 = rectF2.centerY();
        if (fCenterX5 > fCenterX6) {
            fCenterX6 = fCenterX5;
            fCenterX5 = fCenterX6;
        }
        if (fCenterY5 <= fCenterY6) {
            fCenterY6 = fCenterY5;
            fCenterY5 = fCenterY6;
        }
        float f9 = fCenterX6 - fCenterX5;
        float f10 = fCenterY5 - fCenterY6;
        String str4 = strArr[0];
        if (str4 == null) {
            strArr[0] = "percentX";
            fArr[0] = (f - fCenterX5) / f9;
            strArr[1] = "percentY";
            fArr[1] = (f2 - fCenterY6) / f10;
            return;
        }
        if ("percentX".equals(str4)) {
            fArr[0] = (f - fCenterX5) / f9;
            fArr[1] = (f2 - fCenterY6) / f10;
        } else {
            fArr[1] = (f - fCenterX5) / f9;
            fArr[0] = (f2 - fCenterY6) / f10;
        }
    }

    public void setType(int i) {
        this.o = i;
    }

    @Override // androidx.constraintlayout.motion.widget.Key
    public void setValue(String str, Object obj) {
        str.getClass();
        switch (str) {
            case "transitionEasing":
                this.f = obj.toString();
                break;
            case "percentWidth":
                this.i = Key.a(obj);
                break;
            case "percentHeight":
                this.j = Key.a(obj);
                break;
            case "drawPath":
                this.h = Key.b(obj);
                break;
            case "sizePercent":
                float fA = Key.a(obj);
                this.i = fA;
                this.j = fA;
                break;
            case "percentX":
                this.k = Key.a(obj);
                break;
            case "percentY":
                this.l = Key.a(obj);
                break;
        }
    }

    @Override // androidx.constraintlayout.motion.widget.Key
    public void addValues(HashMap<String, ViewSpline> map) {
    }
}
