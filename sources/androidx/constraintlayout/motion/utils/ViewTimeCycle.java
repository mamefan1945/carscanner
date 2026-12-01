package androidx.constraintlayout.motion.utils;

import android.util.SparseArray;
import android.view.View;
import androidx.constraintlayout.core.motion.utils.CurveFit;
import androidx.constraintlayout.core.motion.utils.KeyCache;
import androidx.constraintlayout.core.motion.utils.TimeCycleSplineSet;
import androidx.constraintlayout.widget.ConstraintAttribute;
import defpackage.kd2;
import defpackage.ld2;
import defpackage.qf;
import java.lang.reflect.Array;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ViewTimeCycle extends TimeCycleSplineSet {

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class PathRotate extends ViewTimeCycle {
        public boolean setPathRotate(View view, KeyCache keyCache, float f, long j, double d, double d2) {
            view.setRotation(get(f, j, view, keyCache) + ((float) Math.toDegrees(Math.atan2(d2, d))));
            return this.mContinue;
        }

        @Override // androidx.constraintlayout.motion.utils.ViewTimeCycle
        public boolean setProperty(View view, float f, long j, KeyCache keyCache) {
            return this.mContinue;
        }
    }

    public static ViewTimeCycle makeCustomSpline(String str, SparseArray<ConstraintAttribute> sparseArray) {
        return new CustomSet(str, sparseArray);
    }

    public static ViewTimeCycle makeSpline(String str, long j) {
        ViewTimeCycle kd2Var;
        str.getClass();
        switch (str) {
            case "rotationX":
                kd2Var = new kd2((byte) 3);
                break;
            case "rotationY":
                kd2Var = new kd2((byte) 4);
                break;
            case "translationX":
                kd2Var = new kd2((byte) 7);
                break;
            case "translationY":
                kd2Var = new kd2((byte) 8);
                break;
            case "translationZ":
                kd2Var = new kd2((byte) 9);
                break;
            case "progress":
                ld2 ld2Var = new ld2();
                ld2Var.a = false;
                kd2Var = ld2Var;
                break;
            case "scaleX":
                kd2Var = new kd2((byte) 5);
                break;
            case "scaleY":
                kd2Var = new kd2((byte) 6);
                break;
            case "rotation":
                kd2Var = new kd2((byte) 2);
                break;
            case "elevation":
                kd2Var = new kd2((byte) 1);
                break;
            case "transitionPathRotate":
                kd2Var = new PathRotate();
                break;
            case "alpha":
                kd2Var = new kd2((byte) 0);
                break;
            default:
                return null;
        }
        kd2Var.setStartTime(j);
        return kd2Var;
    }

    public float get(float f, long j, View view, KeyCache keyCache) {
        this.mCurveFit.getPos(f, this.mCache);
        float[] fArr = this.mCache;
        float f2 = fArr[1];
        if (f2 == qf.HUE_RED) {
            this.mContinue = false;
            return fArr[2];
        }
        if (Float.isNaN(this.mLastCycle)) {
            float floatValue = keyCache.getFloatValue(view, this.mType, 0);
            this.mLastCycle = floatValue;
            if (Float.isNaN(floatValue)) {
                this.mLastCycle = qf.HUE_RED;
            }
        }
        float f3 = (float) (((((j - this.mLastTime) * 1.0E-9d) * ((double) f2)) + ((double) this.mLastCycle)) % 1.0d);
        this.mLastCycle = f3;
        keyCache.setFloatValue(view, this.mType, 0, f3);
        this.mLastTime = j;
        float f4 = this.mCache[0];
        float fCalcWave = (calcWave(this.mLastCycle) * f4) + this.mCache[2];
        this.mContinue = (f4 == qf.HUE_RED && f2 == qf.HUE_RED) ? false : true;
        return fCalcWave;
    }

    public abstract boolean setProperty(View view, float f, long j, KeyCache keyCache);

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class CustomSet extends ViewTimeCycle {
        public final String a;
        public final SparseArray b;
        public final SparseArray c = new SparseArray();
        public float[] d;

        public CustomSet(String str, SparseArray<ConstraintAttribute> sparseArray) {
            this.a = str.split(",")[1];
            this.b = sparseArray;
        }

        public void setPoint(int i, ConstraintAttribute constraintAttribute, float f, int i2, float f2) {
            this.b.append(i, constraintAttribute);
            this.c.append(i, new float[]{f, f2});
            this.mWaveShape = Math.max(this.mWaveShape, i2);
        }

        @Override // androidx.constraintlayout.motion.utils.ViewTimeCycle
        public boolean setProperty(View view, float f, long j, KeyCache keyCache) {
            this.mCurveFit.getPos(f, this.d);
            float[] fArr = this.d;
            float f2 = fArr[fArr.length - 2];
            float f3 = fArr[fArr.length - 1];
            long j2 = j - this.mLastTime;
            if (Float.isNaN(this.mLastCycle)) {
                float floatValue = keyCache.getFloatValue(view, this.a, 0);
                this.mLastCycle = floatValue;
                if (Float.isNaN(floatValue)) {
                    this.mLastCycle = qf.HUE_RED;
                }
            }
            float f4 = (float) ((((j2 * 1.0E-9d) * ((double) f2)) + ((double) this.mLastCycle)) % 1.0d);
            this.mLastCycle = f4;
            this.mLastTime = j;
            float fCalcWave = calcWave(f4);
            this.mContinue = false;
            int i = 0;
            while (true) {
                float[] fArr2 = this.mCache;
                if (i >= fArr2.length) {
                    break;
                }
                boolean z = this.mContinue;
                float f5 = this.d[i];
                this.mContinue = z | (((double) f5) != 0.0d);
                fArr2[i] = (f5 * fCalcWave) + f3;
                i++;
            }
            CustomSupport.setInterpolatedValue((ConstraintAttribute) this.b.valueAt(0), view, this.mCache);
            if (f2 != qf.HUE_RED) {
                this.mContinue = true;
            }
            return this.mContinue;
        }

        @Override // androidx.constraintlayout.core.motion.utils.TimeCycleSplineSet
        public final void setup(int i) {
            SparseArray sparseArray = this.b;
            int size = sparseArray.size();
            int iNumberOfInterpolatedValues = ((ConstraintAttribute) sparseArray.valueAt(0)).numberOfInterpolatedValues();
            double[] dArr = new double[size];
            int i2 = iNumberOfInterpolatedValues + 2;
            this.d = new float[i2];
            this.mCache = new float[iNumberOfInterpolatedValues];
            double[][] dArr2 = (double[][]) Array.newInstance((Class<?>) Double.TYPE, size, i2);
            for (int i3 = 0; i3 < size; i3++) {
                int iKeyAt = sparseArray.keyAt(i3);
                ConstraintAttribute constraintAttribute = (ConstraintAttribute) sparseArray.valueAt(i3);
                float[] fArr = (float[]) this.c.valueAt(i3);
                dArr[i3] = ((double) iKeyAt) * 0.01d;
                constraintAttribute.getValuesToInterpolate(this.d);
                int i4 = 0;
                while (true) {
                    float[] fArr2 = this.d;
                    if (i4 < fArr2.length) {
                        dArr2[i3][i4] = fArr2[i4];
                        i4++;
                    }
                }
                double[] dArr3 = dArr2[i3];
                dArr3[iNumberOfInterpolatedValues] = fArr[0];
                dArr3[iNumberOfInterpolatedValues + 1] = fArr[1];
            }
            this.mCurveFit = CurveFit.get(i, dArr, dArr2);
        }

        @Override // androidx.constraintlayout.core.motion.utils.TimeCycleSplineSet
        public void setPoint(int i, float f, float f2, int i2, float f3) {
            throw new RuntimeException("Wrong call for custom attribute");
        }
    }
}
