package androidx.constraintlayout.motion.utils;

import android.util.SparseArray;
import android.view.View;
import androidx.constraintlayout.core.motion.utils.CurveFit;
import androidx.constraintlayout.core.motion.utils.SplineSet;
import androidx.constraintlayout.widget.ConstraintAttribute;
import defpackage.gd2;
import defpackage.hd2;
import java.lang.reflect.Array;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ViewSpline extends SplineSet {
    public static ViewSpline makeCustomSpline(String str, SparseArray<ConstraintAttribute> sparseArray) {
        return new CustomSet(str, sparseArray);
    }

    public static ViewSpline makeSpline(String str) {
        str.getClass();
        byte b = 11;
        byte b2 = 10;
        byte b3 = 9;
        byte b4 = 8;
        byte b5 = 7;
        byte b6 = 6;
        byte b7 = 5;
        byte b8 = 4;
        byte b9 = 3;
        byte b10 = 2;
        byte b11 = 1;
        byte b12 = 0;
        switch (str) {
            case "rotationX":
                return new gd2(b7);
            case "rotationY":
                return new gd2(b6);
            case "translationX":
                return new gd2(b3);
            case "translationY":
                return new gd2(b2);
            case "translationZ":
                return new gd2(b);
            case "progress":
                hd2 hd2Var = new hd2();
                hd2Var.c = false;
                return hd2Var;
            case "scaleX":
                return new gd2(b5);
            case "scaleY":
                return new gd2(b4);
            case "waveVariesBy":
                return new gd2(b12);
            case "transformPivotX":
                return new gd2(b10);
            case "transformPivotY":
                return new gd2(b9);
            case "rotation":
                return new gd2(b8);
            case "elevation":
                return new gd2(b11);
            case "transitionPathRotate":
                return new PathRotate();
            case "alpha":
                return new gd2(b12);
            case "waveOffset":
                return new gd2(b12);
            default:
                return null;
        }
    }

    public abstract void setProperty(View view, float f);

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class CustomSet extends ViewSpline {
        public final SparseArray c;
        public float[] d;

        public CustomSet(String str, SparseArray<ConstraintAttribute> sparseArray) {
            String str2 = str.split(",")[1];
            this.c = sparseArray;
        }

        @Override // androidx.constraintlayout.core.motion.utils.SplineSet
        public void setPoint(int i, float f) {
            throw new RuntimeException("call of custom attribute setPoint");
        }

        @Override // androidx.constraintlayout.motion.utils.ViewSpline
        public void setProperty(View view, float f) {
            this.mCurveFit.getPos(f, this.d);
            CustomSupport.setInterpolatedValue((ConstraintAttribute) this.c.valueAt(0), view, this.d);
        }

        @Override // androidx.constraintlayout.core.motion.utils.SplineSet
        public final void setup(int i) {
            SparseArray sparseArray = this.c;
            int size = sparseArray.size();
            int iNumberOfInterpolatedValues = ((ConstraintAttribute) sparseArray.valueAt(0)).numberOfInterpolatedValues();
            double[] dArr = new double[size];
            this.d = new float[iNumberOfInterpolatedValues];
            double[][] dArr2 = (double[][]) Array.newInstance((Class<?>) Double.TYPE, size, iNumberOfInterpolatedValues);
            for (int i2 = 0; i2 < size; i2++) {
                int iKeyAt = sparseArray.keyAt(i2);
                ConstraintAttribute constraintAttribute = (ConstraintAttribute) sparseArray.valueAt(i2);
                dArr[i2] = ((double) iKeyAt) * 0.01d;
                constraintAttribute.getValuesToInterpolate(this.d);
                int i3 = 0;
                while (true) {
                    float[] fArr = this.d;
                    if (i3 < fArr.length) {
                        dArr2[i2][i3] = fArr[i3];
                        i3++;
                    }
                }
            }
            this.mCurveFit = CurveFit.get(i, dArr, dArr2);
        }

        public void setPoint(int i, ConstraintAttribute constraintAttribute) {
            this.c.append(i, constraintAttribute);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class PathRotate extends ViewSpline {
        public void setPathRotate(View view, float f, double d, double d2) {
            view.setRotation(get(f) + ((float) Math.toDegrees(Math.atan2(d2, d))));
        }

        @Override // androidx.constraintlayout.motion.utils.ViewSpline
        public void setProperty(View view, float f) {
        }
    }
}
